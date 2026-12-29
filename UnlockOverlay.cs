using System.Linq;
using System.Runtime.CompilerServices;

namespace UCHUnlockAll
{
    /// <summary>
    /// Swaps the unlock arrays inside a <see cref="SaveFileData"/> between the player's real progress
    /// and an "everything unlocked" version. Unlocked is the normal state; the real values are only
    /// visible between <see cref="ShowReal"/> and the matching <see cref="ShowUnlocked"/>.
    /// </summary>
    internal static class UnlockOverlay
    {
        // Same value the game's own unlock cheat uses: every outfit bit set.
        private const int AllOutfits = 0xFFFF;

        private sealed class RealProgress
        {
            public int Depth;
            public bool[] Characters;
            public bool[] Levels;
            public int[] Outfits;
        }

        private static readonly ConditionalWeakTable<SaveFileData, RealProgress> Saves =
            new ConditionalWeakTable<SaveFileData, RealProgress>();

        public static void ShowReal(SaveFileData save)
        {
            if (save == null)
            {
                return;
            }

            RealProgress real = Saves.GetOrCreateValue(save);
            // Characters is null on first contact: the save still holds its real values then.
            if (real.Depth++ > 0 || real.Characters == null)
            {
                return;
            }

            save.GetStat<StatBoolArray>("CharactersUnlocked").values = real.Characters;
            save.GetStat<StatBoolArray>("LevelsUnlocked").values = real.Levels;
            save.GetStat<StatCountArray>("OutfitsUnlocked").values = real.Outfits;
        }

        public static void ShowUnlocked(SaveFileData save)
        {
            if (save == null || !Saves.TryGetValue(save, out RealProgress real) || --real.Depth > 0)
            {
                return;
            }

            StatBoolArray characters = save.GetStat<StatBoolArray>("CharactersUnlocked");
            StatBoolArray levels = save.GetStat<StatBoolArray>("LevelsUnlocked");
            StatCountArray outfits = save.GetStat<StatCountArray>("OutfitsUnlocked");

            real.Characters = characters.values;
            real.Levels = levels.values;
            real.Outfits = outfits.values;

            characters.values = Enumerable.Repeat(true, real.Characters.Length).ToArray();
            levels.values = Enumerable.Repeat(true, real.Levels.Length).ToArray();
            outfits.values = Enumerable.Repeat(AllOutfits, real.Outfits.Length).ToArray();
        }
    }
}
