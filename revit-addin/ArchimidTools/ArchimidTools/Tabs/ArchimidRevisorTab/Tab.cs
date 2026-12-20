using ArchimidTools.Commands;
using Autodesk.Revit.UI;
using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace ArchimidTools
{
    public class Archimids
    {
        public static void Create(UIControlledApplication application)
        {
            string tabName = "Archimid";
            try { application.CreateRibbonTab(tabName); }
            catch { /* Ignore if already exists */ }

            // ================== Helper: Load embedded icons ==================
            BitmapImage LoadIcon(string resourceName)
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                using (Stream s = asm.GetManifestResourceStream(resourceName))
                {
                    if (s == null) return null;
                    BitmapImage bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.StreamSource = s;
                    bmp.CacheOption = BitmapCacheOption.OnLoad;
                    bmp.EndInit();
                    return bmp;
                }
            }

            // ================== Checking Panel ==================
            RibbonPanel checkingPanel = application.CreateRibbonPanel(tabName, "Checking");

            PulldownButtonData spyPulldownData = new PulldownButtonData("SpyCommandsPulldown", "Spy Commands");
            PulldownButton spyPulldown = checkingPanel.AddItem(spyPulldownData) as PulldownButton;
            spyPulldown.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.spy_commands.png");

            PushButtonData spyInplaceBtnData = new PushButtonData(
                "SpyInplace", "Spy Model\nIn-Place", typeof(SpyModelIn_place).Assembly.Location, "ArchimidTools.SpyModelIn_place");
            spyInplaceBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.spy_inplace.png");

            PushButtonData spyCategoryBtnData = new PushButtonData(
                "SpyCategory", "Spy\nCategory", typeof(SpyCategoryCommand).Assembly.Location, "ArchimidTools.SpyCategoryCommand");
            spyCategoryBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.spy_category.png");

            spyPulldown.AddPushButton(spyInplaceBtnData);
            spyPulldown.AddPushButton(spyCategoryBtnData);

            PushButtonData spyUntaggedBtnData = new PushButtonData(
                "SpyUntagged", "Spy\nUntagged", typeof(SpyUntagged).Assembly.Location, "ArchimidTools.SpyUntagged");
            spyUntaggedBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.spy_untagged.png");

            PushButtonData spyGroupsBtnData = new PushButtonData(
                "SpyGroups", "Spy\nGroups", typeof(SpyGroupsCommand).Assembly.Location, "ArchimidTools.SpyGroupsCommand");
            spyGroupsBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.spy_groups.png");

            checkingPanel.AddStackedItems(spyUntaggedBtnData, spyGroupsBtnData);

            // ================== Convertors Panel ==================
            RibbonPanel convertSpyPanel = application.CreateRibbonPanel(tabName, "Convertors");

            PushButtonData changeCatBtnData = new PushButtonData(
                "ChangeFamilyCategory", "Change\nCategory", typeof(FamilyCategory).Assembly.Location, "ArchimidTools.FamilyCategory");
            changeCatBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.change_category.png");

            PushButtonData convertInplaceBtnData = new PushButtonData(
                "ConvertInplaceToFamilyDebug", "Convert\nInplace", typeof(ConvertInplaceToFamilyDebug).Assembly.Location, "ArchimidTools.ConvertInplaceToFamilyDebug");
            convertInplaceBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.convert_inplace.png");

            PushButtonData replaceInplaceBtnData = new PushButtonData(
                "ReplaceInplace", "Replace\nInplace", typeof(ReplaceInplace).Assembly.Location, "ArchimidTools.ReplaceInplace");
            replaceInplaceBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.replace_inplace.png");

            convertSpyPanel.AddStackedItems(changeCatBtnData, convertInplaceBtnData, replaceInplaceBtnData);

            //PulldownButtonData convertSatPulldownData = new PulldownButtonData("ConvertSatPulldown", "Convert Sat");
            //PulldownButton convertSatPulldown = convertSpyPanel.AddItem(convertSatPulldownData) as PulldownButton;
            //convertSatPulldown.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.convert_sat.png");

            //PushButtonData convertSatFamilyBtnData = new PushButtonData(
            //    "ConvertSatFamily", "Convert Sat\nFamily", typeof(ConvertSatFamily).Assembly.Location, "ArchimidTools.ConvertSatFamily");
            //convertSatFamilyBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.convert_sat_family.png");

            //PushButtonData convertSatInplaceBtnData = new PushButtonData(
            //    "ConvertSatInplace", "Convert Sat\nInplace", typeof(ConvertSatInplace).Assembly.Location, "ArchimidTools.ConvertSatInplace");
            //convertSatInplaceBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.convert_sat_inplace.png");

            //convertSatPulldown.AddPushButton(convertSatFamilyBtnData);
            //convertSatPulldown.AddPushButton(convertSatInplaceBtnData);

            // ================== Audit Panel ==================
            // ================== Audit Panel ==================
            RibbonPanel auditPanel = application.CreateRibbonPanel(tabName, "Audit");

            // زرار Unused Views
            PushButtonData unusedViewsBtnData = new PushButtonData(
                "UnusedViews",                            // Internal name
                "Unused\nViews",                          // Button text
                typeof(UnusedViews).Assembly.Location,    // DLL location
                "ArchimidTools.UnusedViews"               // Full class name
            );
            unusedViewsBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.unused_views.png");

            // زرار Clear All Groups
            PushButtonData clearGroupsBtnData = new PushButtonData(
                "ClearAllGroups",
                "Clear All\nGroups",
                typeof(ClearAllGroups).Assembly.Location,
                "ArchimidTools.ClearAllGroups"
            );
            clearGroupsBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.clear_all_groups.png");

            // زرار CAD Finder
            PushButtonData CADFinderBtnData = new PushButtonData(
                "CadFinder",                               // Internal name
                "CAD\nFinder",                             // Button text
                typeof(CadFinder).Assembly.Location,// DLL location
                "ArchimidTools.CadFinder"  // Full class name مع namespace الصح
            );
            CADFinderBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.cad_finder.png");

            // ضيف كل الأزرار للبانل على شكل Stacked Items
            auditPanel.AddStackedItems(unusedViewsBtnData, clearGroupsBtnData, CADFinderBtnData);


            //// ================== Dimensions Panel ==================
            //RibbonPanel dimensionsPanel = application.CreateRibbonPanel(tabName, "Dimensions");

            //PulldownButtonData autoDimPulldownData = new PulldownButtonData("AutoDimPulldown", "AutoDim");
            //PulldownButton autoDimPulldown = dimensionsPanel.AddItem(autoDimPulldownData) as PulldownButton;
            //autoDimPulldown.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.autodim.png");

            //PushButtonData autoDimWallFaceBtnData = new PushButtonData(
            //    "AutoDimWallFace", "Wall Face", typeof(AutoDimWallFace).Assembly.Location, "ArchimidTools.AutoDimWallFace");
            //autoDimWallFaceBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.autodim_wallface.png");

            //PushButtonData autoDimElemFaceBtnData = new PushButtonData(
            //    "AutoDimElemFace", "Elem Face", typeof(AutoDimElemFace).Assembly.Location, "ArchimidTools.AutoDimElemFace");
            //autoDimElemFaceBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.autodim_elemface.png");

            //PushButtonData autoDimElemOvrAllBtnData = new PushButtonData(
            //    "AutoDimElemOvrAll", "Elem Overall", typeof(AutoDimElemOvrAll).Assembly.Location, "ArchimidTools.AutoDimElemOvrAll");
            //autoDimElemOvrAllBtnData.Image = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.autodim_elemoverall.png");

            //autoDimPulldown.AddPushButton(autoDimWallFaceBtnData);
            //autoDimPulldown.AddPushButton(autoDimElemFaceBtnData);
            //autoDimPulldown.AddPushButton(autoDimElemOvrAllBtnData);

            //// ================== Mass Panel ==================
            //RibbonPanel massPanel = application.CreateRibbonPanel(tabName, "Mass");

            //PushButtonData log400WallBtnData = new PushButtonData(
            //    "LOG400Wall", "LOG400\nWall", typeof(LOG400Wall).Assembly.Location, "ArchimidTools.LOG400Wall");
            //log400WallBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.log400wall.png");

            //PushButtonData rebarForWallBtnData = new PushButtonData(
            //    "RebarForWall", "Rebar For\nWall", typeof(RebarForWall).Assembly.Location, "ArchimidTools.RebarForWall");
            //rebarForWallBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.rebarforwall.png");

            //massPanel.AddStackedItems(log400WallBtnData, rebarForWallBtnData);

            //// ================== LifeHacks Panel ==================
            //RibbonPanel lifeHacksPanel = application.CreateRibbonPanel(tabName, "LifeHacks");

            //PushButtonData matchParametersBtnData = new PushButtonData(
            //    "MatchParameters", "Match\nParameters", typeof(MatchParameters).Assembly.Location, "ArchimidTools.MatchParameters");
            //matchParametersBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.match_parameters.png");

            //PushButtonData familyElementNamingBtnData = new PushButtonData(
            //    "FamilyElementNaming", "Family/Element\nNaming", typeof(FamilyElementNaming).Assembly.Location, "ArchimidTools.FamilyElementNaming");
            //familyElementNamingBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.family_element_naming.png");

            //lifeHacksPanel.AddStackedItems(matchParametersBtnData, familyElementNamingBtnData);

            //// ================== EnvironmentCreator Panel ==================
            //RibbonPanel envCreatorPanel = application.CreateRibbonPanel(tabName, "EnvironmentCreator");

            //PushButtonData modelLineBtn = new PushButtonData(
            //    "ModelLineCreator", "ModelLine*", typeof(ModelLineCreator).Assembly.Location, "ArchimidTools.ModelLineCreator");
            //modelLineBtn.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.model_line.png");

            //PushButtonData curbsBtn = new PushButtonData(
            //    "CurbsCreator", "Curbs*", typeof(CurbsCreator).Assembly.Location, "ArchimidTools.CurbsCreator");
            //curbsBtn.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.curbs.png");

            //PushButtonData wallsBtn = new PushButtonData(
            //    "WallsCreator", "Walls*", typeof(WallsCreator).Assembly.Location, "ArchimidTools.WallsCreator");
            //wallsBtn.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.walls.png");

            //envCreatorPanel.AddItem(modelLineBtn);
            //envCreatorPanel.AddItem(curbsBtn);
            //envCreatorPanel.AddItem(wallsBtn);

            //// ================== EnvironmentModifier Panel ==================
            //RibbonPanel envModifierPanel = application.CreateRibbonPanel(tabName, "EnvironmentModifier");

            //PushButtonData floorBtn = new PushButtonData(
            //    "FloorModifier", "Floor*", typeof(FloorModifier).Assembly.Location, "ArchimidTools.FloorModifier");
            //floorBtn.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.floor.png");

            //envModifierPanel.AddItem(floorBtn);
            // ================== Rooms Panel ==================
            RibbonPanel roomsPanel = application.CreateRibbonPanel(tabName, "Rooms");

            //// زرار اختيار عناصر الرووم
            //PushButtonData selectRoomsBtnData = new PushButtonData(
            //    "SelectRoomElements",                // Internal name
            //    "Select\nRoom Elements",             // Text on button
            //    typeof(SelectRoomElementsCommand).Assembly.Location,  // DLL location
            //    "ArchimidTools.SelectRoomElementsCommand"             // Full class name
            //);

            //// (اختياري) لو عندك أيقونة مضمنة في Resources
            //selectRoomsBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.rooms.png");

            //// Add button to the panel
            //roomsPanel.AddItem(selectRoomsBtnData);

            // ===============================================
            // زرار Auto Fill Room Finishes
            PushButtonData autoFillBtnData = new PushButtonData(
                "AutoFillRoomFinishes",
                "Auto Fill\nFinishes",
                typeof(AutoFillRoomFinishesCommand).Assembly.Location,
                "ArchimidTools.AutoFillRoomFinishesCommand"
            );

            // اختياري: أيقونة خاصة بالزرار
            autoFillBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.fill_finishes.png");

            // Add button to the same panel
            roomsPanel.AddItem(autoFillBtnData);


            PushButtonData selectLinkedRoomBtnData = new PushButtonData(
                "SelectLinkedRoomElements",
                "Select Elements in\nActive/Linked Rooms",
                typeof(SelectRoomElementsCommand).Assembly.Location,
                "ArchimidTools.SelectRoomElementsCommand");

            selectLinkedRoomBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.rooms.png");

            roomsPanel.AddItem(selectLinkedRoomBtnData);

            // ================== IFC Panel ==================
            RibbonPanel ifcPanel = application.CreateRibbonPanel(tabName, "IFC Tools");

            // زرار IFC Mapping
            PushButtonData ifcMappingBtnData = new PushButtonData(
                "IfcMapping",                                   // Internal name
                "IFC\nMapping",                                 // Text on button
                typeof(OpenIfcMappingWindow).Assembly.Location, // DLL location
                "ArchimidTools.OpenIfcMappingWindow"            // Full class name
            );

            // أيقونة لو عندك (اختياري)
            ifcMappingBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.ifc_mapping.png");

            // أضف الزرار للبانل
            ifcPanel.AddItem(ifcMappingBtnData);


            // ================== Dev Tools Panel ==================
            //RibbonPanel devPanel = application.CreateRibbonPanel(tabName, "Dev Tools");

            //PushButtonData listCmdsBtnData = new PushButtonData(
            //    "ListPostableCmds",
            //    "List\nCommands",
            //    typeof(ListPostableCommands).Assembly.Location,
            //    "ArchimidTools.Commands.ListPostableCommands"
            //);

            //listCmdsBtnData.ToolTip = "List all Revit PostableCommand IDs (for debugging).";

            //devPanel.AddItem(listCmdsBtnData);

            //// ================== Finishes Panel ==================
            //RibbonPanel finishesPanel = application.CreateRibbonPanel(tabName, "Finishes");

            //// زرار Beam Finish
            //PushButtonData beamFinishBtnData = new PushButtonData(
            //    "BeamFinish",                                 // Internal name
            //    "Beam\nFinish",                               // Text على الزرار (Beam فوق و Finish تحت)
            //    typeof(BeamFinishCommand).Assembly.Location,  // DLL location (كلاس الكوماند)
            //    "ArchimidTools.BeamFinishCommand"             // Full class name (Namespace + Class)
            //);

            //// أيقونة الزرار (اختياري)
            //beamFinishBtnData.LargeImage = LoadIcon("ArchimidTools.Tabs.ArchimidRevisorTab.Icon.beam_finish.png");

            //// أضف الزرار للبانل
            //finishesPanel.AddItem(beamFinishBtnData);

           

        }
    }
}