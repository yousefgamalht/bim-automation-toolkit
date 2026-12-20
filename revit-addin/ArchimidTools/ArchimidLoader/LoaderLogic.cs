using Autodesk.Revit.UI;
using System;
using System.IO;
using System.Linq;
using System.Reflection;

namespace ArchimidTools
{
    public class ArchimidLoader : IExternalApplication
    {
        private Assembly realAssembly;
        private IExternalApplication realApp;
        private string tempFolder;

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                string loaderFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string realDllName = "ArchimidToolsReal.dll";
                string realDllPath = Path.Combine(loaderFolder, realDllName);

                if (!File.Exists(realDllPath))
                {
                    TaskDialog.Show("ArchimidTools Loader",
                        $"Could not find {realDllName} in {loaderFolder}");
                    return Result.Failed;
                }

                // Create temp folder
                tempFolder = Path.Combine(Path.GetTempPath(), "ArchimidTools");
                if (!Directory.Exists(tempFolder))
                    Directory.CreateDirectory(tempFolder);

                // Copy all DLLs from loader folder to temp
                foreach (var dllPath in Directory.GetFiles(loaderFolder, "*.dll"))
                {
                    string fileName = Path.GetFileName(dllPath);
                    string destPath = Path.Combine(tempFolder, fileName);
                    File.Copy(dllPath, destPath, true);
                }

                string tempDllPath = Path.Combine(tempFolder, realDllName);

                // Load the DLL from temp
                realAssembly = Assembly.LoadFrom(tempDllPath);

                Type realAppType = realAssembly.GetType("ArchimidTools.App");
                if (realAppType == null)
                {
                    TaskDialog.Show("ArchimidTools Loader",
                        "Could not find ArchimidTools.App type in DLL.");
                    return Result.Failed;
                }

                realApp = (IExternalApplication)Activator.CreateInstance(realAppType);
                return realApp.OnStartup(application);
            }
            catch (Exception ex)
            {
                TaskDialog.Show("ArchimidTools Loader", "Loader failed: " + ex.Message);
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            try
            {
                if (realApp != null)
                    realApp.OnShutdown(application);

                // Optional: clean temp folder
                if (!string.IsNullOrEmpty(tempFolder) && Directory.Exists(tempFolder))
                {
                    // لو عايز تمسح كل حاجة
                    // Directory.Delete(tempFolder, true);
                }

                return Result.Succeeded;
            }
            catch
            {
                return Result.Failed;
            }
        }
    }
}
