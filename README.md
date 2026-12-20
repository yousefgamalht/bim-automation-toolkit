# BIM Automation Toolkit

Scripts that remove repetitive work from daily BIM and CAD tasks.
Written by Yousef Gamal, BIM Coordinator and Architect.

## What is inside

### Revit add-in (C#, WPF, Revit API), `revit-addin/ArchimidTools/`
A ribbon tab with 13 checking and clean-up tools. **Download for Revit 2024:** [ArchimidTools v1.0](https://github.com/yousefgamalht/bim-automation-toolkit/releases/tag/v1.0) (install steps inside).

| Panel | Tools |
|---|---|
| Checking | **Spy Model In-Place** (list, highlight and isolate in-place families), **Spy Category** (elements in the view grouped by category), **Spy Untagged** (taggable elements with no tag), **Spy Groups** (highlight groups, 3D view of all groups) |
| Convertors | **Change Category** (change the category of selected families), **Convert In-Place** (rebuild an in-place family as a loadable family), **Replace In-Place** (swap in-place elements for a chosen family type) |
| Audit | **Unused Views** (views not placed on sheets, delete checked), **Clear All Groups** (ungroup everything and delete group types), **CAD Finder** (every DWG import or link with its view, level and workset; double-click to zoom) |
| Rooms | **Auto Fill Finishes** (fill a room's wall, base, floor and ceiling finish parameters from the elements inside it), **Select Elements in Active/Linked Rooms** |
| IFC Tools | **IFC Mapping** (read an exported IFC with xBIM, match elements by tag, edit Export As / Predefined Type and save back to Revit) |

Build: open `ArchimidTools.sln` in Visual Studio (.NET Framework 4.8), restore NuGet packages, and check that the RevitAPI references point to your Revit install (the project uses Revit 2024). `ArchimidLoader` is a small loader that copies the real DLL to a temp folder before loading it, so the add-in can be rebuilt without closing Revit. Disabled tabs and empty classes are work in progress.

### Revit (Dynamo with Python nodes), `dynamo/`
- **3D view orientation**: read the orientation of open 3D views, export it, and apply it to other views (`3D View Orientation*.dyn`).
- **Views**: export the list of views to JSON and import it back (`Export Views.dyn`, `Import Views.dyn`); remove unused views (`Clean Unused Views.dyn`).
- **Tags**: align tags with an offset (`Tag Alignment Offset*.dyn`); highlight elements that have no tag (`Highlight element not Tagged.dyn`).
- **Groups**: ungroup all groups and delete the group types from the Project Browser (`ungroup groups and delete it from Project Browser.dyn`).
- **Parking**: select all parking slots inside filled regions, and reset their offset from host to 0 (`Select All Parking Slots Inside Filled Regions.dyn`, `Auto Parking Slot Set 0.dyn`).
- **Floor check**: for every model element visible in the active view, measure the gap between its base and the top face of a selected floor (`Coordinate Categories Level.dyn`).

### AutoCAD (AutoLISP), `autocad/`
| Command | File | What it does |
|---|---|---|
| `BatchReplaceText` | BatchReplaceText.lsp | Replace text in TEXT and MTEXT across every DWG in a folder (case-sensitive, all occurrences), then save each file. |
| `ExplodeMtext` | ExplodeMtext.lsp | Turn each MTEXT into one TEXT per line, keeping height, layer and color. |
| `ExportPointsToCSV` | ExportPointsToCSV.lsp | Write X,Y,Z of every POINT to a CSV file you choose. |
| `CreatePointsAtBase` | CreatePointsAtBase.lsp | Place a POINT at the insertion point of every block. |
| `KEEPTOP` | TopFaces.lsp | Delete every 3DFACE that does not face up, so only top faces remain. |
| script | PointCreation.scr | Template for placing points from coordinates (edit X,Y,Z before use). |

## Requirements
Revit with Dynamo (Python nodes use the Revit API). Visual Studio with .NET Framework 4.8 for the add-in. AutoCAD for the `.lsp` and `.scr` files (load with `APPLOAD`).

## Usage
Always test on a copy of the model or drawing. Open a `.dyn` in Dynamo, set the inputs and run. In AutoCAD, load the `.lsp` file and type the command name.

## Notes
Scripts are provided as-is. Tested on my own projects; adjust names, layers and parameters to your standards.
