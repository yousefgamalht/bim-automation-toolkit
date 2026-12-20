using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class SelectRoomElementsCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uiDoc = commandData.Application.ActiveUIDocument;
            Document doc = uiDoc.Document;

            // الغرف من Active Doc + Linked Docs مع Transform لكل غرفة
            var roomsWithTransform = RoomUtils.GetAllRoomsWithTransform(doc);

            List<RoomSelectionData> roomsData = new List<RoomSelectionData>();
            List<BuiltInCategory> modelCategories = RoomUtils.GetModelCategories(doc);

            foreach (var (room, transform) in roomsWithTransform)
            {
                var elementsInRoom = RoomUtils.GetElementsInRoom(doc, room, transform);
                if (elementsInRoom.Count == 0) continue;

                RoomSelectionData roomData = new RoomSelectionData
                {
                    RoomName = room.Name,
                    RoomNumber = room.Number,
                    Elements = elementsInRoom,
                    IsChecked = true
                };

                // إضافة Categories
                var categoriesInRoom = elementsInRoom
                    .Select(e => (BuiltInCategory)e.Category.Id.IntegerValue)
                    .Distinct()
                    .Select(c => new CategorySelectionData { Category = c, IsChecked = true })
                    .ToList();

                roomData.Categories.AddRange(categoriesInRoom);
                roomsData.Add(roomData);
            }

            if (roomsData.Count == 0)
            {
                TaskDialog.Show("Info", "No elements fully inside rooms.");
                return Result.Succeeded;
            }

            // فتح WPF Window
            RoomSelectionWindow window = new RoomSelectionWindow(roomsData, uiDoc);
            window.ShowDialog();

            return Result.Succeeded;
        }
    }
}
