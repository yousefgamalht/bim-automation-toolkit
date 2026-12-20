//using Autodesk.Revit.UI;
//using Autodesk.Revit.Attributes;
//using System.Linq;
//using System.Text;
//using System.Windows;

//namespace ArchimidTools.Commands
//{
//    [Transaction(TransactionMode.Manual)]
//    public class ListPostableCommands : IExternalCommand
//    {
//        public Result Execute(ExternalCommandData commandData, ref string message, Autodesk.Revit.DB.ElementSet elements)
//        {
//            UIApplication uiapp = commandData.Application;

//            string keyword = Microsoft.VisualBasic.Interaction.InputBox(
//                "Enter keyword to search in Revit commands:",
//                "Search Postable Commands",
//                "explode"
//            );

//            if (string.IsNullOrWhiteSpace(keyword))
//            {
//                MessageBox.Show("No keyword entered.");
//                return Result.Cancelled;
//            }

//            keyword = keyword.ToLower();
//            var cmds = RevitCommandId.GetPostableCommandIds(); // موجودة في Revit 2024

//            StringBuilder sb = new StringBuilder();
//            foreach (var cmd in cmds)
//            {
//                // بدل GetName() لو فيه مشاكل، خلي العرض = Name نفسه
//                string internalName = cmd.Name;
//                string displayName = internalName; // GetName() optional

//                if (internalName.ToLower().Contains(keyword) || displayName.ToLower().Contains(keyword))
//                {
//                    sb.AppendLine($"Internal: {internalName} | Display: {displayName}");
//                }
//            }

//            if (sb.Length == 0)
//                MessageBox.Show("No matching commands found.");
//            else
//                MessageBox.Show(sb.ToString(), "Search Results");

//            return Result.Succeeded;
//        }
//    }
//}
