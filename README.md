# BIM Automation Toolkit

Scripts that remove repetitive work from daily BIM and CAD tasks.
Written by Yousef Gamal, BIM Coordinator and Architect.

## What is inside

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
Revit with Dynamo (Python nodes use the Revit API). AutoCAD for the `.lsp` and `.scr` files (load with `APPLOAD`).

## Usage
Always test on a copy of the model or drawing. Open a `.dyn` in Dynamo, set the inputs and run. In AutoCAD, load the `.lsp` file and type the command name.

## Notes
Scripts are provided as-is. Tested on my own projects; adjust names, layers and parameters to your standards.
