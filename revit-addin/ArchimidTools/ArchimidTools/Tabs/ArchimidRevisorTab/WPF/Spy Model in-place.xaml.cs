using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace ArchimidTools
{
    public partial class SpyModelInPlaceWindow : Window
    {
        private UIDocument _uidoc;
        private Document _doc;
        private List<FamilyInstance> _inPlaceInstances;
        private List<ElementId> _highlightedIds = new List<ElementId>();

        public SpyModelInPlaceWindow(UIDocument uidoc, List<FamilyInstance> inPlaceInstances)
        {
            InitializeComponent();
            _uidoc = uidoc;
            _doc = uidoc.Document;
            _inPlaceInstances = inPlaceInstances;

            InPlaceListBox.ItemsSource = _inPlaceInstances;
            this.Topmost = true;
        }

        private void HighlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (InPlaceListBox.SelectedItem is FamilyInstance selected)
            {
                List<ElementId> memberIds = new List<ElementId> { selected.Id };

                using (Transaction t = new Transaction(_doc, "Highlight In-Place Family"))
                {
                    t.Start();

                    // إزالة الـ highlight السابق
                    foreach (var id in _highlightedIds)
                    {
                        if (_doc.GetElement(id) != null)
                            _uidoc.ActiveView.SetElementOverrides(id, new OverrideGraphicSettings());
                    }
                    _highlightedIds.Clear();

                    // تطبيق highlight جديد
                    OverrideGraphicSettings ogs = new OverrideGraphicSettings();
                    ogs.SetProjectionLineColor(new Autodesk.Revit.DB.Color(255, 0, 0)); // أحمر
                    ogs.SetProjectionLineWeight(5);

                    foreach (var id in memberIds)
                    {
                        if (_doc.GetElement(id) != null)
                        {
                            _uidoc.ActiveView.SetElementOverrides(id, ogs);
                            _highlightedIds.Add(id);
                        }
                    }

                    t.Commit();
                }

                // تكبير على العنصر
                _uidoc.ShowElements(memberIds);
            }
            else
            {
                TaskDialog.Show("Info", "Select an in-place family first.");
            }
        }

        private void Create3DViewButton_Click(object sender, RoutedEventArgs e)
        {
            using (Transaction t = new Transaction(_doc, "Create 3D View for In-Place Families"))
            {
                t.Start();

                ViewFamilyType viewFamilyType = new FilteredElementCollector(_doc)
                                                .OfClass(typeof(ViewFamilyType))
                                                .Cast<ViewFamilyType>()
                                                .FirstOrDefault(vft => vft.ViewFamily == ViewFamily.ThreeDimensional);

                if (viewFamilyType == null)
                {
                    TaskDialog.Show("Error", "No 3D view family type found.");
                    t.RollBack();
                    return;
                }

                View3D view3D = View3D.CreateIsometric(_doc, viewFamilyType.Id);
                view3D.Name = "All Model In-Place";

                // عزل العناصر
                ICollection<ElementId> allIds = _inPlaceInstances.Select(fi => fi.Id).ToList();
                view3D.IsolateElementsTemporary(allIds);

                t.Commit();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // إزالة أي highlight متبقي
            using (Transaction t = new Transaction(_doc, "Clear Highlights"))
            {
                t.Start();
                foreach (var id in _highlightedIds)
                {
                    if (_doc.GetElement(id) != null)
                        _uidoc.ActiveView.SetElementOverrides(id, new OverrideGraphicSettings());
                }
                t.Commit();
            }

            this.Close();
        }
    }
}
