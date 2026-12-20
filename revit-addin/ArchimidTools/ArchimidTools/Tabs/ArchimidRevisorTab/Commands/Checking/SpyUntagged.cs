using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class SpyUntagged : IExternalCommand
    {
        // Categories that usually support tags
        private static readonly BuiltInCategory[] TaggableCategories =
        {
            BuiltInCategory.OST_Walls,
            BuiltInCategory.OST_Doors,
            BuiltInCategory.OST_Windows,
            BuiltInCategory.OST_Furniture,
            BuiltInCategory.OST_Ceilings,
            BuiltInCategory.OST_Rooms,
            BuiltInCategory.OST_Columns,
            BuiltInCategory.OST_Floors,
            BuiltInCategory.OST_StructuralFraming,
            BuiltInCategory.OST_StructuralColumns,
            BuiltInCategory.OST_CurtainWallPanels,
            BuiltInCategory.OST_GenericModel
        };

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            View activeView = doc.ActiveView;

            try
            {
                // Collect all taggable elements in current view
                var allElements = new FilteredElementCollector(doc, activeView.Id)
                    .WhereElementIsNotElementType()
                    .Where(e => IsTaggable(e))   // filter to taggable only
                    .ToList();

                // Collect all IndependentTags in current view
                var allTags = new FilteredElementCollector(doc, activeView.Id)
                    .OfClass(typeof(IndependentTag))
                    .Cast<IndependentTag>()
                    .ToList();

                // Filter untagged
                var untaggedElements = allElements
                    .Where(e =>
                    {
                        bool hasTag = allTags.Any(tag =>
                        {
                            var taggedIds = tag.GetTaggedLocalElementIds();
                            return taggedIds.Contains(e.Id);
                        });
                        return !hasTag;
                    })
                    .ToList();

                if (untaggedElements.Count == 0)
                {
                    TaskDialog.Show("Spy Untagged", "No untagged taggable elements in current view.");
                    return Result.Succeeded;
                }

                // Convert to simple data for WPF
                var elementData = untaggedElements.Select(e => new SpyElementData
                {
                    Id = e.Id,
                    Name = e.Name,
                    Type = e.Category?.Name ?? e.GetType().Name
                }).ToList();

                SpyUntaggedWindow window = new SpyUntaggedWindow(uidoc, elementData);
                window.ShowDialog();

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        private bool IsTaggable(Element e)
        {
            if (e.Category == null) return false;
            BuiltInCategory bic = (BuiltInCategory)e.Category.Id.IntegerValue;
            return TaggableCategories.Contains(bic);
        }
    }

    public class SpyElementData
    {
        public ElementId Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }

        public override string ToString()
        {
            return $"{Name} ({Type})";
        }
    }
}
