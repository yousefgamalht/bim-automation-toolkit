using Autodesk.Revit.UI;

namespace ArchimidTools
{
    public class App : IExternalApplication
    {
        private ArchimidLoader loader = new ArchimidLoader();

        public Result OnStartup(UIControlledApplication application)
        {
            // Delegate to loader
            return loader.OnStartup(application);

        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return loader.OnShutdown(application);
        }
    }
}
