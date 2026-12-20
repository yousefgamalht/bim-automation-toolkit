using ArchimidTools;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

public class SaveExportAsHandler : IExternalEventHandler
{
    private Document _doc;
    private List<ElementMapping> _elements;

    public SaveExportAsHandler(Document doc, List<ElementMapping> elements)
    {
        _doc = doc;
        _elements = elements;
    }

    public void Execute(UIApplication app)
    {
        try
        {
            // 1️⃣ تعديل Instance parameters (Export As + IFC Predefined Type)
            using (Transaction t = new Transaction(_doc, "Save Instance Parameters"))
            {
                t.Start();
                foreach (var m in _elements)
                {
                    Element el = _doc.GetElement(new ElementId(m.ElementId));
                    if (el == null) continue;

                    if (el.Id != el.GetTypeId()) // Instance فقط
                    {
                        var pExport = el.LookupParameter("Export to IFC As");
                        if (pExport != null && pExport.StorageType == StorageType.String)
                            pExport.Set(m.ExportAs ?? "");

                        var pIfcPredef = el.LookupParameter("IFC Predefined Type");
                        if (pIfcPredef != null && pIfcPredef.StorageType == StorageType.String)
                            pIfcPredef.Set(m.IfcPredefinedType ?? "");
                    }
                }
                t.Commit();
            }

            // 2️⃣ تعديل Type parameters (Export Type + Type IFC Predefined Type)
            Dictionary<ElementId, ElementMapping> typeValues = new Dictionary<ElementId, ElementMapping>();
            foreach (var m in _elements)
            {
                Element el = _doc.GetElement(new ElementId(m.ElementId));
                if (el == null) continue;

                Element type = _doc.GetElement(el.GetTypeId());
                if (type == null || typeValues.ContainsKey(type.Id)) continue;

                typeValues[type.Id] = m; // آخر قيمة لكل Type
            }

            foreach (var kvp in typeValues)
            {
                Element type = _doc.GetElement(kvp.Key);
                var m = kvp.Value;

                using (Transaction t = new Transaction(_doc, $"Save Type Parameters - {type.Name}"))
                {
                    t.Start();

                    var pExportType = type.LookupParameter("Export Type to IFC As");
                    if (pExportType != null && pExportType.StorageType == StorageType.String)
                        pExportType.Set(m.ExportAsType ?? "");

                    var pTypeIfcPredef = type.LookupParameter("Type IFC Predefined Type");
                    if (pTypeIfcPredef != null && pTypeIfcPredef.StorageType == StorageType.String)
                        pTypeIfcPredef.Set(m.TypeIfcPredefinedType ?? "");

                    t.Commit();
                }
            }

            TaskDialog.Show("Success", "Export parameters saved successfully!");
        }
        catch (System.Exception ex)
        {
            TaskDialog.Show("Error", "Failed to save Export parameters:\n" + ex.Message);
        }
    }

    public string GetName() => "Save Export As Handler";
}
