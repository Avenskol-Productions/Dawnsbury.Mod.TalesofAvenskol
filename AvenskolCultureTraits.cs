using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Modding;
using Dawnsbury.Mods.LoresAndWeaknesses;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dawnsbury.Mod.TalesofAvenskol
{
    public static class AvenskolCultureLoader
    {
        public static Trait DoratorianCulture;
        [DawnsburyDaysModMainMethod]
        public static void LoadMod()
        {
            DoratorianCulture = ModManager.RegisterTrait(
                "Voderai",
                new TraitProperties("Doratorian", true)
                {
                    IsAncestryTrait = false
                });
        }
    }
}
