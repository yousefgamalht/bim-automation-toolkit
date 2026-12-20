using Autodesk.Revit.UI;

namespace ArchimidTools
{
    public static class ArchimidIFCTab
    {
        public static void Create(UIControlledApplication application)
        {
            string tabName = "Archimid IFC";

            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch
            {
                // Tab may already exist, ignore
            }

            // Example: create a panel (you can remove or rename later)
            RibbonPanel panel = application.CreateRibbonPanel(tabName, "IFC Tools");

            // Later you can add buttons/pulldowns here
        }
    }
}
