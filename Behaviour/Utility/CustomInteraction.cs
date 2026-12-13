using System;
using Architect.Behaviour.Fixers;
using Architect.Utils;
using BepInEx;
using MonoMod.RuntimeDetour;
using UnityEngine;

namespace Architect.Behaviour.Utility;

public class CustomInteraction : InteractableBase
{
    public static readonly string[] Labels =
    [
        "Inspect",
        "Speak",
        "Listen",
        "Enter",
        "Ascend",
        "Rest",
        "Shop",
        "Travel",
        "Challenge",
        "Exit",
        "Descend",
        "Sit",
        "Trade",
        "Accept",
        "Watch",
        "Consume",
        "Track",
        "TurnIn",
        "Attack",
        "Give",
        "Take",
        "Claim",
        "Call",
        "Play",
        "Dive"
    ];
    
    public float xOffset;
    public float yOffset;
    public bool hideOnInteract;
    public string label = string.Empty;

    public static void Init()
    {
        typeof(InteractManager).Hook(nameof(InteractManager.AddInteractible), UseOffset);
        
        _ = new Hook(
            typeof(InteractableBase).GetProperty(nameof(InteractLabelDisplay))!.GetGetMethod(),
            (Func<InteractableBase, string> orig, InteractableBase self) =>
            {
                if (self is CustomInteraction ci && !ci.label.IsNullOrWhiteSpace()) return $"ArchitectMod_{ci.label}";
                return orig(self);
            });
        
        typeof(PromptMarker).Hook(nameof(global::PromptMarker.SetLabel),
            (Action<PromptMarker, string> orig, PromptMarker self, string labelName) =>
            {
                if (labelName.StartsWith("ArchitectMod_")) self.label.text = MiscFixers.SubstituteVars(labelName[13..]);
                else orig(self, labelName);
            });
    }

    private static void UseOffset(Action<InteractableBase, Transform, Vector3> orig,
        InteractableBase interactible,
        Transform transform,
        Vector3 promptOffset)
    {
        var i = interactible.GetComponent<CustomInteraction>();
        if (i)
        {
            promptOffset.x = i.xOffset;
            promptOffset.y = i.yOffset;
        }

        orig(interactible, transform, promptOffset);
    }

    public override void Interact()
    {
        gameObject.BroadcastEvent("OnInteract");
        if (hideOnInteract) HideInteraction();
    }
}