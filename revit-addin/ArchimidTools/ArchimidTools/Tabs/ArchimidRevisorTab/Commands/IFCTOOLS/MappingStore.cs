using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ArchimidTools
{
    public static class MappingStore
    {
        private static string AppFolder => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ArchimidTools");
        private static string FilePath => Path.Combine(AppFolder, "CategoryToIfcMap.json");

        public static Dictionary<string, string> Load()
        {
            try
            {
                if (!Directory.Exists(AppFolder))
                    Directory.CreateDirectory(AppFolder);

                if (!File.Exists(FilePath))
                {
                    var def = DefaultMap();
                    Save(def);
                    return def;
                }

                var json = File.ReadAllText(FilePath);
                var map = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                return map ?? DefaultMap();
            }
            catch
            {
                return DefaultMap();
            }
        }

        public static void Save(Dictionary<string, string> map)
        {
            try
            {
                if (!Directory.Exists(AppFolder))
                    Directory.CreateDirectory(AppFolder);

                var json = JsonSerializer.Serialize(map, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch { /* ignore */ }
        }

        private static Dictionary<string, string> DefaultMap()
        {
            return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Walls", "IfcWall" },
                { "Doors", "IfcDoor" },
                { "Windows", "IfcWindow" },
                { "Floors", "IfcSlab" },
                { "Roofs", "IfcRoof" },
                { "Columns", "IfcColumn" },
                { "Structural Framing", "IfcBeam" },
                { "Curtain Wall", "IfcCurtainWall" },
                { "Furniture", "IfcFurniture" },
                { "Generic Models", "IfcBuildingElementProxy" }
            };
        }
    }
}
