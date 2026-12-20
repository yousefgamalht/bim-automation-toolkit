using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class SpyCategoryCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, Autodesk.Revit.DB.ElementSet elements)
        {
            try
            {
                UIDocument uidoc = commandData.Application.ActiveUIDocument;
                Document doc = uidoc.Document;

                // Collect only real elements (exclude ElementTypes, Views, Groups)
                List<Element> elementList = new FilteredElementCollector(doc, doc.ActiveView.Id)
                    .WhereElementIsNotElementType()
                    .Where(e => e.Category != null)
                    .Where(e => !(e is View) && !(e is Group))
                    .ToList();

                if (elementList.Count == 0)
                {
                    TaskDialog.Show("Spy Category", "No elements found in this view.");
                    return Result.Succeeded;
                }

                // Open WPF Window
                SpyCategoryWindow window = new SpyCategoryWindow(uidoc, elementList);
                window.ShowDialog();

                return Result.Succeeded;
            }
            catch (System.Exception ex)
            {
                TaskDialog.Show("Spy Category Error", ex.ToString());
                return Result.Failed;
            }
        }
    }
}
