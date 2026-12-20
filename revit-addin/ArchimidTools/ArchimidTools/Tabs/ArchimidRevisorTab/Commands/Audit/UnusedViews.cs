using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class UnusedViews : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, Autodesk.Revit.DB.ElementSet elements)
        {
            var uidoc = commandData.Application.ActiveUIDocument;
            var window = new UnusedViewsWindow(uidoc);
            window.ShowDialog();
            return Result.Succeeded;
        }
    }
}
