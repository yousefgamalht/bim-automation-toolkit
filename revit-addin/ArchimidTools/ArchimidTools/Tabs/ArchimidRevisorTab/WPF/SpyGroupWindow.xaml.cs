using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ArchimidTools
{
    public partial class SpyGroupsWindow : Window
    {
        private UIDocument _uidoc;
        private Document _doc;
        private List<Group> _groups;

        public SpyGroupsWindow(UIDocument uidoc, List<Group> groups)
        {
            InitializeComponent();

            _uidoc = uidoc;
            _doc = uidoc.Document;
            _groups = groups;

            GroupsListBox.ItemsSource = _groups;
            this.Topmost = true;
        }

        private void HighlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (GroupsListBox.SelectedItem is Group selected)
            {
                List<ElementId> memberIds = new List<ElementId>(selected.GetMemberIds());

                using (Transaction t = new Transaction(_doc, "Highlight Group"))
                {
                    t.Start();

                    OverrideGraphicSettings ogs = new OverrideGraphicSettings();
                    ogs.SetProjectionLineColor(new Color(255, 0, 0)); // Red
                    ogs.SetProjectionLineWeight(5);

                    foreach (var id in memberIds)
                        _uidoc.ActiveView.SetElementOverrides(id, ogs);

                    t.Commit();
                }

                if (memberIds.Count > 0)
                    _uidoc.ShowElements(memberIds);
            }
            else
            {
                TaskDialog.Show("Info", "Select a group first.");
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            using (Transaction t = new Transaction(_doc, "Clear Highlights"))
            {
                t.Start();
                foreach (Group g in _groups)
                {
                    foreach (var id in g.GetMemberIds())
                    {
                        if (_doc.GetElement(id) != null)
                            _uidoc.ActiveView.SetElementOverrides(id, new OverrideGraphicSettings());
                    }
                }
                t.Commit();
            }

            this.Close();
        }

        private void Create3DViewButton_Click(object sender, RoutedEventArgs e)
        {
            using (Transaction t = new Transaction(_doc, "Create 3D View for Groups"))
            {
                t.Start();

                string viewName = "All Groups in Model Only";

                // تحقق لو فيه View بنفس الاسم موجود
                View3D view3D = new FilteredElementCollector(_doc)
                                .OfClass(typeof(View3D))
                                .Cast<View3D>()
                                .FirstOrDefault(v => v.Name.Equals(viewName));

                if (view3D == null)
                {
                    // Find a 3D ViewFamilyType
                    ViewFamilyType view3DType = new FilteredElementCollector(_doc)
                                                 .OfClass(typeof(ViewFamilyType))
                                                 .Cast<ViewFamilyType>()
                                                 .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.ThreeDimensional);

                    if (view3DType == null)
                    {
                        TaskDialog.Show("Error", "No 3D ViewFamilyType found.");
                        t.RollBack();
                        return;
                    }

                    // Create 3D view
                    view3D = View3D.CreateIsometric(_doc, view3DType.Id);
                    view3D.Name = viewName;
                }

                // Collect all group element ids
                List<ElementId> groupIds = new List<ElementId>();
                foreach (Group g in _groups)
                    groupIds.AddRange(g.GetMemberIds());

                // Hide everything else
                ICollection<ElementId> allElements = new FilteredElementCollector(_doc)
                                                     .WhereElementIsNotElementType()
                                                     .ToElementIds();

                foreach (var id in allElements)
                {
                    if (!groupIds.Contains(id))
                        view3D.HideElementTemporary(id);
                }

                t.Commit();

                TaskDialog.Show("Done", "3D view created (or reused) showing all groups.");
            }
        }
    }
}
