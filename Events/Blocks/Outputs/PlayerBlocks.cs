using System;
using System.Collections.Generic;
using Architect.Events.Blocks.Events;
using Architect.Utils;
using BepInEx;
using GlobalEnums;
using UnityEngine;
using Math = System.Math;

namespace Architect.Events.Blocks.Outputs;

public class HpBlock : PlayerBlock
{
    public static int LastHit;
    
    protected override IEnumerable<string> Inputs => [
        "Max", 
        "Give", 
        "GiveBlue",
        "Take",
        "TakeInstant",
        "TakeBlue",
        "TakeHazard"];
    
    protected override IEnumerable<string> Outputs => [
        "OnHazardRespawn",
        "OnDamage",
        "OnDeath",
        "OnHeal",
        "OnHealFail"];
    
    protected override IEnumerable<(string, string)> OutputVars => [
        ("LastHit", "Number"),
        Space,
        ("Amount", "Number"),
        Space,
        ("MaxAmount", "Number"),
        Space,
        ("Lifeblood", "Number")
    ];
    
    protected override string Name => "Health Control";

    public override void Reset()
    {
        Amount = 0;
    }

    public int Amount;
    public CollisionSide CollisionSide = CollisionSide.other;

    protected override void Trigger(string trigger)
    {
        switch (trigger)
        {
            case "Max":
                HeroController.instance.AddHealth(99999);
                break;
            case "Give":
                HeroController.instance.AddHealth(Amount);
                break;
            case "GiveBlue":
                for (var i = 0; i < Amount; i++) GameManager.instance.AddBlueHealthQueued();
                break;
            case "TakeBlue":
                HeroController.instance.DoSpecialDamage(Math.Min(PlayerData.instance.healthBlue, Amount), false, "Instant", true, true, true, HeroController.DeathTypes.Normal);
                break;
            case "Take":
                HeroController.instance.TakeDamage(HeroController.instance.gameObject, CollisionSide, Amount,
                    HazardType.ENEMY);
                break;
            case "TakeInstant":
                HeroController.instance.DoSpecialDamage(Amount, false, "Instant", true, true, true, HeroController.DeathTypes.Normal);
                break;
            case "TakeHazard":
                HeroController.instance.TakeHealth(Amount - 1);
                HeroController.instance.TakeDamage(HeroController.instance.gameObject, CollisionSide, 1,
                    HazardType.SPIKES);
                break;
        }
    }

    public override object GetValue(string id)
    {
        return id switch
        {
            "Amount" => PlayerData.instance.health,
            "LastHit" => LastHit,
            "MaxAmount" => PlayerData.instance.maxHealth,
            "Lifeblood" => PlayerData.instance.healthBlue,
            _ => 0
        };
    }
}

public class InvulBlock : ScriptBlock
{
    public static bool Invulnerable;

    public static void Init()
    {
        HookUtils.OnHeroAwake += _ => Invulnerable = false;
    }

    public float Duration;
    
    protected override string Name => "Invulnerable Control";
    
    protected override IEnumerable<string> Inputs => [
        "MakeInvulnerable",
        "MakeVulnerable",
        "SetInvulTime"
    ];
    
    protected override IEnumerable<(string, string)> OutputVars => [("Duration", "Number")];
    
    protected override void Trigger(string trigger)
    {
        switch (trigger)
        {
            case "MakeInvulnerable":
                Invulnerable = true;
                PlayerData.instance.isInvincible = true;
                break;
            case "MakeVulnerable":
                Invulnerable = false;
                PlayerData.instance.isInvincible = false;
                break;
            case "SetInvulTime":
                HeroController.instance.StartInvulnerable(Duration);
                break;
        }
    }

    public override object GetValue(string id)
    {
        return HeroController.instance.invulnerableDuration;
    }
}

public class SilkBlock : ScriptBlock
{
    public static void Init()
    {
        typeof(PlayerData).Hook(nameof(PlayerData.AddSilk),
            (Func<PlayerData, int, bool> orig, PlayerData self, int amount) =>
            {
                _onSilkGain?.Invoke();
                return orig(self, amount);
            });
    }
    
