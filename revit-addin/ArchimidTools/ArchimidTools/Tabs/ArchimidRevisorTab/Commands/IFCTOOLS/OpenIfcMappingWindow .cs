using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class OpenIfcMappingWindow : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // ناخد الـ UIDocument بدل Document
            UIDocument uidoc = commandData.Application.ActiveUIDocument;

            // نمرره للـ window
            var window = new IfcMappingWindow(uidoc);
            window.Topmost = true; // لو عايزها دايمًا فوق
            window.Show();          // non-modal


            return Result.Succeeded;
        }
    }
}
