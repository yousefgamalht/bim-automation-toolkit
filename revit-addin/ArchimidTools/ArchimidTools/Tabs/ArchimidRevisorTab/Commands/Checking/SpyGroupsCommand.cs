using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class SpyGroupsCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                UIDocument uidoc = commandData.Application.ActiveUIDocument;
                Document doc = uidoc.Document;

                // Collect all groups in the active view
                List<Group> groups = new FilteredElementCollector(doc, doc.ActiveView.Id)
                                     .OfClass(typeof(Group))
                                     .Cast<Group>()
                                     .ToList();

                if (groups.Count == 0)
                {
                    TaskDialog.Show("Spy Groups", "No groups found in this view.");
                    return Result.Succeeded;
                }

                // Open WPF window and pass UIDocument + groups
                SpyGroupsWindow window = new SpyGroupsWindow(uidoc, groups);
                window.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Spy Groups Error", ex.ToString());
                return Result.Failed;
            }
        }
    }
}
