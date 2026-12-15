using IRBTModUtils;
using SkillBasedInit.Helper;
using System;
using System.Collections.Generic;

namespace SkillBasedInit
{

    [HarmonyPatch(typeof(CombatHUDPhaseTrack), "RefreshPhaseColors")]
    public static class CombatHUDPhaseTrack_RefreshPhaseColors
    {
        public static void Prefix(ref bool __runOriginal, CombatHUDPhaseTrack __instance, bool isPlayer, Hostility hostility, int ___currentPhase, CombatHUDPhaseBar[] ___phaseBars)
        {
            if (!__runOriginal) return;

            Mod.Log.Debug?.Log("CHUDPT::RPC - entered.");

            if (__instance == null || ___phaseBars == null || !SharedState.Combat.TurnDirector.IsInterleaved) { return; }

            // TODO: FIX HARDCODED VALUE
            // Reconcile phase (from 1 - X) with display (X to 1)
            int initNum = (ModConsts.MaxPhase + 1) - ___currentPhase;
            int[] phaseBounds = InitiativeHelper.CalcPhaseIconBounds(___currentPhase);
            Mod.Log.Debug?.Log($" For currentPhase: {___currentPhase}  phaseBounds are: [ {phaseBounds[0]} {phaseBounds[1]} {phaseBounds[2]} {phaseBounds[3]} {phaseBounds[4]} ]");

            for (int i = 0; i < 5; i++)
            {
                if (phaseBounds[i] > initNum)
                {
                    Mod.Log.Debug?.Log($" Setting phase: {phaseBounds[i]} as past phase.");
                    ___phaseBars[i].IndicatePastPhase();
                }
                else if (phaseBounds[i] == initNum)
                {
                    Mod.Log.Debug?.Log($" Setting phase: {phaseBounds[i]} as current phase.");
                    ___phaseBars[i].IndicateCurrentPhase(isPlayer, hostility);
                }
                else
                {
                    Mod.Log.Debug?.Log($" Setting phase: {phaseBounds[i]} as future phase.");
                    ___phaseBars[i].IndicateFuturePhase(isPlayer, hostility);
                }
                ___phaseBars[i].Text.SetText($"{phaseBounds[i]}");

            }

            if (phaseBounds[0] != ModConsts.MaxPhase)
            {
                ___phaseBars[0].Text.SetText("P");
            }
            if (phaseBounds[4] != ModConsts.MinPhase)
            {
                ___phaseBars[4].Text.SetText("F");
            }

            __runOriginal = false;
        }
    }

    [HarmonyPatch(typeof(CombatHUDPhaseTrack), "SetTrackerPhase")]
    [HarmonyPatch(new Type[] { typeof(CombatHUDIconTracker), typeof(int) })]
    public static class CombatHUDPhaseTrack_SetTrackerPhase
    {
        public static void Prefix(ref bool __runOriginal, CombatHUDPhaseTrack __instance, CombatHUDIconTracker tracker, int phase, int ___currentPhase, List<CombatHUDPhaseIcons> ___PhaseIcons)
        {
            if (!__runOriginal) return;

            Mod.Log.Trace?.Log($"CHUDPT:STP - entered at phase: {phase}.");

            if (__instance == null || tracker == null || ___PhaseIcons == null)
            {
                Mod.Log.Warning?.Log("Invalid state detect, __instance, tracker, or ___PhaseIcons were null. This should not happen!");
                return;
            }
            if (___PhaseIcons.Count < 5)
            {
                Mod.Log.Warning?.Log("___PhaseIcons has less than 5 selections, this should not happen!");
                return;
            }

            // PhaseIcons should be 0-4, set to 'middle' value of 2
            if (!SharedState.Combat.TurnDirector.IsInterleaved)
            {
                Mod.Log.Debug?.Log("Combat is not interleaved - setting to phase 3");
                ___PhaseIcons[2].AddIconTrackerToPhase(tracker);
            }

            // Incoming phase value is Actor.Initiative, need to convert it figure out what pahse is represents
            int phaseAsInit = (ModConsts.MaxPhase + 1) - phase;
            if (phaseAsInit > ModConsts.MaxPhase)
            {
                phaseAsInit = ModConsts.MaxPhase;
                Mod.Log.Info?.Log($"Invalid phase {phase} supplied, greater than MaxPhase: {ModConsts.MaxPhase}. Normalizing.");
            }
            else if (phaseAsInit < ModConsts.MinPhase)
            {
                phaseAsInit = ModConsts.MinPhase;
                Mod.Log.Info?.Log($"Invalid phase {phase} supplied, less than MinPhase: {ModConsts.MinPhase}. Normalizing.");
            }
            
            int[] bounds = InitiativeHelper.CalcPhaseIconBounds(___currentPhase);
            if (bounds == null || bounds.Length < 5)
            {
                Mod.Log.Warning?.Log($"Calculated bounds are null or less than 5 for phase {phase}, this should not happen!");
                return;
            }
            Mod.Log.Trace?.Log($"Phase {phase} is init {phaseAsInit} within currentPhase: {___currentPhase} with bounds: {bounds[0]}-{bounds[4]}");
            
            if (phaseAsInit > bounds[1])
            {
                Mod.Log.Trace?.Log($"  -- Phase icon is higher than {bounds[1]}, setting to P phase.");
                ___PhaseIcons[0].AddIconTrackerToPhase(tracker);
            }
            else if (phaseAsInit < bounds[3])
            {
                Mod.Log.Trace?.Log($"  -- Phase icon is higher than {bounds[3]}, setting to F phase.");
                ___PhaseIcons[4].AddIconTrackerToPhase(tracker);
            }
            else
            {
                for (int i = 0; i < 5; i++)
                {
                    if (bounds[i] == phaseAsInit)
                    {
                        Mod.Log.Trace?.Log($"  -- Setting phase icon for phaseAsInit: {phaseAsInit} / bounds: {bounds[i]} at index {i}");
                        ___PhaseIcons[i].AddIconTrackerToPhase(tracker);
                    }
                }
            }

            __runOriginal = false;
        }
    }


}
