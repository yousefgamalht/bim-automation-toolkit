using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    public static class RoomUtils
    {
        private static bool IsPointInsideBBox(XYZ point, BoundingBoxXYZ bbox)
        {
            return point.X >= bbox.Min.X && point.X <= bbox.Max.X &&
                   point.Y >= bbox.Min.Y && point.Y <= bbox.Max.Y &&
                   point.Z >= bbox.Min.Z && point.Z <= bbox.Max.Z;
        }

        // جلب كل العناصر اللي جوا الرووم بالكامل بناءً على BoundingBox + فلترة بالكيتيجوري
        public static List<Element> GetElementsInRoom(Document activeDoc, Room room, Transform roomTransform = null, List<BuiltInCategory> categories = null)
        {
            List<Element> elementsInRoom = new List<Element>();
            BoundingBoxXYZ roomBBox = room.get_BoundingBox(null);
            if (roomBBox == null) return elementsInRoom;

            // تطبيق transform لو الغرفة في linked doc
            XYZ TransformPoint(XYZ p) => roomTransform != null ? roomTransform.OfPoint(p) : p;

            var collector = new FilteredElementCollector(activeDoc)
                .WhereElementIsNotElementType()
                .Where(e => e.Category != null && e.Id != room.Id);

            foreach (Element elem in collector)
            {
                if (categories != null && categories.Count > 0 && !categories.Contains((BuiltInCategory)elem.Category.Id.IntegerValue))
                    continue;

                BoundingBoxXYZ elemBBox = elem.get_BoundingBox(null);
                if (elemBBox == null) continue;

                XYZ min = TransformPoint(elemBBox.Min);
                XYZ max = TransformPoint(elemBBox.Max);

                if (IsPointInsideBBox(min, roomBBox) && IsPointInsideBBox(max, roomBBox))
                    elementsInRoom.Add(elem);
            }

            return elementsInRoom;
        }

        // جلب كل Categories متاحة في الموديل
        public static List<BuiltInCategory> GetModelCategories(Document doc)
        {
            return new FilteredElementCollector(doc)
                .WhereElementIsNotElementType()
                .Select(e => e.Category)
                .Where(c => c != null)
                .Select(c => (BuiltInCategory)c.Id.IntegerValue)
                .Distinct()
                .OrderBy(c => c.ToString())
                .ToList();
        }

        // جلب كل Rooms في Active Doc + كل Linked Docs
        public static List<(Room room, Transform transform)> GetAllRoomsWithTransform(Document activeDoc)
        {
            List<(Room room, Transform transform)> rooms = new List<(Room room, Transform transform)>();

            // الغرف في Active Document
            var activeRooms = new FilteredElementCollector(activeDoc)
                .OfClass(typeof(SpatialElement))
                .OfType<Room>()
                .Where(r => r != null)
                .ToList();
            rooms.AddRange(activeRooms.Select(r => (r, Transform.Identity)));

            // الغرف في Linked Documents
            var linkInstances = new FilteredElementCollector(activeDoc)
                .OfClass(typeof(RevitLinkInstance))
                .OfType<RevitLinkInstance>()
                .Where(l => l.GetLinkDocument() != null)
                .ToList();

            foreach (var link in linkInstances)
            {
                Document linkDoc = link.GetLinkDocument();
                Transform linkTransform = link.GetTransform();

                var linkRooms = new FilteredElementCollector(linkDoc)
                    .OfClass(typeof(SpatialElement))
                    .OfType<Room>()
                    .Where(r => r != null)
                    .ToList();

                rooms.AddRange(linkRooms.Select(r => (r, linkTransform)));
            }

            return rooms;
        }
    }
}
