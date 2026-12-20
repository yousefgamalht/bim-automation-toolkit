using System;
using System.Collections.Generic;
using System.Linq;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace ArchimidTools
{
    public static class IfcReader
    {
        public static List<IfcElementInfo> LoadIfcElements(string filePath)
        {
            var list = new List<IfcElementInfo>();

            try
            {
                using (var model = IfcStore.Open(filePath))
                {
                    var products = model.Instances.OfType<IIfcProduct>();

                    foreach (var p in products)
                    {
                        string name = p.Name ?? string.Empty;
                        // ExpressType may be null; fallback to type name
                        string ifcClass = null;
                        try
                        {
                            ifcClass = p.ExpressType?.Name ?? p.GetType().Name;
                        }
                        catch
                        {
                            ifcClass = p.GetType().Name;
                        }

                        string gid = null;
                        try
                        {
                            if (p is IIfcRoot root && root.GlobalId != null)
                                gid = root.GlobalId.ToString();
                        }
                        catch { /* ignore */ }

                        list.Add(new IfcElementInfo
                        {
                            Name = name,
                            IfcClass = ifcClass,
                            GlobalId = gid
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // لو حصل خطأ في القراءة هترجع قائمة فاضية، لكن نقدر نظهر رسالة من الواجهة
                System.Diagnostics.Debug.WriteLine("IfcReader error: " + ex.Message);
            }

            return list;
        }
    }
}
