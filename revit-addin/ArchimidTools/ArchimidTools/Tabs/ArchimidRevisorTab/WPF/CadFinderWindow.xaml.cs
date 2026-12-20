using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ArchimidTools
{
    public partial class CadFinderWindow : Window
    {
        private UIDocument _uidoc;
        private Document _doc;
        private List<CadInfo> _cadInfos;

        public CadFinderWindow(ExternalCommandData commandData)
        {
            InitializeComponent();

            _uidoc = commandData.Application.ActiveUIDocument;
            _doc = _uidoc.Document;

            LoadCadLinks();
        }

        private void LoadCadLinks()
        {
            string projectName = _doc.Title;
            string projectPath = _doc.PathName;
            ProjectInfo.Text = $"Project: {projectName}\nPath: {projectPath}";

            var cadLinks = new FilteredElementCollector(_doc)
                .OfClass(typeof(ImportInstance))
                .Cast<ImportInstance>()
                .OrderBy(x => x.Name)
                .ToList();

            if (cadLinks.Count == 0)
            {
                MessageBox.Show("No CAD (DWG) links or imports found in the project.",
                                "CAD Finder",
                                MessageBoxButton.OK,
                                MessageBoxImage.Information);
                this.Close();
                return;
            }

            CadCountText.Text = $"Total CAD Files: {cadLinks.Count}";
            _cadInfos = new List<CadInfo>();

            foreach (var cad in cadLinks)
            {
                string cadFileName = GetCADFileName(cad);

                string viewName = "—";
                string viewType = "—";
                string levelName = "—";
                string worksetName = "—";
                bool isLinked = cad.IsLinked;

                WorksetId wsId = cad.WorksetId;
                if (wsId != WorksetId.InvalidWorksetId)
                {
                    Workset ws = _doc.GetWorksetTable().GetWorkset(wsId);
                    if (ws != null)
                        worksetName = ws.Name;
                }

                ElementId levelId = cad.LevelId;
                if (levelId != ElementId.InvalidElementId)
                {
                    Level level = _doc.GetElement(levelId) as Level;
                    if (level != null)
                        levelName = level.Name;
                }

                View view = _doc.GetElement(cad.OwnerViewId) as View;
                if (view != null)
                {
                    viewName = view.Name;
                    viewType = view.ViewType.ToString();
                }

                bool isVisible = IsElementVisible(cad, view);

                _cadInfos.Add(new CadInfo
                {
                    Id = cad.Id.IntegerValue,
                    Name = cadFileName,
                    IsLinked = isLinked,
                    ViewName = viewName,
                    ViewType = viewType,
                    IsVisible = isVisible,
                    LevelName = levelName,
                    WorksetName = worksetName,
                    ElementRef = cad,
                    OwnerView = view
                });
            }

            CadGrid.ItemsSource = _cadInfos;
        }

        private string GetCADFileName(ImportInstance cad)
        {
            try
            {
                Document doc = cad.Document;
                ElementId typeId = cad.GetTypeId();
                if (typeId == ElementId.InvalidElementId)
                    return cad.Name ?? "Unnamed";

                // هات نوع الـ Import
                Element typeElem = doc.GetElement(typeId);
                if (typeElem != null)
                {
                    // الاسم اللي ظاهر في Type Properties → Type
                    string typeName = typeElem.Name;
                    if (!string.IsNullOrEmpty(typeName))
                        return typeName;
                }

                // fallback لو فشل
                return cad.Name ?? "Unnamed CAD";
            }
            catch
            {
                return "Unnamed CAD";
            }
        }







        private bool IsElementVisible(ImportInstance cad, View view)
        {
            if (view == null) return true;
            try
            {
                return !view.GetCategoryHidden(cad.Category.Id);
            }
            catch
            {
                return true;
            }
        }

        private void CadGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            CadInfo selected = CadGrid.SelectedItem as CadInfo;
            if (selected != null)
            {
                ZoomToCad(selected);
            }
        }

        private void ZoomToCad(CadInfo cadInfo)
        {
            try
            {
                if (cadInfo.OwnerView != null)
                {
                    _uidoc.ActiveView = cadInfo.OwnerView;
                }

                _uidoc.ShowElements(cadInfo.ElementRef);
                _uidoc.Selection.SetElementIds(new List<ElementId> { cadInfo.ElementRef.Id });
            }
            catch
            {
                MessageBox.Show("Unable to focus on this CAD element.",
                                "CAD Finder",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
            }
        }
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                CadGrid.ItemsSource = null; // تنظيف البيانات القديمة
                LoadCadLinks();             // إعادة تحميلها
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to refresh CAD list:\n" + ex.Message,
                                "CAD Finder",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
            }
        }
    }
    

    public class CadInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsLinked { get; set; }
        public string ViewName { get; set; }
        public string ViewType { get; set; }
        public bool IsVisible { get; set; }
        public string LevelName { get; set; }
        public string WorksetName { get; set; }
        public ImportInstance ElementRef { get; set; }
        public View OwnerView { get; set; }
    }
}
