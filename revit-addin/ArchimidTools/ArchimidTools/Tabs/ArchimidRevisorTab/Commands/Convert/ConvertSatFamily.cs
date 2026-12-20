using System;
using System.Collections.Generic;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using WinForms = System.Windows.Forms;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class ConvertSatFamily : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Autodesk.Revit.ApplicationServices.Application revitApp = commandData.Application.Application;

            try
            {
                // 1. اختر ملف SAT
                WinForms.OpenFileDialog openDialog = new WinForms.OpenFileDialog
                {
                    Filter = "ACIS SAT (*.sat)|*.sat",
                    Title = "Select SAT file"
                };
                if (openDialog.ShowDialog() != WinForms.DialogResult.OK) return Result.Cancelled;
                string satFilePath = openDialog.FileName;

                // 2. اختر Mass Family Template
                WinForms.OpenFileDialog templateDialog = new WinForms.OpenFileDialog
                {
                    Filter = "Revit Family Template (*.rft)|*.rft",
                    Title = "Select Mass Family Template"
                };
                if (templateDialog.ShowDialog() != WinForms.DialogResult.OK) return Result.Cancelled;
                string templatePath = templateDialog.FileName;

                // 3. اختر مسار حفظ الفاميلي
                WinForms.SaveFileDialog saveDialog = new WinForms.SaveFileDialog
                {
                    Filter = "Revit Family (*.rfa)|*.rfa",
                    Title = "Save Mass Family"
                };
                if (saveDialog.ShowDialog() != WinForms.DialogResult.OK) return Result.Cancelled;
                string familyPath = saveDialog.FileName;

                List<Solid> allSolids = new List<Solid>();

                // 4. استيراد SAT في المشروع مؤقتًا للحصول على Geometry
                using (Transaction t1 = new Transaction(doc, "Import SAT Temporarily"))
                {
                    t1.Start();
                    SATImportOptions importOpts = new SATImportOptions();
                    doc.Import(satFilePath, importOpts, doc.ActiveView);

                    // جمع ImportInstance
                    FilteredElementCollector collector = new FilteredElementCollector(doc)
                                                         .OfClass(typeof(ImportInstance));
                    List<ElementId> importIds = new List<ElementId>();
                    foreach (ImportInstance inst in collector)
                        importIds.Add(inst.Id);

                    foreach (ElementId id in importIds)
                    {
                        ImportInstance inst = doc.GetElement(id) as ImportInstance;
                        if (inst == null) continue;

                        GeometryElement geomElem = inst.get_Geometry(new Options());
                        foreach (GeometryObject gObj in geomElem)
                        {
                            Solid solid = gObj as Solid;
                            if (solid != null && solid.Volume > 0)
                                allSolids.Add(solid);
                        }

                        // احذف الـ ImportInstance المؤقت
                        doc.Delete(inst.Id);
                    }

                    t1.Commit();
                }

                if (allSolids.Count == 0)
                {
                    TaskDialog.Show("Error", "No solids extracted from SAT file.");
                    return Result.Failed;
                }

                // 5. أنشئ Mass Family جديد
                Document famDoc = revitApp.NewFamilyDocument(templatePath);

                using (Transaction t2 = new Transaction(famDoc, "Create DirectShapes"))
                {
                    t2.Start();

                    // احسب مركز كل Solids لتوسيطها في Origin
                    XYZ center = GetCombinedCenter(allSolids);

                    foreach (Solid solid in allSolids)
                    {
                        Transform move = Transform.CreateTranslation(-center);
                        Solid movedSolid = SolidUtils.CreateTransformed(solid, move);

                        DirectShape ds = DirectShape.CreateElement(famDoc, new ElementId(BuiltInCategory.OST_GenericModel));
                        ds.SetShape(new GeometryObject[] { movedSolid });
                    }

                    t2.Commit();
                }

                // 6. حفظ وإغلاق الفاميلي
                SaveAsOptions sao = new SaveAsOptions { OverwriteExistingFile = true };
                famDoc.SaveAs(familyPath, sao);
                famDoc.Close(false);

                // 7. تحميل Family داخل المشروع
                Family loadedFamily;
                using (Transaction t3 = new Transaction(doc, "Load Mass Family"))
                {
                    t3.Start();
                    doc.LoadFamily(familyPath, out loadedFamily);
                    t3.Commit();
                }

                TaskDialog.Show("Done", "SAT imported as Mass Family successfully!");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        // دالة مساعدة لحساب مركز مجموعة Solids
        private XYZ GetCombinedCenter(List<Solid> solids)
        {
            XYZ min = null;
            XYZ max = null;

            foreach (Solid solid in solids)
            {
                BoundingBoxXYZ bb = solid.GetBoundingBox();
                if (bb == null) continue;

                if (min == null)
                    min = bb.Min;
                else
                    min = new XYZ(Math.Min(min.X, bb.Min.X), Math.Min(min.Y, bb.Min.Y), Math.Min(min.Z, bb.Min.Z));

                if (max == null)
                    max = bb.Max;
                else
                    max = new XYZ(Math.Max(max.X, bb.Max.X), Math.Max(max.Y, bb.Max.Y), Math.Max(max.Z, bb.Max.Z));
            }

            if (min == null || max == null)
                return XYZ.Zero;

            return (min + max) / 2;
        }
    }
}
