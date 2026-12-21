using System.Collections.Generic;
using Dawnsbury.Core.Mechanics.Enumerations;
using Dawnsbury.Mod.TalesofAvenskol;

public class VoderaiProwlerDescription
{
    public static readonly Dictionary<string, VoderaiProwlerDescription> VoderaiProwlerDescriptions = new Dictionary<string, VoderaiProwlerDescription>(); 
    
    public DamageKind DamageKind { get; }
    public Defense SavingThrow { get; }

    public VoderaiProwlerDescription(DamageKind damageKind, Defense savingThrow)
    {
        DamageKind = damageKind;
        SavingThrow = savingThrow;
    }
}