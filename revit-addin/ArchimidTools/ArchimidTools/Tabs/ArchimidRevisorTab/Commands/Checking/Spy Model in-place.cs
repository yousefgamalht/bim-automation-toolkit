using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class SpyModelIn_place : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // جمع كل عناصر In-Place Families في الـ Active View
            List<FamilyInstance> inPlaceInstances = new FilteredElementCollector(doc, doc.ActiveView.Id)
                                                    .OfClass(typeof(FamilyInstance))
                                                    .Cast<FamilyInstance>()
                                                    .Where(fi => fi.Symbol.Family.IsInPlace)
                                                    .ToList();

            if (inPlaceInstances.Count == 0)
            {
                TaskDialog.Show("Spy Model In-Place", "No in-place families found in this view.");
                return Result.Succeeded;
            }

            // فتح نافذة WPF بشكل modal
            SpyModelInPlaceWindow window = new SpyModelInPlaceWindow(uidoc, inPlaceInstances);
            window.ShowDialog();

            return Result.Succeeded;
        }
    }
}
