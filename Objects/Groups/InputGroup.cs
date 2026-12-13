using System.Collections.Generic;
using Architect.Events.Blocks;

namespace Architect.Objects.Groups;

public static class InputGroup
{
    public static readonly List<(string, string)> Generic = [];
    
    public static readonly List<(string, string)> Wav = [("New Volume", "Number"), ScriptBlock.Space, ("New Pitch", "Number")];
    
    public static readonly List<(string, string)> ObjectMover = [("Extra X", "Number"), ("Extra Y", "Number"), ("Extra Rot", "Number")];
    
    public static readonly List<(string, string)> Velocity = [("New X", "Number"), ("New Y", "Number")];
    
    public static readonly List<(string, string)> FleaCounter = [("New Value", "Number")];
    
    public static readonly List<(string, string)> FsmHook = [("Event", "Text"), ("Action", "Number")];
    
    public static readonly List<(string, string)> EnemyDamager = [("New Damage", "Number")];
    
    public static readonly List<(string, string)> Txt = [("New Value", "Text")];
    
    public static readonly List<(string, string)> Thornbloom = [("Fire Height", "Number")];
    
    public static readonly List<(string, string)> TriggerZone = [("Layer", "Number")];
    
    public static readonly List<(string, string)> ComponentHook = [("New Value", "Any")];
    
    public static readonly List<(string, string)> EnemyHook = [("New Enemy", "Enemy")];
    
    public static readonly List<(string, string)> Particles = [("Count", "Number")];
    
    public static readonly List<(string, string)> BounceFlea = [("Fly Y", "Number"), ("Speed", "Number"), ("Quick", "Boolean")];
    
    public static readonly List<(string, string)> Ventrica = [("To Door", "Text"), ("To Scene", "Text")];
    
    public static readonly List<(string, string)> DodgeFlea = [("Speed", "Number"), ("Quick", "Boolean")];
    
    public static readonly List<(string, string)> Png =
    [
        ("New Frame", "Number"),
        ScriptBlock.Space,
        ("New Width", "Number"),
        ScriptBlock.Space,
        ("New Height", "Number"),
        ScriptBlock.Space,
        ("New FPS", "Number")];
    
    public static readonly List<(string, string)> Colourer = [
        ("R", "Number"), 
        ("G", "Number"),
        ("B", "Number"), 
        ("A", "Number"),
        ("Fade Time", "Number")
    ];
    
    public static readonly List<(string, string)> HueShifter = [
        ("H", "Number"), 
        ("S", "Number"), 
        ("B", "Number"), 
        ("C", "Number"), 
        ("Fade Time", "Number")
    ];
    
    public static readonly List<(string, string)> ColourerHsv = [
        ("H", "Number"), 
        ("S", "Number"),
        ("V", "Number"), 
        ("Fade Time", "Number")
    ];
}