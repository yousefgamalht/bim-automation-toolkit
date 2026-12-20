using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Linq;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)] // Transaction attribute assigned
    public class ClearAllGroups : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, Autodesk.Revit.DB.ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;

            try
            {
                // Start the transaction
                using (Transaction tx = new Transaction(doc, "Clear All Groups"))
                {
                    tx.Start();

                    // 1. Ungroup all group instances
                    var groupInstances = new FilteredElementCollector(doc)
                        .OfClass(typeof(Group))
                        .Cast<Group>()
                        .ToList();

                    foreach (var group in groupInstances)
                    {
                        try
                        {
                            group.UngroupMembers();
                        }
                        catch
                        {
                            // Ignore if can't ungroup
                        }
                    }

                    // 2. Delete all group types (definitions)
                    var groupTypes = new FilteredElementCollector(doc)
                        .OfClass(typeof(GroupType))
                        .Cast<GroupType>()
                        .Select(g => g.Id)
                        .ToList();

                    if (groupTypes.Count > 0)
                        doc.Delete(groupTypes);

                    tx.Commit();
                }

                TaskDialog.Show("Success", "All groups have been ungrouped and deleted.");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
