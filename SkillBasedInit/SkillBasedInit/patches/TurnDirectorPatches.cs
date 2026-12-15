using System;

namespace SkillBasedInit.patches
{

    [HarmonyPatch(typeof(TurnDirector), MethodType.Constructor)]
    [HarmonyPatch(new Type[] { typeof(CombatGameState) })]
    public static class TurnDirector_ctor
    {
        public static void Postfix(TurnDirector __instance)
        {
            Mod.Log.Debug?.Log("TD:ctor:post - entered.");
            Mod.Log.Debug?.Log($" TurnDirector init with phases: {__instance.FirstPhase} / {__instance.LastPhase}");
            
            __instance.FirstPhase = 1;
            __instance.LastPhase = 30;
            Mod.Log.Debug?.Log($" TurnDirector updated to phases: {__instance.FirstPhase} / {__instance.LastPhase}");
        }
    }

}
