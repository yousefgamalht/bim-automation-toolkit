using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class AutoFillRoomFinishesCommand : IExternalCommand
    {
        public static UIDocument UiDoc;
        public static Document Doc;

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UiDoc = commandData.Application.ActiveUIDocument;
            Doc = UiDoc.Document;

            var win = new AutoFillWindow();
            win.ShowDialog();

            return Result.Succeeded;
        }

        public static List<Room> GetRooms()
        {
            return new FilteredElementCollector(Doc)
                .OfCategory(BuiltInCategory.OST_Rooms)
                .WhereElementIsNotElementType()
                .OfType<Room>()
                .ToList();
        }

        public static void FillRoomFinishes(Room room, List<BuiltInCategory> categories, string paramChoice)
        {
            if (room == null || categories == null || categories.Count == 0) return;

            BoundingBoxXYZ roomBBox = room.get_BoundingBox(null);
            if (roomBBox == null) return;

            using (Transaction t = new Transaction(Doc, "Fill Room Finishes"))
            {
                t.Start();

                foreach (var cat in categories)
                {
                    var elems = new FilteredElementCollector(Doc)
                        .OfCategory(cat)
                        .WhereElementIsNotElementType()
                        .Where(e => IsElementFullyInsideRoom(e, roomBBox))
                        .ToList();

                    if (cat == BuiltInCategory.OST_Walls)
                    {
                        var walls = elems.OfType<Wall>().ToList();

                        string baseFinishes = string.Join(" / ",
                            walls.Where(w =>
                            {
                                double hFt = w.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
                                double hM = hFt * 0.3048; // قدم -> متر
                                return hM <= 1.2;
                            })
                            .Select(w => GetTypeParamValue(w, paramChoice))
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Distinct());

                        string wallFinishes = string.Join(" / ",
                            walls.Where(w =>
                            {
                                double hFt = w.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM)?.AsDouble() ?? 0.0;
                                double hM = hFt * 0.3048;
                                return hM > 1.2;
                            })
                            .Select(w => GetTypeParamValue(w, paramChoice))
                            .Where(s => !string.IsNullOrWhiteSpace(s))
                            .Distinct());

                        Parameter baseParam = room.LookupParameter("Base Finish");
                        if (baseParam != null && !baseParam.IsReadOnly)
                            baseParam.Set(baseFinishes);

                        Parameter wallParam = room.LookupParameter("Wall Finish");
                        if (wallParam != null && !wallParam.IsReadOnly)
                            wallParam.Set(wallFinishes);
                    }
                    else if (cat == BuiltInCategory.OST_Floors)
                    {
                        string floorFinishes = string.Join(" / ",
                            elems.Select(e => GetTypeParamValue(e, paramChoice))
                                 .Where(s => !string.IsNullOrWhiteSpace(s))
                                 .Distinct());

                        Parameter param = room.LookupParameter("Floor Finish");
                        if (param != null && !param.IsReadOnly)
                            param.Set(floorFinishes);
                    }
                    else if (cat == BuiltInCategory.OST_Ceilings)
                    {
                        string ceilingFinishes = string.Join(" / ",
                            elems.Select(e => GetTypeParamValue(e, paramChoice))
                                 .Where(s => !string.IsNullOrWhiteSpace(s))
                                 .Distinct());

                        Parameter param = room.LookupParameter("Ceiling Finish");
                        if (param != null && !param.IsReadOnly)
                            param.Set(ceilingFinishes);
                    }
                }

                t.Commit();
            }
        }

        private static string GetTypeParamValue(Element e, string choice)
        {
            if (e == null) return string.Empty;

            ElementType type = Doc.GetElement(e.GetTypeId()) as ElementType;
            if (type == null) return string.Empty;

            if (choice == "Type Mark")
            {
                // نحاول بالاسم أولاً، ولو فاضي/غير موجود نسيّبها فاضية
                return type.LookupParameter("Type Mark")?.AsString() ?? string.Empty;
            }
            else // "Description"
            {
                // بعض القوالب عندها BuiltInParameter للوصف، وبعضها باسم "Description"
                string desc = type.LookupParameter("Description")?.AsString();
                if (!string.IsNullOrWhiteSpace(desc)) return desc;

#if REVIT_2021_OR_OLDER
                // في 2021 وما قبله ممكن تستخدم BuiltInParameter.ALL_MODEL_DESCRIPTION
                Parameter p = type.get_Parameter(BuiltInParameter.ALL_MODEL_DESCRIPTION);
                if (p != null) return p.AsString() ?? string.Empty;
#endif
                return string.Empty;
            }
        }

        private static bool IsElementFullyInsideRoom(Element elem, BoundingBoxXYZ roomBBox)
        {
            BoundingBoxXYZ elemBBox = elem.get_BoundingBox(null);
            if (elemBBox == null) return false;

            return elemBBox.Min.X >= roomBBox.Min.X && elemBBox.Max.X <= roomBBox.Max.X &&
                   elemBBox.Min.Y >= roomBBox.Min.Y && elemBBox.Max.Y <= roomBBox.Max.Y &&
                   elemBBox.Min.Z >= roomBBox.Min.Z && elemBBox.Max.Z <= roomBBox.Max.Z;
        }
    }
}
