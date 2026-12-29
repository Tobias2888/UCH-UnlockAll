using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using HarmonyLib;

namespace UCHUnlockAll
{
    [BepInPlugin("tobias.uch.unlockall", "UCH Unlock All", "1.0.1")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            new Harmony(Info.Metadata.GUID).PatchAll(typeof(Plugin).Assembly);
            Logger.LogInfo("All levels, characters and outfits unlocked (save file progress is left untouched).");
        }
    }

    /// <summary>
    /// Resetting is the last step of the SaveFileData constructor, so this also covers every
    /// newly created save: it is unlocked before anything in the game can look at it.
    /// </summary>
    [HarmonyPatch(typeof(SaveFileData), nameof(SaveFileData.ResetStats))]
    internal static class ResetStatsPatch
    {
        private static void Prefix(SaveFileData __instance) => UnlockOverlay.ShowReal(__instance);

        private static void Finalizer(SaveFileData __instance) => UnlockOverlay.ShowUnlocked(__instance);
    }

    /// <summary>
    /// Code that must work with the player's real unlocks: reading/writing the save file, and the
    /// checks that would otherwise hand out the unlock-related Steam achievements.
    /// </summary>
    [HarmonyPatch]
    internal static class RealProgressPatch
    {
        private static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(XMLSaver), nameof(XMLSaver.Load));
            yield return AccessTools.Method(typeof(XMLSaver), nameof(XMLSaver.GetSaveText));
            yield return AccessTools.Method(typeof(AchievementChecker), nameof(AchievementChecker.Character_Unlocked_AchievementCheck));
            yield return AccessTools.Method(typeof(AchievementChecker), nameof(AchievementChecker.Levels_Unlocked_AchievementCheck));
            yield return AccessTools.Method(typeof(AchievementChecker), nameof(AchievementChecker.Outfits_Unlocked_AchievementCheck));
        }

        private static void Prefix(SaveFileData saveFileData) => UnlockOverlay.ShowReal(saveFileData);

        // A finalizer runs even if the original throws (e.g. on a corrupt save file).
        private static void Finalizer(SaveFileData saveFileData) => UnlockOverlay.ShowUnlocked(saveFileData);
    }
}
