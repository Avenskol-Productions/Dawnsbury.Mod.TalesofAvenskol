using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Modding;

namespace Dawnsbury.Mod.TalesofAvenskol {
public class VoderaiAncestryFeat : TrueFeat
    {
        public VoderaiAncestryFeat(string name, string flavorText, string rulesText, int level)
            : base(ModManager.RegisterFeatName("Voderai"), 1, "You are a avian wolf cat of the elder planet, Dorator.", "You are psuedoquadruped", [
                VoderaiAncestryLoader.VoderaiTrait
            // The following line is not needed -- because we registered the Kobold trait as an ancestry trait, the Ancestry trait is added automatically.
            // Trait.Ancestry
            ])
        {
            // The following line is not needed -- because we registered the Kobold trait as an ancestry trait, the prerequisite is added automatically.
            // this.WithPrerequisite(sheet => sheet.Ancestries.Contains(KoboldAncestryLoader.KoboldTrait), "You must be a Kobold.");
        }
    }
}