using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Modding;
using Dawnsbury.Mods.LoresAndWeaknesses;
using System.Reflection.Metadata.Ecma335;
using static Dawnsbury.Modding.ModManager;

namespace Dawnsbury.Mod.TalesofAvenskol {
    public class VoderaiAncestryFeat : TrueFeat
    {
        public VoderaiAncestryFeat(string name, string flavorText, string rulesText, int level)
            : base(ModManager.RegisterFeatName("Voderai"), 1, "You are a avian wolf cat of the elder planet, Dorator.", "You are psuedoquadruped", [
                VoderaiAncestryLoader.VoderaiTrait
            ])
        {
            //
        }
    };
    public static class AvenskolLores
    {
        public static Lore DoratorLore = Lores.RegisterNewLore(
            "Dorator Lore",
            "You are knowledgeable of Doratorian culture",
            (self, enemy) => enemy.HasTrait(VoderaiAncestryLoader.VoderaiTrait),
            false,
            false,
            Ability.Intelligence);
        public static Lore VoderaiLore = Lores.RegisterNewLore(
            "Voderai Lore",
            "You are knowledgeable of Voderai, their packs, and lost ones.",
            (self, enemy) => enemy.HasTrait(VoderaiAncestryLoader.VoderaiTrait),
            true,
            true,
            Ability.Intelligence);
    }
}