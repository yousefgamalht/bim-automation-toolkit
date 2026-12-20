using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class FamilyCategory : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // --- Step 1: Pick multiple family instances ---
            IList<Reference> refs;
            try
            {
                refs = uidoc.Selection.PickObjects(Autodesk.Revit.UI.Selection.ObjectType.Element, "Pick family instances");
            }
            catch
            {
                TaskDialog.Show("ArchimidTools", "No elements selected.");
                return Result.Cancelled;
            }

            if (refs.Count == 0)
            {
                TaskDialog.Show("ArchimidTools", "No elements selected.");
                return Result.Cancelled;
            }

            // --- Step 2: Get unique families by name ---
            Dictionary<string, Family> uniqueFamilies = new Dictionary<string, Family>();
            foreach (var r in refs)
            {
                Element el = doc.GetElement(r);
                if (el is FamilyInstance fi)
                {
                    var fam = fi.Symbol.Family;
                    if (!uniqueFamilies.ContainsKey(fam.Name))
                    {
                        uniqueFamilies.Add(fam.Name, fam);
                    }
                }
            }

            if (uniqueFamilies.Count == 0)
            {
                TaskDialog.Show("ArchimidTools", "No family instances selected.");
                return Result.Cancelled;
            }

            // --- Step 3: Let user pick new category using a ComboBox ---
            var categories = doc.Settings.Categories.Cast<Category>()
                                .Where(c => c.AllowsBoundParameters)
                                .OrderBy(c => c.Name)
                                .ToList();

            if (categories.Count == 0)
            {
                TaskDialog.Show("ArchimidTools", "No selectable categories found.");
                return Result.Cancelled;
            }

            Category chosenCat = null;
            using (System.Windows.Forms.Form form = new System.Windows.Forms.Form())
            {
                form.Text = "Select New Category";
                form.Width = 300;
                form.Height = 120;

                System.Windows.Forms.ComboBox combo = new System.Windows.Forms.ComboBox()
                {
                    Dock = DockStyle.Top,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                combo.Items.AddRange(categories.Select(c => c.Name).ToArray());
                combo.SelectedIndex = 0;
                form.Controls.Add(combo);

                Button okButton = new Button() { Text = "OK", Dock = DockStyle.Bottom };
                okButton.DialogResult = DialogResult.OK;
                form.Controls.Add(okButton);
                form.AcceptButton = okButton;

                if (form.ShowDialog() != DialogResult.OK)
                    return Result.Cancelled;

                string selectedName = combo.SelectedItem.ToString();
                chosenCat = categories.FirstOrDefault(c => c.Name == selectedName);
            }

            if (chosenCat == null)
            {
                TaskDialog.Show("ArchimidTools", "Invalid category selected.");
                return Result.Cancelled;
            }

            // --- Step 4: Change category for each unique family ---
            int changed = 0;
            int skipped = 0;

            foreach (Family family in uniqueFamilies.Values)
            {
                Document familyDoc = doc.EditFamily(family);

                if (familyDoc.OwnerFamily.FamilyCategory.Id == chosenCat.Id)
                {
                    skipped++;
                    familyDoc.Close(false);
                    continue;
                }

                using (Transaction t = new Transaction(familyDoc, "Change Family Category"))
                {
                    t.Start();
                    familyDoc.OwnerFamily.FamilyCategory = chosenCat;
                    t.Commit();
                }

                familyDoc.LoadFamily(doc, new FamilyLoadOptions());
                familyDoc.Close(false);
                changed++;
            }

            TaskDialog.Show("ArchimidTools", $"Family category changed to: {chosenCat.Name}\nChanged: {changed}\nSkipped: {skipped}");
            return Result.Succeeded;
        }

        // --- Correct IFamilyLoadOptions implementation ---
        private class FamilyLoadOptions : IFamilyLoadOptions
        {
            public bool OnFamilyFound(bool familyInUse, out bool overwriteParameterValues)
            {
                overwriteParameterValues = true;
                return true;
            }

            public bool OnSharedFamilyFound(Family sharedFamily, bool familyInUse, out FamilySource source, out bool overwriteParameterValues)
            {
                overwriteParameterValues = true;
                source = FamilySource.Family; // Must assign a value
                return true;
            }
        }
    }
}
