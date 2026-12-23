using Dawnsbury.Audio;
using Dawnsbury.Auxiliary;
using Dawnsbury.Core;
using Dawnsbury.Core.Animations;
using Dawnsbury.Core.CharacterBuilder;
using Dawnsbury.Core.CharacterBuilder.AbilityScores;
using Dawnsbury.Core.CharacterBuilder.Feats;
using Dawnsbury.Core.CharacterBuilder.FeatsDb.Common;
using Dawnsbury.Core.CharacterBuilder.Selections.Options;
using Dawnsbury.Core.CharacterBuilder.Spellcasting;
using Dawnsbury.Core.CombatActions;
using Dawnsbury.Core.Creatures;
using Dawnsbury.Core.Creatures.Parts;
using Dawnsbury.Core.Mechanics;
using Dawnsbury.Core.Mechanics.Core;
using Dawnsbury.Core.Mechanics.Damage;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Core.Mechanics.Enumerations.TraitAttributes;
using Dawnsbury.Core.Mechanics.ReactiveAttacks;
using Dawnsbury.Core.Mechanics.Targeting;
using Dawnsbury.Core.Mechanics.Treasure;
using Dawnsbury.Core.Possibilities;
using Dawnsbury.Core.Roller;
using Dawnsbury.Display;
using Dawnsbury.Display.Text;
using Dawnsbury.Mod.TalesofAvenskol;
using Dawnsbury.Modding;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;

public static class VoderaiAncestryLoader
{
    public static Trait VoderaiTrait;
    public static readonly FeatName VoderaiBaseFeat = ModManager.RegisterFeatName("Voderai Baseline");
    public static readonly FeatName VoderaiArkaiFeat = ModManager.RegisterFeatName("Voderai Arkai");
    public static readonly FeatName VoderaiDalyFeat = ModManager.RegisterFeatName("Voderai Daly");
    public static readonly FeatName VoderaiWeaponFamiliarity = ModManager.RegisterFeatName("Voderai Weapon Familiarity");
    public static readonly FeatName VoderaiPounce = ModManager.RegisterFeatName("Voderai Pounce");
    public static readonly FeatName VoderaiSwallow = ModManager.RegisterFeatName("Voderai Swallow");
    public static readonly FeatName VoderaiFanTail = ModManager.RegisterFeatName("Voderai Fan Tail");
    public static readonly FeatName VoderaiDalyFluff = ModManager.RegisterFeatName("Voderai Daly Fluff");
    public static readonly FeatName VoderaiDaeminaFervor = ModManager.RegisterFeatName("Voderai Daemina's Fervor");

    [DawnsburyDaysModMainMethod]
    public static void LoadMod()
    {
        VoderaiTrait = ModManager.RegisterTrait(
            "Voderai",
            new TraitProperties("Voderai", true)
            {
                IsAncestryTrait = true
            });
        AddFeats(CreateVoderaiProwlers());
        AddFeats(CreateVoderaiAncestryFeats());
        AddFeats(CreateVoderaiHeritageFeats());
        VoderaiTrait = ModManager.RegisterTrait(
            "Voderai",
            new TraitProperties("Voderai", true)
            {
                IsAncestryTrait = true
            });

        ModManager.AddFeat(new AncestrySelectionFeat(
                ModManager.RegisterFeatName("ModVoderai", "Voderai"), // We can't use the name "Kobold" because that's already that name of our trait, and the feat technical name and the trait technical name would conflict.
                "Every voderai is born a avian wolf cat, even if their nature is inherently voracious. They are cautious and tend to live in packs (for the most part), but despite this: they are willing to mostly act within reason provided their senses are there to provide such. They thrive in jolly cooperation, and will often help others they don't even know!",
                [Trait.Beast, VoderaiTrait],
                6,
                5,
                [
                    new EnforcedAbilityBoost(Ability.Dexterity),
                    new EnforcedAbilityBoost(Ability.Intelligence),
                    new FreeAbilityBoost()
                ],
                CreateVoderaiHeritages().ToList())
            .WithAbilityFlaw(Ability.Constitution)
            .WithOnSheet(sheet =>
            {
                sheet.AddSelectionOption(new SingleFeatSelectionOption("VoderaiProwler", "Voderai Prowler", 5,
                    (ft) => ft.Name.StartsWith("Voderai Prowler: ")));
            })
            .WithOnCreature((sheet, creature) =>
            {
                var voderaiprowlFeat = sheet.AllFeats.FirstOrDefault(ft => ft.Name.StartsWith("Voderai Prowler:"));
                if (voderaiprowlFeat != null)
                {
                    var voderaiProwler = VoderaiProwlerDescription.VoderaiProwlerDescriptions[voderaiprowlFeat.Name];
                    var resistanceValue = (creature.Level + 1) / 2;
                    creature.AddQEffect(new QEffect("Elemental Sweat",
                        "You have " + voderaiProwler.DamageKind.HumanizeTitleCase2().ToLower() + " resistance " +
                        resistanceValue + ".")
                    {
                        StateCheck = (qfSelf) =>
                        {
                            var voderai = qfSelf.Owner;
                            voderai.WeaknessAndResistance.AddResistance(voderaiProwler.DamageKind, resistanceValue);
                        },
                    });
                }
                creature.AddQEffect(new QEffect()
                {
                    AfterYouTakeAction = async (effect, action) =>
                    {
                        if (action.HasTrait(Trait.AttackOfOpportunity))
                        {
                            int randomNumber = R.Next(1, 101); // percentage dice
                            if (randomNumber <= 10) // if I roll 10 or less (10%)
                            {
                                effect.Owner.AddQEffect(QEffect.Confused(false, action).WithExpirationInTenRounds(action.Owner));
                                effect.Owner.AddQEffect(QEffect.Stupefied(1).WithExpirationInTenRounds(action.Owner));
                            }
                        }
                    }
                });
            }
        ));
    }

