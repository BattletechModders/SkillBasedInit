using BattleTech.Data;
using SVGImporter;

namespace SkillBasedInit.patches
{

    [HarmonyPatch(typeof(CombatGameState), "_Init")]
    public static class CombatGameState__Init
    {
        public static void Postfix()
        {
            Mod.Log.Trace?.Log("CGS:_I entered.");
            Mod.Log.Debug?.Log("Caching CombatGameState");

            // Pre-load our required icons, otherwise DM will unload them as they aren't necessary
            DataManager dm = UnityGameInstance.BattleTechGame.DataManager;
            LoadRequest loadRequest = dm.CreateLoadRequest();

            // Need to load each unique icon
            Mod.Log.Info?.Log("LOADING EFFECT ICONS...");
            loadRequest.AddLoadRequest<SVGAsset>(BattleTechResourceType.SVGAsset, Mod.Config.Icons.Stopwatch, null);
            loadRequest.ProcessRequests();
            Mod.Log.Info?.Log("  ICON LOADING COMPLETE!");
        }
    }

}
