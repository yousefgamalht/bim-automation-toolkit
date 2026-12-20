using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.IO;
using System.Reflection;

namespace ArchimidTools
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class ReloadCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                string dllSource = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ArchimidToolsReal.dll");
                string dllTarget = Path.Combine(Path.GetTempPath(), "ArchimidToolsReal_Shadow.dll");

                // انسخ النسخة الجديدة
                File.Copy(dllSource, dllTarget, true);

                // اعمل Load من النسخة الجديدة
                Assembly loadedAssembly = Assembly.LoadFrom(dllTarget);

                // ممكن تنادي كلاس او ميثود من النسخة الجديدة
                Type entryType = loadedAssembly.GetType("ArchimidTools.EntryPoint");
                entryType.GetMethod("Init").Invoke(null, null);

                TaskDialog.Show("Reload", "Plugin reloaded successfully!");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.ToString();
                return Result.Failed;
            }
        }
    }
}
