using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Modding;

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
    }
}