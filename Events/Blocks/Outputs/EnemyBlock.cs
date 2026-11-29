using System.Collections.Generic;
using Architect.Utils;
using UnityEngine;

namespace Architect.Events.Blocks.Outputs;

public class EnemyBlock : ScriptBlock
{
    protected override IEnumerable<string> Inputs => ["Damage", "Heal", "CappedHeal", "Set"];
    protected override IEnumerable<(string, string)> InputVars => [("Target", "Enemy"), ("Multiplier", "Number")];
    protected override IEnumerable<(string, string)> OutputVars => [("Path", "Text"), ("LastHit", "Number")];
    
    protected override string Name => "Enemy Control";

    public int Health;
    public AttackTypes AttackType;

    public override void Reset()
    {
        Health = 1;
        AttackType = AttackTypes.Generic;
    }

    public override object GetValue(string id)
    {
        var target = GetVariable<HealthManager>("Target");
        if (id == "Path") return target ? target.transform.GetPath() : "";
        return target ? target.lastHitInstance.DamageDealt : 0;
    }

    protected override void Trigger(string trigger)
    {
        var target = GetVariable<HealthManager>("Target");
        if (!target) return;
        switch (trigger)
        {
            case "Damage":
                target.TakeDamage(
                    new HitInstance
                    {
                        Source = target.gameObject,
                        AttackType = AttackType,
                        NailElement = NailElements.None,
                        DamageDealt = (int)(Health * GetVariable<float>("Multiplier", 1)),
                        ToolDamageFlags = ToolDamageFlags.None,
                        SpecialType = SpecialTypes.None,
                        SlashEffectOverrides = [],
                        HitEffectsType = EnemyHitEffectsProfile.EffectsTypes.Minimal,
                        SilkGeneration = HitSilkGeneration.None,
                        Multiplier = 1
                    });
                break;
            case "Heal":
                target.hp += (int)(Health * GetVariable<float>("Multiplier", 1));
                break;
            case "Set":
                target.hp = (int)(Health * GetVariable<float>("Multiplier", 1));
                break;
            case "CappedHeal":
                target.AddHP((int)(Health * GetVariable<float>("Multiplier", 1)), target.initHp);
                break;
        }
    }
}