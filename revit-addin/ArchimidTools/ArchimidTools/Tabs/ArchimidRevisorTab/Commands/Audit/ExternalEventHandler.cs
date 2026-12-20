using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    public class BatchExplodeHandler : IExternalEventHandler
    {
        private UIApplication _uiapp;
        private Queue<ElementId> _ids = new Queue<ElementId>();

        public BatchExplodeHandler(UIApplication uiapp)
        {
            _uiapp = uiapp;
        }

        public string GetName() => "Batch CAD Explode";

        public void SetElements(IEnumerable<ElementId> ids)
        {
            _ids = new Queue<ElementId>(ids);
        }

        public void Execute(UIApplication app)
        {
            if (_ids.Count == 0) return;

            var uidoc = _uiapp.ActiveUIDocument;

            // ID للـ Explode command
            RevitCommandId cmd = RevitCommandId.LookupCommandId(
                "Dialog_Essentials_ImportInstanceExplode:Control_Essentials_ImportExplode"
            ) ?? RevitCommandId.LookupCommandId(
                "Dialog_Essentials_ImportInstanceExplode:Control_Essentials_ImportPartialExplode"
            );

            if (cmd == null)
            {
                TaskDialog.Show("Error", "Explode command not found in this Revit version.");
                return;
            }

            // نفجر عنصر واحد في كل تنفيذ
            var id = _ids.Dequeue();
            uidoc.Selection.SetElementIds(new[] { id });
            _uiapp.PostCommand(cmd);
        }
    }
}
