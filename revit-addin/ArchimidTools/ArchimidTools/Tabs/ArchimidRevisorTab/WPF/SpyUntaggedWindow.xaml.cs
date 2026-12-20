using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ArchimidTools
{
    public partial class SpyUntaggedWindow : Window
    {
        private UIDocument uidoc;
        private List<SpyElementData> elements;
        private ElementId previousId = null;

        public SpyUntaggedWindow(UIDocument uidoc, List<SpyElementData> elements)
        {
            InitializeComponent();
            this.uidoc = uidoc;
            this.elements = elements;

            ElementsListBox.ItemsSource = elements;
        }

        private void ElementsListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ElementsListBox.SelectedItem is SpyElementData selected)
                Highlight(selected);
        }

        private void HighlightButton_Click(object sender, RoutedEventArgs e)
        {
            if (ElementsListBox.SelectedItem is SpyElementData selected)
                Highlight(selected);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            ResetPreviousHighlight();
            this.Close();
        }

        private void Highlight(SpyElementData selected)
        {
            Document doc = uidoc.Document;
            View activeView = doc.ActiveView;

            using (Transaction tx = new Transaction(doc, "Highlight Element"))
            {
                tx.Start();

                // reset the old one first
                if (previousId != null)
                {
                    activeView.SetElementOverrides(previousId, new OverrideGraphicSettings());
                }

                // apply new red override
                OverrideGraphicSettings ogs = new OverrideGraphicSettings();
                ogs.SetProjectionLineColor(new Color(255, 0, 0));
                ogs.SetSurfaceForegroundPatternColor(new Color(255, 0, 0));

                activeView.SetElementOverrides(selected.Id, ogs);

                tx.Commit();
            }

            uidoc.ShowElements(new List<ElementId> { selected.Id });
            previousId = selected.Id;
        }

        private void ResetPreviousHighlight()
        {
            if (previousId != null)
            {
                using (Transaction tx = new Transaction(uidoc.Document, "Reset Highlight"))
                {
                    tx.Start();
                    uidoc.Document.ActiveView.SetElementOverrides(previousId, new OverrideGraphicSettings());
                    tx.Commit();
                }
                previousId = null;
            }
        }
    }
}
