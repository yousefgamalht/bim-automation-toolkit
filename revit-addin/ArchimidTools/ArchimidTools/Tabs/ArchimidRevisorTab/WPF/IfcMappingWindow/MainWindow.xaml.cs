using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace ArchimidTools
{
    public partial class IfcMappingWindow : Window
    {
        private Document _doc;
        private UIDocument _uidoc;
        private List<ElementMapping> _allElements;
        public List<string> IfcClasses { get; set; } = new List<string>();

        private ExternalEvent _saveEvent;
        private SaveExportAsHandler _saveHandler;

        public IfcMappingWindow(UIDocument uidoc)
        {
            InitializeComponent();
            _uidoc = uidoc;
            _doc = uidoc.Document;

            LoadElements();
            MappingGrid.ItemsSource = _allElements;

            // ExternalEvent setup
            _saveHandler = new SaveExportAsHandler(_doc, _allElements);
            _saveEvent = ExternalEvent.Create(_saveHandler);
        }

        private void LoadElements()
        {
            _allElements = new List<ElementMapping>();
            var collector = new FilteredElementCollector(_doc)
                                .WhereElementIsNotElementType()
                                .Where(e => e.Category != null);

            foreach (var e in collector)
            {
                // Instance parameters
                string exportAs = e.LookupParameter("Export to IFC As")?.AsString() ?? "";
                string ifcPredef = e.LookupParameter("IFC Predefined Type")?.AsString() ?? "";

                // Type parameters
                Element type = _doc.GetElement(e.GetTypeId());
                string exportAsType = type?.LookupParameter("Export Type to IFC As")?.AsString() ?? "";
                string typeIfcPredef = type?.LookupParameter("Type IFC Predefined Type")?.AsString() ?? "";

                _allElements.Add(new ElementMapping
                {
                    ElementId = e.Id.IntegerValue,
                    Name = e.Name,
                    Category = e.Category.Name,
                    IfcClass = "",
                    ExportAs = exportAs,
                    ExportAsType = exportAsType,
                    IfcPredefinedType = ifcPredef,
                    TypeIfcPredefinedType = typeIfcPredef
                });
            }
        }


        private void Search_TextChanged(object sender, TextChangedEventArgs e)
        {
            string nameFilter = SearchNameBox.Text.ToLower();
            string categoryFilter = SearchCategoryBox.Text.ToLower();
            string ifcFilter = SearchIfcClassBox.Text.ToLower();

            var filtered = _allElements.Where(x =>
                (string.IsNullOrEmpty(nameFilter) || (!string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Contains(nameFilter))) &&
                (string.IsNullOrEmpty(categoryFilter) || (!string.IsNullOrEmpty(x.Category) && x.Category.ToLower().Contains(categoryFilter))) &&
                (string.IsNullOrEmpty(ifcFilter) || (!string.IsNullOrEmpty(x.IfcClass) && x.IfcClass.ToLower().Contains(ifcFilter)))
            ).ToList();

            MappingGrid.ItemsSource = filtered;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _saveEvent.Raise(); // يطلب من Revit تنفيذ الـ Transaction بأمان
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private Dictionary<string, string> _ifcElementClassesByTag = new Dictionary<string, string>();

        private void LoadIfc_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "IFC Files|*.ifc";
            if (ofd.ShowDialog() != true) return;

            string path = ofd.FileName;
            LoadIfcClassesFromFile(path);

            int matched = 0;
            int unmatched = 0;

            foreach (var el in _allElements)
            {
                string idStr = el.ElementId.ToString();

                if (_ifcElementClassesByTag.ContainsKey(idStr))
                {
                    el.IfcClass = _ifcElementClassesByTag[idStr];
                    matched++;
                }
                else
                {
                    el.IfcClass = "";
                    unmatched++;
                }
            }

            IfcClasses.Sort();
            MappingGrid.Items.Refresh();

            MessageBox.Show(
                $"Loaded {IfcClasses.Count} IFC classes\n" +
                $"Total Revit elements: {_allElements.Count}\n" +
                $"Matched by Tag: {matched}\n" +
                $"Unmatched (no Tag): {unmatched}",
                "IFC Mapping Report"
            );
        }

        private void LoadIfcClassesFromFile(string path)
        {
            IfcClasses.Clear();
            _ifcElementClassesByTag.Clear();

            using (var model = IfcStore.Open(path))
            {
                var products = model.Instances.OfType<IIfcProduct>();
                foreach (var p in products)
                {
                    string cls = p.ExpressType?.Name ?? "IfcBuildingElementProxy";

                    if (p is IIfcElement element && element.Tag != null)
                    {
                        string cleanedTag = element.Tag.ToString().Trim();

                        if (int.TryParse(cleanedTag, out int tagInt))
                        {
                            string key = tagInt.ToString();
                            if (!_ifcElementClassesByTag.ContainsKey(key))
                                _ifcElementClassesByTag[key] = cls;

                            if (!IfcClasses.Contains(cls))
                                IfcClasses.Add(cls);
                        }
                    }
                }
            }
        }

        private void Debug_Click(object sender, RoutedEventArgs e)
        {
            int matched = 0;
            int unmatched = 0;

            foreach (var el in _allElements)
            {
                string idStr = el.ElementId.ToString();

                if (_ifcElementClassesByTag.ContainsKey(idStr))
                {
                    el.IfcClass = _ifcElementClassesByTag[idStr];
                    matched++;
                }
                else
                {
                    el.IfcClass = "";
                    unmatched++;
                }
            }

            MessageBox.Show(
                $"Loaded {IfcClasses.Count} IFC classes\n" +
                $"Total Revit elements: {_allElements.Count}\n" +
                $"Matched by Tag: {matched}\n" +
                $"Unmatched (no Tag): {unmatched}",
                "IFC Mapping Report"
            );
        }

        private void Show_Click(object sender, RoutedEventArgs e)
        {
            if (MappingGrid.SelectedItem is ElementMapping selected)
            {
                ElementId id = new ElementId(selected.ElementId);
                _uidoc.ShowElements(id);
                _uidoc.Selection.SetElementIds(new List<ElementId> { id });
            }
        }
    }

    public class ElementMapping
    {
        public int ElementId { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public string IfcClass { get; set; }

        // موجود بالفعل
        public string ExportAs { get; set; }
        public string ExportAsType { get; set; }

        // ✅ جديدين
        public string IfcPredefinedType { get; set; } // Instance parameter
        public string TypeIfcPredefinedType { get; set; } // Type parameter
    }

}
