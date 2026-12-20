using System;
using System.Collections.Generic;
using System.Linq;
using Xbim.Ifc;
using Xbim.Ifc4.Interfaces;

namespace ArchimidTools
{
    public static class IfcLoader
    {
        public static List<IfcElementInfo> LoadIfcElements(string filePath)
        {
            var results = new List<IfcElementInfo>();

            try
            {
                using (var model = IfcStore.Open(filePath))
                {
                    // نجيب كل المنتجات (IfcProduct)
                    var products = model.Instances.OfType<IIfcProduct>();

                    foreach (var product in products)
                    {
                        string name = product.Name ?? "<Unnamed>";
                        // ExpressType قد يعطي IfcWall, IfcDoor, ... 
                        string ifcClass = product.ExpressType?.ExpressName ?? product.GetType().Name;
                        results.Add(new IfcElementInfo { Name = name, IfcClass = ifcClass });
                    }
                }
            }
            catch (Exception)
            {
                // لو فشل القراءة نرجع قائمة فاضية
            }

            return results;
        }
    }
}
