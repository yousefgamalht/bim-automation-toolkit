using ArchimidTools;
using Autodesk.Revit.UI;
using System;

namespace ArchimidTools
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            // Call each tab creator
            Archimids.Create(application);
            //ArchimidLandscapeTab.Create(application);
            //ArchimidIFCTab.Create(application);

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