    private static void AddFeats(IEnumerable<Feat> feats)
    {
        foreach (var feat in feats)
        {
            ModManager.AddFeat(feat);
        }
    }
    private static IEnumerable<Feat> CreateVoderaiHeritageFeats()
    {
        yield return new TrueFeat(VoderaiArkaiFeat, 1,
                "You are a Voderai Arkai, a Arkaedus",
                "You are large.", [])
            .WithOnCreature((sheet, creature) =>
            {
                creature.Traits.Add(Trait.Large);
                creature.Traits.Add(Trait.Humanoid);
            });
        yield return new TrueFeat(VoderaiBaseFeat, 1,
                "You are a Baseline Voderai, a Voderaskid",
                "You are medium size,", []);
        yield return new TrueFeat(VoderaiDalyFeat, 1,
                "You are a Voderai Daly, a Voderaskidaly",
                "You are small.", [])
            .WithOnCreature((sheet, creature) =>
            {
                creature.Traits.Add(Trait.Small);
            });
    }
    private static IEnumerable<Feat> CreateVoderaiAncestryFeats()
    {
        yield return new TrueFeat(VoderaiWeaponFamiliarity, 1,
                "You’ve trained with weapons ideal for wolfcat-like efficiency.",
                "You are trained with the crossbow, glaive, sword, and spear.", [VoderaiTrait])
            .WithOnSheet(values =>
            {
                values.SetProficiency(Trait.SimpleCrossbow, Proficiency.Trained);
                values.SetProficiency(Trait.Glaive, Proficiency.Trained);
                values.SetProficiency(Trait.Sword, Proficiency.Trained);
                values.SetProficiency(Trait.Spear, Proficiency.Trained);
            });
        yield return new TrueFeat(VoderaiPounce, 1,
                "You can pounce on potential prey.",
                "You pounce on a target and grab them dealing 1d4 bludgeoning damage.", [VoderaiTrait])
            .WithOnCreature((self) =>
            {
                self.AddQEffect(new QEffect("Pounce", "You have a pounce attack.")
                {
                    AdditionalUnarmedStrike = new Item(IllustrationName.Jaws, "pounce",
                            new[] { Trait.Finesse, Trait.Unarmed, Trait.Melee, Trait.Grab })
                        .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Bludgeoning))
                });
                self.AddQEffect(QEffect.MonsterGrab());
            });
        yield return new TrueFeat(VoderaiSwallow, 5,
                "You can swallow your prey whole!",
                "You swallow your target dealing 1d6 acid damage at the end of each of it's turns. If you take over half your HP, you release your prey.", [VoderaiTrait]).WithPrerequisite(VoderaiPounce, "Voderai Pounce")
            .WithOnCreature((self) =>
            {
                self.AddQEffect(QEffect.SwallowWhole(Size.Small, () => [new KindedDamage(DiceFormula.FromText("1d6"), DamageKind.Acid)], (self.Level + 1) / 2));
            });
        yield return new TrueFeat(VoderaiFanTail, 1,
                "You can display your tail like a fan.",
                "You gain a +4 circumstance bonus to the triggering skill check.", [VoderaiTrait]).WithPrerequisite(VoderaiBaseFeat, "Voderai Baseline")
            .WithPermanentQEffect("You gain a +4 circumstance bonus to the triggering skill check.", qf =>
            {
                qf.BonusToSkillChecks = (skill, action, target) =>
                {
                    if (action.HasTrait(Trait.Skill)) return new Bonus(qf.Owner.Level + 4, BonusType.Circumstance, "Fan Tail");
                    return null;
                };
            });
        yield return new TrueFeat(VoderaiDalyFluff, 1,
                "You can exercise your fluffiness as though you were still a puff.",
                "+1 Circumstance bonus to saving throws against emotion effects.", [VoderaiTrait]).WithPrerequisite(VoderaiDalyFeat, "Voderai Daly")
            .WithPermanentQEffect("+1 Circumstance bonus to saving throws against emotion effects.", qf =>
            {
                qf.BonusToSkillChecks = (skill, action, target) =>
                {
                    if (action.HasTrait(Trait.Emotion)) return new Bonus(qf.Owner.Level + 1, BonusType.Circumstance, "Daly Fluff");
                    return null;
                };
            });
        yield return new TrueFeat(VoderaiDaeminaFervor, 1,
                "You can grant aid more easily than your kindred normally can.",
                "You gain a +4 circumstance bonus on checks to Aid.", [VoderaiTrait]).WithPrerequisite(VoderaiArkaiFeat, "Voderai Arkai")
            .WithPermanentQEffect("You gain a +4 circumstance bonus on checks to Aid.", qf =>
            {
                qf.BonusToSkillChecks = (skill, action, target) =>
                {
                    if (action.HasTrait(Trait.Medic)) return new Bonus(qf.Owner.Level + 4, BonusType.Circumstance, "Daemina's Fervor");
                    return null;
                };
            });
    }
    private static IEnumerable<Feat> CreateVoderaiProwlers()
    {
        yield return CreateAndRegisterVoderaiProwler(
            "You sweat acid, or consistantly throw up on yourself.",
            "For the purposes of some heritages and feats, your sweat is {b}acidic{/b}.",
            "Acidic Sweat",
            new VoderaiProwlerDescription(DamageKind.Acid, Defense.Reflex));
        yield return CreateAndRegisterVoderaiProwler(
            "You sweat heat, or consistantly curl up.",
            "For the purposes of some heritages and feats, your sweat is {b}hot{/b}.",
            "Heat Sweat",
            new VoderaiProwlerDescription(DamageKind.Cold, Defense.Reflex));
        yield return CreateAndRegisterVoderaiProwler(
            "You sweat cold, or consistantly stretch.",
            "For the purposes of some heritages and feats, your sweat is {b}cold{/b}.",
            "Cold Sweat",
            new VoderaiProwlerDescription(DamageKind.Fire, Defense.Reflex));
    }
    private static Feat CreateAndRegisterVoderaiProwler(string flavorText, string rulesText, string name,
        VoderaiProwlerDescription voderaiprowlerDescription)
    {
        var featName = "Voderai Prowler: " + name;
        VoderaiProwlerDescription.VoderaiProwlerDescriptions.Add(featName, voderaiprowlerDescription);
        return new Feat(ModManager.RegisterFeatName(featName), flavorText, rulesText, [], null);
    }

    private static IEnumerable<Feat> CreateVoderaiHeritages()
    {
        yield return new HeritageSelectionFeat(ModManager.RegisterFeatName("Arkaedus"),
                "You’re not like most other voderai. You are bipedal",
                "You can whip enemies with your tail!")
            .WithOnCreature((sheet, creature) =>
            {
                creature.AddQEffect(new QEffect("tail whip", "You have a tail attack.")
                {
                    AdditionalUnarmedStrike = new Item(IllustrationName.Tail, "tail",
                            new[] { Trait.Finesse, Trait.Unarmed, Trait.Melee, Trait.Weapon })
                        .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Bludgeoning))
                });
                creature.Traits.Add(Trait.Large);
                creature.Traits.Add(Trait.Humanoid);
            })
            .WithOnSheet((CalculatedCharacterSheetValues values) =>
            {
                values.GrantFeat(VoderaiArkaiFeat);
            });
        yield return new HeritageSelectionFeat(ModManager.RegisterFeatName("Voderaskid"),
                "Your a quadrupedal avian wolf cat.",
                "You a plain voderai.")
            .WithOnCreature((sheet, creature) =>
            {
                creature.AddQEffect(new QEffect("Bite!", "You have a bite attack.")
                {
                    AdditionalUnarmedStrike = new Item(IllustrationName.Jaws, "bite",
                            new[] { Trait.Finesse, Trait.Unarmed, Trait.Melee, Trait.Weapon })
                        .WithWeaponProperties(new WeaponProperties("1d6", DamageKind.Piercing))
                });
            })
            .WithOnSheet((CalculatedCharacterSheetValues values) =>
            {
                values.GrantFeat(VoderaiBaseFeat);
            });
        yield return new HeritageSelectionFeat(ModManager.RegisterFeatName("Voderaskidaly"),
                "You’re not like most other voderai. You are smol!",
                "You're have gain a nip attack.")
            .WithOnCreature((sheet, creature) =>
            {
                creature.AddQEffect(new QEffect("NIP!", "You have a nip attack.")
                {
                    AdditionalUnarmedStrike = new Item(IllustrationName.Jaws, "nip",
                            new[] { Trait.Finesse, Trait.Unarmed, Trait.Melee, Trait.Weapon })
                        .WithWeaponProperties(new WeaponProperties("1d4", DamageKind.Piercing))
                });
            })
            .WithOnSheet((CalculatedCharacterSheetValues values) =>
            {
                values.GrantFeat(VoderaiDalyFeat);
            });
    }
}