using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace ArchimidTools
{
    public class RoomSelectionData
    {
        public string RoomNumber { get; set; }
        public string RoomName { get; set; }
        public List<Element> Elements { get; set; }
        public bool IsChecked { get; set; } = false;
        public string Display => $"{RoomNumber} - {RoomName}";

        // ===== Categories داخل الغرفة =====
        public List<CategorySelectionData> Categories { get; set; } = new List<CategorySelectionData>();
    }

    public class CategorySelectionData
    {
        public BuiltInCategory Category { get; set; }
        public bool IsChecked { get; set; } = true;
        public string Name => Category.ToString();
    }
}
