using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ArchimidTools
{
    public partial class SpyCategoryWindow : Window
    {
        private UIDocument _uidoc;
        private Document _doc;
        private List<Element> _elements;

        // Track highlighted elements
        private List<ElementId> _highlightedIds = new List<ElementId>();

        public SpyCategoryWindow(UIDocument uidoc, List<Element> elements)
        {
            InitializeComponent();

            _uidoc = uidoc;
            _doc = uidoc.Document;
            _elements = elements;

            var grouped = _elements
                .GroupBy(e => e.Category.Name)
                .OrderBy(g => g.Key)
                .ToList();

            CategoriesTreeView.ItemsSource = grouped;
        }

        private void HighlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (!(CategoriesTreeView.SelectedItem is Element selected))
            {
                MessageBox.Show("Select an element first.");
                return;
            }

            using (Transaction t = new Transaction(_doc, "Highlight Element"))
            {
                t.Start();

                // Clear previous highlights
                foreach (var id in _highlightedIds)
                {
                    if (_doc.GetElement(id) != null)
                        _uidoc.ActiveView.SetElementOverrides(id, new OverrideGraphicSettings());
                }
                _highlightedIds.Clear();

                // Apply new highlight
                OverrideGraphicSettings ogs = new OverrideGraphicSettings();
                ogs.SetProjectionLineColor(new Color(255, 0, 0)); // Red
                ogs.SetProjectionLineWeight(5);

                _uidoc.ActiveView.SetElementOverrides(selected.Id, ogs);
                _highlightedIds.Add(selected.Id);

                t.Commit();
            }

            // Zoom to selected element
            _uidoc.ShowElements(selected);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            // Clear all highlights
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
