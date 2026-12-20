using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using Autodesk.Revit.Attributes;
using System;
using System.Windows.Interop;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class CadFinder : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                // إنشاء نافذة WPF
                var window = new ArchimidTools.CadFinderWindow(commandData);

                // نخليها Modeless (ما توقفش الريفيت)
                // نربطها بـ Main Window بتاعة الريفيت
                var revitHandle = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
                new WindowInteropHelper(window) { Owner = revitHandle };

                window.Show(); // Modeless window (مش ShowDialog)

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
