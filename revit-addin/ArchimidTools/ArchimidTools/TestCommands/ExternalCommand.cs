using Autodesk.Revit.UI;
using Autodesk.Revit.Attributes;

namespace ArchimidTools.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class ExampleCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, Autodesk.Revit.DB.ElementSet elements)
        {
            TaskDialog.Show("ArchimidTools", "Button clicked! Command executed successfully.");
            return Result.Succeeded;
        }
    }
}