    protected override IEnumerable<string> Inputs => ["Max", "Give", "GiveParts", "Take", "BreakCocoon"];
    protected override IEnumerable<string> Outputs => ["OnGain"];
    protected override IEnumerable<(string, string)> OutputVars => [("Amount", "Number")];
    
    protected override string Name => "Silk Control";

    public override void Reset()
    {
        Amount = 0;
    }

    public override GameObject SetupReference()
    {
        var scr = new GameObject("[Architect] Silk Control Ref");
        scr.AddComponent<SilkControl>().Block = this;
        return scr;
    }

    private static Action _onSilkGain;

    public class SilkControl : MonoBehaviour
    {
        public SilkBlock Block;
        
        private void Start()
        {
            _onSilkGain += OnGain;
        }

        private void OnDisable()
        {
            _onSilkGain -= OnGain;
        }

        public void OnGain() => Block.Event("OnGain");
    }

    public int Amount;
    public bool AddEffect = true;
    public SilkSpool.SilkTakeSource TakeSource = SilkSpool.SilkTakeSource.Normal;

    protected override void Trigger(string trigger)
    {
        switch (trigger)
        {
            case "Max":
                HeroController.instance.AddSilk(9999, AddEffect);
                break;
            case "Give":
                HeroController.instance.AddSilk(Amount, AddEffect);
                break;
            case "GiveParts":
                HeroController.instance.AddSilkParts(Amount, AddEffect);
                break;
            case "Take":
                HeroController.instance.TakeSilk(Amount, TakeSource);
                break;
            case "BreakCocoon":
                if (PlayerData.instance.HeroCorpseScene.IsNullOrWhiteSpace()) return;
                HeroController.instance.CocoonBroken();
                EventRegister.SendEvent(EventRegisterEvents.BreakHeroCorpse);
                break;
        }
    }

    public override object GetValue(string id)
    {
        return PlayerData.instance.silk;
    }
}

public class CurrencyBlock : ScriptBlock
{
    protected override IEnumerable<string> Inputs => ["Give", "Take"];
    protected override IEnumerable<(string, string)> OutputVars => [("Amount", "Number")];

    
    
    protected override string Name => "Currency Control";

    public override void Reset()
    {
        Amount = 0;
    }

    public int Amount;
    public CurrencyType CurrencyType = CurrencyType.Money;
    public bool ShowCounter = true;

    protected override void Trigger(string trigger)
    {
        if (trigger == "Give") HeroController.instance.AddCurrency(Amount, CurrencyType, ShowCounter);
        else
        {
            var a = Math.Min(HeroController.instance.GetCurrencyAmount(CurrencyType), Amount);
            HeroController.instance.TakeCurrency(a, CurrencyType, ShowCounter);
        }
    }

    public override object GetValue(string id)
    {
        return HeroController.instance.GetCurrencyAmount(CurrencyType);
    }
}

public class StatusBlock : ScriptBlock
{
    protected override IEnumerable<string> Inputs => ["Maggot", "Unmaggot", "Void", "Plasmify", "Deplasmify"];
    protected override IEnumerable<(string, string)> OutputVars => [
        ("Maggoted", "Boolean"),
        ("Frosted", "Boolean"), 
        ("Plasmified", "Boolean")];

    
    
    protected override string Name => "Status Control";

    protected override void Trigger(string trigger)
    {
        switch (trigger)
        {
            case "Void":
                HeroController.instance.ActivateVoidAcid();
                break;
            case "Maggot":
                HeroController.instance.SetIsMaggoted(true);
                break;
            case "Unmaggot":
                HeroController.instance.SetIsMaggoted(false);
                break;
            case "Plasmify":
                HeroController.instance.HitMaxBlueHealth();
                HeroController.instance.HitMaxBlueHealthBurst();
                break;
            case "Deplasmify":
                HeroController.instance.ResetLifebloodState();
                break;
        }
    }

    public override object GetValue(string id)
    {
        return id switch
        {
            "Maggoted" => HeroController.instance.cState.isMaggoted,
            "Plasmified" => HeroController.instance.IsInLifebloodState,
            "Frosted" => HeroController.instance.cState.isFrosted,
            _ => false
        };
    }
}