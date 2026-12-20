using Autodesk.Revit.UI;

namespace ArchimidTools
{
    public static class ArchimidLandscapeTab
    {
        public static void Create(UIControlledApplication application)
        {
            string tabName = "Archimid Landscape";
            try { application.CreateRibbonTab(tabName); } catch { }

            RibbonPanel panel = application.CreateRibbonPanel(tabName, "Main Panel");

            PushButtonData buttonData = new PushButtonData(
                "Example_Landscape",
                "Run Example",
                typeof(ArchimidLandscapeTab).Assembly.Location,
                "ArchimidTools.Commands.ExampleCommand"
            );

            PushButton pushButton = panel.AddItem(buttonData) as PushButton;
            pushButton.ToolTip = "Example button for Landscape";
        }
    }
}
