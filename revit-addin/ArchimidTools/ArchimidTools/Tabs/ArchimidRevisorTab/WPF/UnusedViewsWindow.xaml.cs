using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ArchimidTools
{
    public partial class UnusedViewsWindow : Window
    {
        private UIDocument _uidoc;
        private Document _doc;
        public ObservableCollection<ViewItem> ViewsList { get; set; }

        public UnusedViewsWindow(UIDocument uidoc)
        {
            InitializeComponent();
            _uidoc = uidoc;
            _doc = uidoc.Document;
            LoadViews();
        }

        private void LoadViews()
        {
            // Collect all views already placed on sheets
            var placedViewIds = new FilteredElementCollector(_doc)
                .OfClass(typeof(Viewport))
                .Cast<Viewport>()
                .Select(vp => vp.ViewId)
                .ToHashSet();

            ViewsList = new ObservableCollection<ViewItem>(
                new FilteredElementCollector(_doc)
                .OfClass(typeof(View))
                .Cast<View>()
                .Where(v => !v.IsTemplate)
                .Where(v => !placedViewIds.Contains(v.Id)) // only unused
                .Where(v => v.ViewType != ViewType.ProjectBrowser) // exclude Project Browser
                .Where(v => v.ViewType != ViewType.SystemBrowser)  // exclude System Browser
                .Select(v => new ViewItem
                {
                    ElementId = v.Id,
                    Name = v.ViewType == ViewType.ThreeD ? "3D" : v.Name,
                    Type = v.ViewType.ToString(),
                    IsChecked = false
                })
                .OrderBy(v => v.Type)
                .ThenBy(v => v.Name)
            );

            ViewsDataGrid.ItemsSource = ViewsList;
        }

        private void CheckAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var view in ViewsList) view.IsChecked = true;
            ViewsDataGrid.Items.Refresh();
        }

        private void CheckNone_Click(object sender, RoutedEventArgs e)
        {
            foreach (var view in ViewsList) view.IsChecked = false;
            ViewsDataGrid.Items.Refresh();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var toDelete = ViewsList.Where(v => v.IsChecked).ToList();
            if (!toDelete.Any())
            {
                TaskDialog.Show("Unused Views", "No views selected for deletion.");
                return;
            }

            using (Transaction t = new Transaction(_doc, "Delete Unused Views"))
            {
                t.Start();
                foreach (var v in toDelete)
                {
                    try { _doc.Delete(v.ElementId); }
                    catch { /* skip protected views */ }
                }
                t.Commit();
            }

            LoadViews(); // refresh list
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class ViewItem
    {
        public ElementId ElementId { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsChecked { get; set; }
    }
}
