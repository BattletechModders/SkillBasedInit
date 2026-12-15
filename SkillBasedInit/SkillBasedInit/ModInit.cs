using IRBTModUtils.Logging;
using ModTek.Public;
using Newtonsoft.Json;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace SkillBasedInit
{
    public class Mod
    {

        public const string HarmonyPackage = "us.frostraptor.SkillBasedInit";
        public static NullableLogger Log = NullableLogger.GetLogger("SkillBasedInit", NullableLogger.TraceLogLevel);
        public static string ModDir;
        public static ModConfig Config;
        public static ModText LocalizedText;
        public static readonly Random Random = new();

        public static void Init(string modDirectory, string settingsJSON)
        {
            ModDir = modDirectory;
            Log.Debug?.Log($"ModDir is:{modDirectory}");
            Assembly asm = Assembly.GetExecutingAssembly();
            FileVersionInfo fvi = FileVersionInfo.GetVersionInfo(asm.Location);
            Log.Info?.Log($"Assembly version: {fvi.FileVersion}");

            try
            {
                string settingsFile = Path.Combine(modDirectory, "settings.json");
                using StreamReader reader = new(settingsFile);
                string settingsText = reader.ReadToEnd();
                Mod.Config = JsonConvert.DeserializeObject<ModConfig>(settingsText);
            }
            catch (Exception e)
            {
                Mod.Config = new ModConfig();
                Log.Warning?.Log($"Failed to read settings file!", e);
            }
            Mod.Config.Init();
            Mod.Config.LogConfig();

            // Read localization
            string localizationPath = Path.Combine(modDirectory, "./localized_text.json");
            try
            {
                string jsonS = File.ReadAllText(localizationPath);
                Mod.LocalizedText = JsonConvert.DeserializeObject<ModText>(jsonS);
                Mod.Log.Info?.Log("Successfully read mod localization files.");
            }
            catch (Exception e)
            {
                Mod.LocalizedText = new ModText();
                Mod.Log.Error?.Log($"Failed to read localizations from: {localizationPath} due to error!", e);
            }
            Mod.LocalizedText.InitUnset();
            Mod.LocalizedText.LogConfig();

            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), HarmonyPackage);
        }

    }
}
