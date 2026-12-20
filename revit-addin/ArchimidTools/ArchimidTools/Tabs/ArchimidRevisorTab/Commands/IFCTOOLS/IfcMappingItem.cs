using Autodesk.Revit.DB;

namespace ArchimidTools
{
    public class IfcMappingItem
    {
        public ElementId ElementId { get; set; }
        public string RevitName { get; set; }
        public string RevitCategory { get; set; }
        public string IfcClass { get; set; }
        public string IfcGlobalId { get; set; }
        public string ExportType { get; set; } // قابل للتعديل من المستخدم
    }
}
