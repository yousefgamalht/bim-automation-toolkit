using System;
using System.IO;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using WinForms = System.Windows.Forms;

namespace ArchimidTools
{
    [Transaction(TransactionMode.Manual)]
    public class ConvertInplaceToFamilyDebug : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                // 1. Select In-Place Family
                Reference pickedRef = uidoc.Selection.PickObject(ObjectType.Element, "Select an In-Place Family");
                FamilyInstance inplace = doc.GetElement(pickedRef) as FamilyInstance;
                if (inplace == null || !inplace.Symbol.Family.IsInPlace)
                {
                    TaskDialog.Show("Error", "Selected element is not an In-Place Family.");
                    return Result.Failed;
                }

                // 2. Ask for Family Template
                WinForms.OpenFileDialog openDialog = new WinForms.OpenFileDialog();
                openDialog.Filter = "Revit Family Template (*.rft)|*.rft";
                if (openDialog.ShowDialog() != WinForms.DialogResult.OK) return Result.Cancelled;
                string templatePath = openDialog.FileName;

                // 3. Ask for Save Path
                WinForms.SaveFileDialog saveDialog = new WinForms.SaveFileDialog();
                saveDialog.Filter = "Revit Family File (*.rfa)|*.rfa";
                if (saveDialog.ShowDialog() != WinForms.DialogResult.OK) return Result.Cancelled;
                string familyPath = saveDialog.FileName;

                var revitApp = commandData.Application.Application;
                Document famDoc = revitApp.NewFamilyDocument(templatePath);

                // 4. Get geometry with full transforms
                Options opt = new Options { ComputeReferences = true, DetailLevel = ViewDetailLevel.Fine };
                GeometryElement geomElem = inplace.get_Geometry(opt);

                // Compute total bounding box
                BoundingBoxXYZ bb = GetBoundingBoxWithTransforms(geomElem);
                XYZ centerOffset = (bb.Min + bb.Max) * 0.5;

                // 5. Copy geometry to Family, applying full transforms and centering
                using (Transaction t = new Transaction(famDoc, "Copy Geometry"))
                {
                    t.Start();

                    foreach (GeometryObject obj in geomElem)
                    {
                        foreach (Solid s in GetAllSolidsWithTransform(obj, Transform.Identity))
                        {
                            if (s.Volume <= 0) continue;

                            Solid centered = SolidUtils.CreateTransformed(s, Transform.CreateTranslation(-centerOffset));
                            // Use Solid directly for FreeFormElement
                            FreeFormElement ff = FreeFormElement.Create(famDoc, centered);
                        }
                    }

                    t.Commit();
                }

                // 6. Save Family
                SaveAsOptions sao = new SaveAsOptions { OverwriteExistingFile = true };
                famDoc.SaveAs(familyPath, sao);
                famDoc.Close(false);

                // 7. Load Family into Project
                Family loadedFamily;
                using (Transaction t = new Transaction(doc, "Load Family"))
                {
                    t.Start();
                    doc.LoadFamily(familyPath, out loadedFamily);
                    t.Commit();
                }

                if (loadedFamily == null)
                {
                    TaskDialog.Show("Error", "Family load failed.");
                    return Result.Failed;
                }

                FamilySymbol symbol = new FilteredElementCollector(doc)
                                        .OfClass(typeof(FamilySymbol))
                                        .Cast<FamilySymbol>()
                                        .FirstOrDefault(s => s.Family.Id == loadedFamily.Id);

                if (symbol == null)
                {
                    TaskDialog.Show("Error", "No symbol found in loaded family.");
                    return Result.Failed;
                }

                XYZ location = (inplace.Location as LocationPoint)?.Point ?? XYZ.Zero;

                // 8. Place Family at same location with rotation
                using (Transaction t = new Transaction(doc, "Replace In-Place"))
                {
                    t.Start();
                    if (!symbol.IsActive) symbol.Activate();

                    FamilyInstance newInst = doc.Create.NewFamilyInstance(location, symbol, inplace.StructuralType);

                    LocationPoint locOld = inplace.Location as LocationPoint;
                    LocationPoint locNew = newInst.Location as LocationPoint;
                    if (locOld != null && locNew != null)
                    {
                        Line axis = Line.CreateBound(location, location + XYZ.BasisZ);
                        locNew.Rotate(axis, locOld.Rotation);
                    }

                    doc.Delete(inplace.Id);
                    t.Commit();
                }

                TaskDialog.Show("Done", "In-Place converted to Family, geometry fully centered!");
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }

        private static BoundingBoxXYZ GetBoundingBoxWithTransforms(GeometryElement geomElem)
        {
            XYZ min = null, max = null;
            foreach (GeometryObject obj in geomElem)
            {
                foreach (Solid s in GetAllSolidsWithTransform(obj, Transform.Identity))
                {
                    if (s.Volume <= 0) continue;
                    BoundingBoxXYZ bb = s.GetBoundingBox();
                    if (min == null)
                    {
                        min = bb.Min; max = bb.Max;
                    }
                    else
                    {
                        min = new XYZ(Math.Min(min.X, bb.Min.X), Math.Min(min.Y, bb.Min.Y), Math.Min(min.Z, bb.Min.Z));
                        max = new XYZ(Math.Max(max.X, bb.Max.X), Math.Max(max.Y, bb.Max.Y), Math.Max(max.Z, bb.Max.Z));
                    }
                }
            }
            return new BoundingBoxXYZ { Min = min, Max = max };
        }

        private static System.Collections.Generic.IEnumerable<Solid> GetAllSolidsWithTransform(GeometryObject obj, Transform parentTransform)
        {
            if (obj is Solid s)
            {
                yield return SolidUtils.CreateTransformed(s, parentTransform);
            }
            else if (obj is GeometryInstance gi)
            {
                Transform t = parentTransform.Multiply(gi.Transform);
                foreach (GeometryObject sub in gi.GetInstanceGeometry())
                {
                    foreach (var solid in GetAllSolidsWithTransform(sub, t))
                        yield return solid;
                }
            }
            else if (obj is GeometryElement ge)
            {
                foreach (GeometryObject sub in ge)
                {
                    foreach (var solid in GetAllSolidsWithTransform(sub, parentTransform))
                        yield return solid;
                }
            }
        }
    }
}
