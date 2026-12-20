using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI.Selection;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;   // WinForms

namespace ArchimidTools
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    internal class ReplaceInplace : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                // Let user pick inplace elements
                IList<Reference> pickedRefs = uidoc.Selection.PickObjects(ObjectType.Element, "Select In-Place models to replace");
                if (pickedRefs.Count == 0)
                {
                    TaskDialog.Show("Replace Inplace", "No elements selected.");
                    return Result.Cancelled;
                }

                // Collect all FamilySymbols in the project
                List<FamilySymbol> symbols = new FilteredElementCollector(doc)
                    .OfClass(typeof(FamilySymbol))
                    .Cast<FamilySymbol>()
                    .OrderBy(s => s.FamilyName + " : " + s.Name)
                    .ToList();

                if (!symbols.Any())
                {
                    TaskDialog.Show("Replace Inplace", "No families found in project.");
                    return Result.Failed;
                }

                // ==== Show ComboBox Form ====
                string chosenSymbolName = ShowSymbolPicker(symbols);
                if (string.IsNullOrEmpty(chosenSymbolName))
                    return Result.Cancelled; // user canceled

                FamilySymbol chosenSymbol = symbols.First(s => $"{s.FamilyName} : {s.Name}" == chosenSymbolName);

                using (Transaction t = new Transaction(doc, "Replace In-Place with Family"))
                {
                    t.Start();

                    if (!chosenSymbol.IsActive)
                        chosenSymbol.Activate();

                    foreach (Reference r in pickedRefs)
                    {
                        Element inplace = doc.GetElement(r);
                        LocationPoint loc = inplace.Location as LocationPoint;
                        if (loc != null)
                        {
                            doc.Create.NewFamilyInstance(
                                loc.Point,
                                chosenSymbol,
                                Autodesk.Revit.DB.Structure.StructuralType.NonStructural
                            );
                            doc.Delete(inplace.Id);
                        }
                    }

                    t.Commit();
                }

                TaskDialog.Show("Replace Inplace", $"Replaced {pickedRefs.Count} In-Place element(s) with {chosenSymbol.FamilyName}:{chosenSymbol.Name}");
                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
        }

        // Simple WinForms ComboBox Picker
        private string ShowSymbolPicker(List<FamilySymbol> symbols)
        {
            string selected = null;

            System.Windows.Forms.Form form = new System.Windows.Forms.Form();
            form.Text = "Select Family Symbol";
            form.Width = 400;
            form.Height = 150;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterScreen;
            form.MinimizeBox = false;
            form.MaximizeBox = false;

            System.Windows.Forms.ComboBox combo = new System.Windows.Forms.ComboBox() { Left = 20, Top = 20, Width = 340 };
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
            combo.Items.AddRange(symbols.Select(s => $"{s.FamilyName} : {s.Name}").ToArray());
            combo.SelectedIndex = 0;

            Button okButton = new Button() { Text = "OK", Left = 200, Width = 70, Top = 60, DialogResult = DialogResult.OK };
            Button cancelButton = new Button() { Text = "Cancel", Left = 280, Width = 70, Top = 60, DialogResult = DialogResult.Cancel };

            form.Controls.Add(combo);
            form.Controls.Add(okButton);
            form.Controls.Add(cancelButton);
            form.AcceptButton = okButton;
            form.CancelButton = cancelButton;

            if (form.ShowDialog() == DialogResult.OK)
                selected = combo.SelectedItem.ToString();

            return selected;
        }
    }
}
