using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Architect.Behaviour.Abilities;
using Architect.Behaviour.Custom;
using Architect.Behaviour.Fixers;
using Architect.Behaviour.Utility;
using Architect.Config;
using Architect.Config.Types;
using Architect.Content.Custom;
using Architect.Editor;
using Architect.Events;
using Architect.Objects.Placeable;
using Architect.Prefabs;
using Architect.Storage;
using Architect.Utils;
using GlobalEnums;
using HutongGames.PlayMaker.Actions;
using MonoMod.RuntimeDetour;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Video;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Architect.Objects.Groups;

public static class ConfigGroup
{
    public static readonly List<ConfigType> Generic =
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Active", "start_active", (o, value) =>
            {
                if (!value.GetValue()) o.SetActive(false);
            }))
    ];
    
    public static readonly List<ConfigType> BlurPlane =
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Vibrance Offset", "blur_plane_vibrance_offset", (o, value) =>
            {
                global::BlurPlane.SetVibranceOffset(value.GetValue());
                o.GetComponent<BlurPlane>().StartCoroutine(SetVibrance());

                return;

                IEnumerator SetVibrance()
                {
                    yield return null;
                    global::BlurPlane.SetVibranceOffset(value.GetValue());
                }
            }))
    ];
    
    public static readonly List<ConfigType> Disabler = GroupUtils.Merge(Generic,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Disable All", "disabler_all", (o, value) =>
            {
                if (value.GetValue()) o.GetComponent<ObjectRemover>().all = true;
            }).WithDefaultValue(false))
    ]);
    
    public static readonly List<ConfigType> CameraLock = GroupUtils.Merge(Generic,
    [
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Collider Size", "camera_lock_box_size", (o, value) =>
            {
                o.GetComponent<CustomCameraLock>().boxZone = value.GetValue();
            }, (o, value, _) =>
            {
                var ccl = o.GetComponentInChildren<CustomCameraLock>(true);
                ccl.boxZone = value.GetValue();
                ccl.Setup();
            }).WithDefaultValue(new Vector2(12, 12))),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Collider Offset", "camera_lock_box_offset", (o, value) =>
            {
                o.GetComponent<CustomCameraLock>().boxOffset = value.GetValue();
            }, (o, value, _) =>
            {
                var ccl = o.GetComponentInChildren<CustomCameraLock>(true);
                ccl.boxOffset = value.GetValue();
                ccl.Setup();
            }).WithDefaultValue(Vector2.zero)),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Lock Size", "camera_lock_lock_size", (o, value) =>
            {
                o.GetComponent<CustomCameraLock>().lockZone = value.GetValue();
            }, (o, value, _) =>
            {
                var ccl = o.GetComponentInChildren<CustomCameraLock>(true);
                ccl.lockZone = value.GetValue();
                ccl.Setup();
            }).WithDefaultValue(new Vector2(10, 10))),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Lock Offset", "camera_lock_lock_offset", (o, value) =>
            {
                o.GetComponent<CustomCameraLock>().lockOffset = value.GetValue();
            }, (o, value, _) =>
            {
                var ccl = o.GetComponentInChildren<CustomCameraLock>(true);
                ccl.lockOffset = value.GetValue();
                ccl.Setup();
            }).WithDefaultValue(Vector2.zero)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Priority", "camera_lock_priority", (o, value) =>
            {
                o.GetComponent<CameraLockArea>().priority = value.GetValue();
            }).WithDefaultValue(1))
    ]);
    
    public static readonly List<ConfigType> GradeMarker = 
    [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Base Settings ID", "grade_marker_base", (o, value) =>
            {
                if (Enum.TryParse<MapZone>(value.GetValue(), out var zone)) 
                    o.GetComponent<CustomGradeMarker>().mapZone = zone;
            }).WithDefaultValue("NONE")),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Base Settings Act 3?", "grade_marker_base_act3", (o, value) =>
            {
                if (value.GetValue() == 0) return;
                o.GetComponent<CustomGradeMarker>().act3 = value.GetValue();
            }).WithOptions("False", "True", "Vanilla").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Override Ambient Light", "grade_marker_ambient_override", (o, value) =>
            {
                if (value.GetValue()) return;
                o.GetComponent<CustomGradeMarker>().setAmbientColour = true;
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Ambient Light", "grade_marker_ambient", (o, value) =>
            {
                o.GetComponent<GradeMarker>().ambientColor = value.GetValue();
            }, false).WithDefaultValue(Color.white)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Override Ambient Intensity", "grade_marker_ambient_intensity_override", (o, value) =>
            {
                if (value.GetValue()) return;
                o.GetComponent<CustomGradeMarker>().setAmbientIntensity = true;
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Ambient Intensity", "grade_marker_ambient_intensity", (o, value) =>
            {
                o.GetComponent<GradeMarker>().ambientIntensity = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Override Hero Light", "grade_marker_hero_override", (o, value) =>
            {
                if (value.GetValue()) return;
                o.GetComponent<CustomGradeMarker>().setHeroLight = true;
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Hero Light", "grade_marker_hero", (o, value) =>
            {
                o.GetComponent<GradeMarker>().heroLightColor = value.GetValue();
            }, true).WithDefaultValue(Color.white)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Override Saturation", "grade_marker_saturation_override", (o, value) =>
            {
                if (value.GetValue()) return;
                o.GetComponent<CustomGradeMarker>().setSaturation = true;
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Saturation", "grade_marker_saturation", (o, value) =>
            {
                o.GetComponent<GradeMarker>().saturation = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Alpha", "grade_marker_alpha", (o, value) =>
            {
                o.GetComponent<GradeMarker>().alpha = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Cutoff Radius", "grade_marker_cutoff", (o, value) =>
            {
                var gm = o.GetComponent<GradeMarker>();
                gm.cutoffRadius = value.GetValue();
            }).WithDefaultValue(1000)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Max Intensity Radius", "grade_marker_max_intensity", (o, value) =>
            {
                o.GetComponent<GradeMarker>().maxIntensityRadius = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Priority", "grade_marker_priority", (o, value) =>
            {
                o.GetComponent<GradeMarker>().priority = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Active", "grade_marker_start", (o, value) =>
            {
                o.GetComponent<GradeMarker>().enableGrade = value.GetValue();
            }).WithDefaultValue(true))
    ];
    
    public static readonly List<ConfigType> Prefab = GroupUtils.Merge(Generic,
    [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Preview Visibility", "prefab_visibility", (o, value) =>
            {
                o.GetComponent<Prefab>().visibility = value.GetValue();
            }).WithOptions("All", "Unlocked", "None").WithDefaultValue(0))
    ]);
    
    public static readonly List<ConfigType> ObjectLayerer = [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Target ID", "layerer_target", (o, value) =>
            {
                o.GetComponent<Layerer>().target = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Set Layer", "layerer_name", (o, value) =>
            {
                o.GetComponent<Layerer>().layer = LayerMask.NameToLayer(value.GetValue());
            })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Applied", "layerer_start_applied", (o, value) =>
            {
                o.GetComponent<Layerer>().start = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Recursive", "layerer_recursive", (o, value) =>
            {
                o.GetComponent<Layerer>().recursive = value.GetValue();
            }).WithDefaultValue(true))
    ];
    
    public static readonly List<ConfigType> ForegroundMarker = [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Target ID", "foreground_marker_target", (o, value) =>
            {
                o.GetComponent<MenuForegroundMarker>().id = value.GetValue();
            }))
    ];

    private static readonly ConfigType Hook = ConfigurationManager.RegisterConfigType(
        new IdConfigType("Path", "enemy_path", (o, value) =>
        {
            var hook = o.GetComponent<EnemyHook>();
            if (hook) hook.path = value.GetUnmodifiedValue();
            else
            {
                var oh = o.GetComponent<ObjectHook>();
                oh.path = value.GetUnmodifiedValue();
                oh.prefabPath = value.GetValue();
            }
        }));
    
    public static readonly List<ConfigType> ObjectHook = [
        Hook,
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Child Path", "object_hook_child_path", (o, value) =>
            {
                o.GetComponent<ObjectHook>().childPath = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Hook Mode", "object_hook_start", (o, value) =>
            {
                o.GetComponent<ObjectHook>().start = value.GetValue();
            }).WithOptions("Normal", "Deactivate", "Activate", "Duplicate").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Index", "object_hook_index", (o, value) =>
            {
                o.GetComponent<ObjectHook>().index = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Normal Activators", "remove_vanilla_disablers", (o, value) =>
            {
                if (value.GetValue())
                {
                    EnemyFixers.KeepActive(o);
                    o.RemoveComponent<ActivateIfPlayerdataFalse>();
                    o.RemoveComponent<ActivateIfPlayerdataTrue>();
                    o.AddComponent<IgnoreDisablers>();
                    o.RemoveComponent<Disabler>();
                }
            }).WithDefaultValue(false))
    ];
    
    public static readonly List<ConfigType> EnemyHook = GroupUtils.Merge(Generic, [
        Hook,
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Index", "enemy_hook_index", (o, value) =>
            {
                o.GetComponent<EnemyHook>().index = value.GetValue();
            }).WithDefaultValue(0))
    ]);
    
    public static readonly List<ConfigType> CocoonSpawnPoint = GroupUtils.Merge(Generic,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Disable Vanilla Points", "cocoon_disable_others", (o, value) =>
            {
                o.GetComponent<CustomGuidComponent>().overrideAll = value.GetValue();
            }).WithDefaultValue(false))
    ]);
    
    public static readonly List<ConfigType> Darkness = GroupUtils.Merge(Generic,
    [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Dark Level", "darkness_level", (o, value) =>
            {
                o.GetComponent<Darkness>().amount = value.GetValue();
            }).WithDefaultValue(2))
    ]);
    
    public static readonly List<ConfigType> Dust = GroupUtils.Merge(Generic,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Time", "dust_time", (o, value) =>
            {
                o.GetComponent<MiscFixers.Dust>().time = value.GetValue();
            }).WithDefaultValue(1))
    ]);
    
    public static readonly List<ConfigType> AudioPlayer = [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Play on Start", "audio_player_start", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().playOnStart = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "audio_player_cue_type", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().isAtmos = value.GetValue() == 1;
            }).WithDefaultValue(0).WithOptions("Music", "Atmos")),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Fade Time", "audio_player_fade_time", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().fadeTime = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Lock", "audio_player_lock", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().LockMusic = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Audio Cue", "audio_player_cue", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().cueId = value.GetValue();
            }).WithDefaultValue("None")),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Music Snapshot", "audio_player_music_snapshot", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().musicSnapshot = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Music Effects", "audio_player_music_effects", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().musicEffectSnapshot =
                    value.GetValue() == 2 ? "Low Health" : value.GetStringValue();
            }).WithDefaultValue(0).WithOptions("Normal", "Muffled", "Distorted")),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Atmos Snapshot", "audio_player_atmos_snapshot", (o, value) =>
            {
                o.GetComponent<AudioPlayer>().atmosSnapshot = value.GetValue();
            }))
    ];
    
    public static readonly List<ConfigType> CollisionChanger = [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Disable on Start", "collision_changer_disable", (o, value) =>
            {
                o.GetComponent<CollisionChanger>().startDisabled = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("First Object", "collision_changer_a", (o, value) =>
            {
                o.GetComponent<CollisionChanger>().id1 = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Second Object", "collision_changer_b", (o, value) =>
            {
                o.GetComponent<CollisionChanger>().id2 = value.GetValue();
            }))
    ];

    public static readonly List<ConfigType> Visible = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Visible", "is_visible", (o, value) =>
            {
                if (value.GetValue()) return;
                if (o.GetComponent<MiscFixers.PreviewState>()) return;
                o.RemoveComponent<MiscFixers.ColorLock>();
                
                foreach (var renderer in o.GetComponentsInChildren<tk2dSprite>(true))
                {
                    var col = renderer.color;
                    col.a = 0;
                    renderer.color = col;
                }
                foreach (var renderer in o.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    var col = renderer.color;
                    col.a = 0;
                    renderer.color = col;
                }
                
                o.AddComponent<MiscFixers.ColorLock>().permanent = true;
            }))
    ]);
    
    public static readonly List<ConfigType> VoidTsunami = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Camera Shake", "void_tsunami_shake", (o, value) =>
            {
                if (!value.GetValue()) o.RemoveComponentsInChildren<CameraControlAnimationEvents>();
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> DocksLift = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Offset L", "docks_lift_x_l", (o, value) =>
            {
                o.GetComponentInChildren<InteractableFixers.BoneCarriage>().leftOffset.x = value.GetValue();
            }).WithDefaultValue(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Offset L", "docks_lift_y_l", (o, value) =>
            {
                o.GetComponentInChildren<InteractableFixers.BoneCarriage>().leftOffset.y = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Offset R", "docks_lift_x_r", (o, value) =>
            {
                o.GetComponentInChildren<InteractableFixers.BoneCarriage>().rightOffset.x = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Offset R", "docks_lift_y_r", (o, value) =>
            {
                o.GetComponentInChildren<InteractableFixers.BoneCarriage>().rightOffset.y = value.GetValue();
            }).WithDefaultValue(0))
    ]);
    
    public static readonly List<ConfigType> Ventrica = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Decorations", "ventrica_decor", (o, value) =>
            {
                if (!value.GetValue())
                {
                    for (var i = 8; i <= 11; i++) o.transform.GetChild(3).GetChild(i).gameObject.SetActive(false);
                }
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Door ID", "ventrica_door_id", (o, value) =>
            {
                o.transform.GetChild(0).name = value.GetValue();
                o.LocateMyFSM("Tube Travel").FsmVariables.FindFsmString("Door Name").value = value.GetValue();
            }))
    ]);
    
    public static readonly List<ConfigType> Cocoon = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "cocoon_mode", (o, value) =>
            {
                switch (value.GetValue())
                {
                    case 1:
                        o.LocateMyFSM("Break").GetState("Return Currency").DisableAction(0);
                        break;
                    case 2:
                        o.LocateMyFSM("Break").enabled = false;
                        o.transform.GetChild(1).gameObject.SetActive(true);
                        o.transform.GetChild(1).GetChild(1).gameObject.SetActive(false);
                        o.transform.GetChild(1).GetChild(2).gameObject.SetActive(false);
                        o.transform.GetChild(1).GetChild(3).gameObject.SetActive(false);
                        break;
                }
            }).WithDefaultValue(0).WithOptions("Normal", "Fake", "Unbreakable")),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Return Currency/Silk", "cocoon_items", (o, value) =>
            {
                if (!value.GetValue())
                {
                    o.LocateMyFSM("Break").GetState("Return Currency").DisableAction(0);
                }
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Teleporter = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Target ID", "weaver_teleporter_target", (o, value) =>
            {
                o.GetComponent<MiscFixers.WeaverLiftModifier>().target = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "weaver_teleporter_mode", (o, value) =>
            {
                o.GetComponent<MiscFixers.WeaverLiftModifier>().mode = value.GetValue();
            }).WithDefaultValue(0).WithOptions("Top", "Bottom")),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Teleport Duration", "weaver_teleporter_duration", (o, value) =>
            {
                o.GetComponent<WeaverLift>().teleportDuration = value.GetValue();
            }))
    ]);
    
    public static readonly List<ConfigType> VerticalRing = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Move Distance", "vertical_ring_distance", (o, value) =>
            {
                o.transform.GetChild(3).SetLocalPositionY(value.GetValue());
            }).WithDefaultValue(5))
    ]);
    
    public static readonly List<ConfigType> Chest = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Rosary Count S", "chest_rosaries_s", (o, value) =>
            {
                o.LocateMyFSM("Chest Control").FsmVariables.FindFsmInt("Geo Small").Value = value.GetValue();
            }).WithDefaultValue(10)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Rosary Count M", "chest_rosaries_m", (o, value) =>
            {
                o.LocateMyFSM("Chest Control").FsmVariables.FindFsmInt("Geo Med").Value = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Rosary Count L", "chest_rosaries_l", (o, value) =>
            {
                o.LocateMyFSM("Chest Control").FsmVariables.FindFsmInt("Geo Large").Value = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Shard Count", "chest_shards", (o, value) =>
            {
                o.LocateMyFSM("Chest Control").FsmVariables.FindFsmInt("Shards").Value = value.GetValue();
            }).WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> Item = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Item ID", "item_id", (o, value) =>
            {
                o.GetComponent<CustomPickup>().item = value.GetValue();
            }).WithDefaultValue("Rosary_Set_Small")),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Contact Pickup", "item_touch", (o, value) =>
            {
                o.GetComponent<CustomPickup>().touch = value.GetValue();
            }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Ignore Limit", "item_ignore_obtained", (o, value) =>
            {
                o.GetComponent<CustomPickup>().ignoreObtained = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(new ChoiceConfigType("Stay Collected", "item_stay", (o, value) =>
        {
            o.GetComponent<CustomPickup>().persistence = value.GetValue();
        }).WithOptions("False", "Bench", "True"))
    ]);

    public static readonly List<ConfigType> CoralNut = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Hide Break", "coral_nut_hide", (o, value) =>
            {
                if (value.GetValue())
                {
                    foreach (var psr in o.GetComponentsInChildren<ParticleSystemRenderer>())
                    {
                        psr.enabled = false;
                    }

                    Object.Destroy(o.transform.GetChild(1).gameObject);
                    o.GetComponent<HitResponse>().spawnFling = [];
                    o.RemoveComponent<AudioSource>();
                }
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> LoreTablets = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Text", "tablet_text", (o, value) =>
            {
                o.GetComponentInChildren<BasicNPC>(true).talkText = [
                    new LocalisedString("ArchitectMod", value.GetValue())
                ];
            }).WithDefaultValue("Sample Text"))
    ]);

    public static readonly List<ConfigType> DoubleLoreTablet = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            MakePersistenceConfigType("Stay Activated", "double_tablet_stay")),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Initial Text", "double_tablet_text_1", (o, value) =>
            {
                o.GetComponentInChildren<BasicNPC>(true).talkText = [
                    new LocalisedString("ArchitectMod", value.GetValue())
                ];
            }).WithDefaultValue("Sample Text")),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Actual Text", "double_tablet_text_2", (o, value) =>
            {
                o.transform.GetChild(1).GetComponentInChildren<BasicNPC>(true).talkText = [
                    new LocalisedString("ArchitectMod", value.GetValue())
                ];
            }).WithDefaultValue("Sample Text"))
    ]);

    public static readonly List<ConfigType> Bell = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Extra Length", "bell_chain_length", (o, value) =>
            {
                o.transform.GetChild(0).GetChild(0).transform.position += new Vector3(0, value.GetValue());
                
                for (var i = 2; i < o.transform.GetChild(0).childCount; i++)
                {
                    o.transform.GetChild(0).GetChild(i).GetComponent<HingeJoint2D>().connectedAnchor +=
                        new Vector2(0, value.GetValue() / (o.transform.GetChild(0).childCount - 2));
                }
            }))
    ]);

    public static readonly List<ConfigType> JellyEgg = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Regen Time", "egg_regen", (o, value) =>
            {
                o.GetComponent<Behaviour.Custom.JellyEgg>().regenTime = value.GetValue();
            }).WithDefaultValue(-1))
    ]);

    public static readonly List<ConfigType> NeedolinGate = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Show Strings", "needolin_gate_strings", (o, value) =>
            {
                if (!value.GetValue())
                {
                    o.transform.GetChild(1).gameObject.SetActive(false);
                    o.transform.GetChild(2).gameObject.SetActive(false);
                    o.transform.GetChild(17).gameObject.SetActive(false);
                    o.transform.GetChild(25).gameObject.SetActive(false);
                }
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> JunkPipe = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Terrain Collision", "junk_pipe_terrain", (o, value) =>
            {
                if (value.GetValue()) return;
                o.transform.GetChild(5).gameObject.SetActive(false);
                o.transform.GetChild(6).gameObject.SetActive(false);
                o.transform.GetChild(7).gameObject.SetActive(false);
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> BlackThreader = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "voider_id", (o, value) =>
            {
                o.GetComponent<BlackThreader>().id = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Effects", "voider_side_effects", (o, value) =>
            {
                o.GetComponent<BlackThreader>().sideEffects = value.GetValue();
            }).WithOptions("All", "Hazard", "Visual", "Audio").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Void Circle Chance", "voider_ball", (o, value) =>
            {
                o.GetComponent<BlackThreader>().chances[0] = Mathf.Abs(value.GetValue());
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Void Shot Chance", "voider_shot", (o, value) =>
            {
                o.GetComponent<BlackThreader>().chances[1] = Mathf.Abs(value.GetValue());
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Void Spew Chance", "voider_vomit", (o, value) =>
            {
                o.GetComponent<BlackThreader>().chances[2] = Mathf.Abs(value.GetValue());
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Void Lash Chance", "voider_whip", (o, value) =>
            {
                o.GetComponent<BlackThreader>().chances[3] = Mathf.Abs(value.GetValue());
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Trigger Mode", "voider_mode", (o, value) =>
            {
                o.GetComponent<BlackThreader>().mode = value.GetValue();
            }).WithOptions("From Start", "Event Only").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Health Multiplier", "voider_hp_mul", (o, value) =>
            {
                o.GetComponent<BlackThreader>().hpMultiplier = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Attack Naturally", "voider_no_attack", (o, value) =>
            {
                o.GetComponent<BlackThreader>().blockAttacks = !value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Require Act 3", "voider_do_check", (o, value) =>
            {
                o.GetComponent<BlackThreader>().requireAct3 = value.GetValue();
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> Plasmifier = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "plasmifier_id", (o, value) =>
            {
                o.GetComponent<Plasmifier>().id = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Trigger Mode", "plasmifier_mode", (o, value) =>
            {
                o.GetComponent<Plasmifier>().mode = value.GetValue();
            }).WithOptions("From Start", "Event Only").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Heal Amount", "plasmifier_heal", (o, value) =>
            {
                o.GetComponent<Plasmifier>().heal = value.GetValue();
            }).WithDefaultValue(5))
    ]);

    public static readonly List<ConfigType> Shielder = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "shielder_id", (o, value) =>
            {
                o.GetComponent<Shielder>().id = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Applied", "shielder_start_applied", (o, value) =>
            {
                o.GetComponent<Shielder>().startApplied = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Generic", "shielder_generic", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<Shielder>().extraImmunities.Add(AttackTypes.Generic);
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Lightning", "shielder_lightning", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<Shielder>().extraImmunities.Add(AttackTypes.Lightning);
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Spell", "shielder_spell", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<Shielder>().extraImmunities.Add(AttackTypes.Spell);
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Heavy", "shielder_heavy", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<Shielder>().extraImmunities.Add(AttackTypes.Heavy);
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Water", "shielder_water", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToWater = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Lava", "shielder_lava", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToLava = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Coal", "shielder_coal", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToCoal = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Explosions", "shielder_explosions", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToExplosions = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Needle", "shielder_nail", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToNailAttacks = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Spikes", "shielder_spikes", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToSpikes = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Traps", "shielder_traps", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToTraps = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Beams", "shielder_beams", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToBeams = value.GetValue();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immune to Hunter Weapons", "shielder_hunter", (o, value) =>
            {
                o.GetComponent<Shielder>().immuneToHunterWeapon = value.GetValue();
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> AnimPlayer = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Clip Name", "anim_clip", (o, value) =>
            {
                o.GetComponent<PlayerAnimPlayer>().clipName = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Duration Override", "anim_duration", (o, value) =>
            {
                var ap = o.GetComponent<PlayerAnimPlayer>();
                ap.overrideAnimTime = true;
                ap.animTime = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Take Control", "anim_take_ctrl", (o, value) =>
            {
                o.GetComponent<PlayerAnimPlayer>().takeCtrl = value.GetValue();
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> TimeSlower = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Time Scale", "time_scale", (o, value) =>
            {
                o.GetComponent<TimeSlower>().targetSpeed = value.GetValue();
            }).WithDefaultValue(0.25f)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Change Time", "time_change", (o, value) =>
            {
                o.GetComponent<TimeSlower>().changeTime = value.GetValue();
            }).WithDefaultValue(0.1f)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Wait Time", "time_wait", (o, value) =>
            {
                o.GetComponent<TimeSlower>().waitTime = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Return Time", "time_return", (o, value) =>
            {
                o.GetComponent<TimeSlower>().returnTime = value.GetValue();
            }).WithDefaultValue(0.75f)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Prevent Pausing Game", "time_prevent_pausing", (o, value) =>
            {
                o.GetComponent<TimeSlower>().noPause = value.GetValue();
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Toll = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Cost", "toll_cost", (o, value) =>
            {
                o.LocateMyFSM("Behaviour (special)").FsmVariables.FindFsmInt("Cost")
                    .value = Math.Max(1, value.GetValue());
            }).WithDefaultValue(100)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Text", "toll_text", (o, value) =>
            {
                o.GetComponent<MiscFixers.Toll>().text = value.GetValue();
            }).WithDefaultValue("Sample Text"))
    ]);

    public static readonly List<ConfigType> MapStateHook = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Memory", "msh_state", (o, value) =>
            {
                o.GetComponent<MapStateHook>().memory = value.GetValue();
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> CameraBorder = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Border Type", "camera_border_type", (o, value) =>
            {
                o.GetComponent<CameraBorder>().type = value.GetValue();
            }).WithOptions("Left", "Right", "Top", "Bottom", "Lock").WithDefaultValue(4)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Active Mode", "camera_border_mode", (o, value) =>
            {
                o.GetComponent<CameraBorder>().activeType = value.GetValue();
            }).WithOptions("Both", "Gameplay", "Binoculars").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> Wisp = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Range Multiplier", "wisp_range", (o, value) =>
        {
            var col = o.transform.GetChild(0).GetComponent<CircleCollider2D>();
            if (value.GetValue() == 0) col.enabled = false;
            else col.radius *= value.GetValue();
        }).WithDefaultValue(1).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> AllyWisp = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Range Multiplier", "ally_wisp_range", (o, value) =>
        {
            var col = o.GetComponent<MiscFixers.AllyWisp>().range.GetComponent<CircleCollider2D>();
            if (value.GetValue() == 0) col.enabled = false;
            else col.radius *= value.GetValue();
        }).WithDefaultValue(1).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Roar = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Time", "roar_time", (o, value) =>
        {
            o.GetComponent<RoarEffect>().time = value.GetValue();
        }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(new ChoiceConfigType("Size", "roar_size", (o, value) =>
        {
            o.GetComponent<RoarEffect>().small = value.GetValue() == 1;
        }).WithOptions("Large", "Small").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> CloseableGates = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Open", "gate_start_open", (o, value) =>
            {
                var gate = o.GetComponent<Gate>();
                if (gate)
                {
                    if (!value.GetValue()) return;
                    gate.Opened();
                }
                else
                {
                    o.GetComponent<PlayMakerFSM>().FsmVariables.FindFsmBool("Start Closed").Value = !value.GetValue();
                }
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> Relay = [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Relay ID", "relay_id", (o, value) =>
            {
                o.GetComponent<Relay>().id = value.GetValue();
            }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Reset on Bench", "relay_bench_reset", (o, value) =>
            {
                o.GetComponent<Relay>().semiPersistent = value.GetValue();
            }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Delay", "relay_delay", (o, value) =>
            {
                o.GetComponent<Relay>().delay = value.GetValue();
            }).WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Relay Chance", "relay_chance", (o, value) =>
            {
                o.GetComponent<Relay>().relayChance = value.GetValue();
            }).WithDefaultValue(1).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Trigger on Load", "relay_load_trigger", (o, value) =>
            {
                o.GetComponent<Relay>().broadcastImmediately = value.GetValue();
            }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Enabled", "relay_start_active", (o, value) =>
            {
                o.GetComponent<Relay>().startActivated = value.GetValue();
            }).WithDefaultValue(true).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("[Deprecated]", "relay_multiplayer", (_, _) => { }))
    ];
    
    public static readonly List<ConfigType> Timer =  GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Delay", "timer_start_delay", (o, value) =>
            {
                o.GetComponent<Timer>().startDelay = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Repeat Delay", "timer_repeat_delay", (o, value) =>
            {
                o.GetComponent<Timer>().repeatDelay = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Random Delay", "timer_rand_delay", (o, value) =>
            {
                o.GetComponent<Timer>().randDelay = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Max Calls", "timer_limit", (o, value) =>
            {
                o.GetComponent<Timer>().maxCalls = value.GetValue();
            }))
    ]);
    
    public static readonly List<ConfigType> Mutable =  GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Mute Sound", "mutable_muted", (o, value) =>
            {
                o.GetComponentInChildren<SoundMaker>().muted = value.GetValue();
            }).WithDefaultValue(false).WithPriority(-1))
    ]);
    
    public static readonly List<ConfigType> Coral =  GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Grown", "coral_start_up", (o, value) =>
            {
                o.GetComponent<ActivatingBase>().startActive = value.GetValue();
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> AbilityCrystal =  GroupUtils.Merge(Mutable, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Regen Time", "crystal_regen_time", (o, value) =>
            {
                o.GetComponent<AbilityCrystal>().regenTime = value.GetValue();
            }).WithDefaultValue(2.5f)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Single Use", "crystal_single_use", (o, value) =>
            {
                o.GetComponent<AbilityCrystal>().singleUse = value.GetValue();
            }).WithDefaultValue(false).WithPriority(-1))
    ]);
    
    public static readonly List<ConfigType> Duplicator =  GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "duplicator_id", (o, value) =>
            {
                o.GetComponent<ObjectDuplicator>().id = value.GetValue();
            }))
    ]);
    
    public static readonly List<ConfigType> Camera =  GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "camera_view_id", (o, value) =>
            {
                o.GetComponent<CameraObjects.CustomCamera>().id = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Resolution", "camera_resolution", (o, value) =>
            {
                o.GetComponent<CameraObjects.CustomCamera>().resolution = value.GetValue();
            }).WithDefaultValue(1024)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Zoom", "camera_zoom_amount", (o, value) =>
            {
                o.GetComponent<tk2dCamera>().zoomFactor = value.GetValue();
            }).WithDefaultValue(1))
    ]);
    
    public static readonly List<ConfigType> Zaprock =  GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Delay", "zap_delay", (o, value) =>
            {
                ((Wait)o.LocateMyFSM("Control").GetState("Start Pause").Actions[0]).time = value.GetValue();
            }).WithDefaultValue(0.25f)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Cooldown", "zap_cooldown", (o, value) =>
            {
                var zp = o.LocateMyFSM("Control").GetState("Zap Pause");
                var wait = (WaitRandom)zp.Actions[1];
                wait.timeMin = wait.timeMax = value.GetValue();
                zp.DisableAction(0);
                zp.DisableAction(2);
            }).WithDefaultValue(1))
    ]);
    
    public static readonly List<ConfigType> Scales =  GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Start Tilt", "scales_start_tilt", (o, value) =>
            {
                var fsm = o.transform.Find("Arm").GetComponent<PlayMakerFSM>();
                fsm.FsmVariables.FindFsmBool("Start R").value = value.GetValue() == 1;
                fsm.FsmVariables.FindFsmBool("Start L").value = value.GetValue() == 0;
            }).WithOptions("Left", "Right", "Middle").WithDefaultValue(2))
    ]);

    public static readonly List<ConfigType> Levers = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Pulled", "lever_stay_pulled"))
    ]);
    
    public static readonly List<ConfigType> Buttons = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Pushed", "button_stay_pushed"))
    ]);

    public static readonly List<ConfigType> Frost = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Freeze Speed", "frost_speed", (o, value) =>
            {
                o.GetComponent<FrostMarker>().frostSpeed = value.GetValue();
            }).WithDefaultValue(10)
        )
    ]);

    public static readonly List<ConfigType> Stretchable = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(new Vector2ConfigType("Scale", "object_scale",
                (o, value) =>
                {
                    o.transform.SetScale2D(o.transform.localScale * value.GetValue());
                }, (o, value, ctx) =>
                {
                    if (ctx != ConfigurationManager.PreviewContext.Cursor) return;
                    if (EditManager.CurrentObject is not PlaceableObject placeable) return;
                    o.transform.SetScale2D((placeable.IgnoreScale ? Vector2.one : placeable.Prefab.transform.localScale) * 
                                           value.GetValue() * EditManager.CurrentScale);
                    if (EditManager.CurrentlyFlipped) o.transform.SetScaleX(-o.transform.GetScaleX());
                })
            .WithDefaultValue(Vector2.one).WithPriority(-1))
    ]);
    
    public static readonly List<ConfigType> EnviroRegion = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Environment Type", "enviro_region_type", (o, value) =>
            {
                var val = value.GetStringValue();
                switch (val)
                {
                    case "WaterS":
                        val = "ShallowWater";
                        break;
                    case "WaterRun":
                        val = "RunningWater";
                        break;
                }
                if (!Enum.TryParse<EnvironmentTypes>(val, out var enviro)) return;
                o.GetComponent<EnviroRegion>().environmentType = enviro;
            }).WithOptions(
                "Dust",
                "Grass",
                "Bone",
                "WaterS",
                "Metal",
                "NoEffect",
                "Moss",
                "Sand",
                "Bell",
                "WetMetal",
                "ThinMetal",
                "Wood",
                "Silk",
                "WetWood",
                "WaterRun",
                "PeakPuff",
                "FlowerField").WithDefaultValue(0))
    ]);
    
    public static readonly List<ConfigType> Treadmill = GroupUtils.Merge(Stretchable, GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Override Speed", "treadmill_speed", (o, value) =>
            {
                var val = value.GetValue();
                
                var ht = o.GetComponent<HeroTreadmill>();
                var iht = o.GetComponent<InverseHeroTreadmill>();

                if (ht)
                {
                    ht.OnDisable();
                    Object.Destroy(ht);
                }
                if (iht)
                {
                    iht.OnDisable();
                    Object.Destroy(iht);
                }
                
                o.GetComponent<Animator>().speed = val / 5;
                o.GetComponent<CogRotationController>().rotationMultiplier = val / 5;

                if (o.transform.localScale.x > 0) val = -val;
                o.GetComponentInChildren<ConveyorBelt>().speed = val;
            }))
    ]));

    /*public static readonly List<ConfigType> VoidTendrils = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(new BoolConfigType("Ignore Everbloom", "tendrils_ignore_flower",
            (o, value) =>
            {
                if (!value.GetValue()) return;
                o.LocateMyFSM("Control").GetState("Needolin Wait").DisableAction(2);
            }).WithDefaultValue(true))
    ]);*/
    
    public static readonly List<ConfigType> PlayerBarrier = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(new BoolConfigType("Can Slide On", "player_barrier_slider",
                (o, value) =>
                {
                    if (!value.GetValue()) o.AddComponent<NonSlider>();
                })
            .WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Updraft = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Width", "updraft_width",
                    (o, value) => { o.transform.SetScaleX(o.transform.GetScaleX() * value.GetValue()); },
                    (o, value, ctx) =>
                    {
                        if (ctx == ConfigurationManager.PreviewContext.Placement) return;
                        o.transform.SetScaleX(o.transform.GetScaleX() * value.GetValue());
                    })
                .WithDefaultValue(1.5f).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Height", "updraft_height",
                    (o, value) => { o.transform.SetScaleY(o.transform.GetScaleY() * value.GetValue() * 2); },
                    (o, value, ctx) =>
                    {
                        if (ctx == ConfigurationManager.PreviewContext.Placement)
                        {
                            o.transform.SetScaleY(o.transform.GetScaleY() / 2);
                        } else o.transform.SetScaleY(o.transform.GetScaleY() * value.GetValue());
                    })
                .WithDefaultValue(5).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Functionality", "updraft_functional",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    var fsm = o.GetComponent<PlayMakerFSM>();
                    if (!fsm) return;
                    var state = fsm.GetState(fsm.ActiveStateName);
                    if (state == null) return;
                    state.transitions = [];
                }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Wind =  GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Show Particles", "wind_particles", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<Wind>().SetupParticles();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Wind Speed", "wind_speed", (o, value) =>
            {
                o.GetComponent<Wind>().speed = value.GetValue() * 10;
            }).WithDefaultValue(3).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Affects Player", "wind_affects_player", (o, value) =>
            {
                o.GetComponent<Wind>().affectsPlayer = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Affects Enemies", "wind_affects_enemies", (o, value) =>
            {
                o.GetComponent<Wind>().affectsEnemies = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Affects Projectiles", "wind_affects_projectiles", (o, value) =>
            {
                o.GetComponent<Wind>().affectsProjectiles = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Particle R", "wind_colour_r", (o, value) =>
            {
                o.GetComponent<Wind>().r = value.GetValue();
            }, (o, value, arg3) =>
            {
                if (arg3 == ConfigurationManager.PreviewContext.Cursor) return;
                var sr = o.GetComponent<SpriteRenderer>();
                var color = sr.color;
                color.r = value.GetValue();
                sr.color = color;
            }).WithDefaultValue(1).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Particle G", "wind_colour_g", (o, value) =>
            {
                o.GetComponent<Wind>().g = value.GetValue();
            }, (o, value, arg3) =>
            {
                if (arg3 == ConfigurationManager.PreviewContext.Cursor) return;
                var sr = o.GetComponent<SpriteRenderer>();
                var color = sr.color;
                color.g = value.GetValue();
                sr.color = color;
            }).WithDefaultValue(1).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Particle B", "wind_colour_b", (o, value) =>
            {
                o.GetComponent<Wind>().b = value.GetValue();
            }, (o, value, arg3) =>
            {
                if (arg3 == ConfigurationManager.PreviewContext.Cursor) return;
                var sr = o.GetComponent<SpriteRenderer>();
                var color = sr.color;
                color.b = value.GetValue();
                sr.color = color;
            }).WithDefaultValue(1).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Particle A", "wind_colour_a", (o, value) =>
            {
                o.GetComponent<Wind>().a = value.GetValue();
            }).WithDefaultValue(1).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Slope = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Slide Speed", "slope_speed",
                (o, value) =>
                {
                    var val = value.GetValue();
                    o.GetComponent<SlideSurface>().shallowSlideSpeed *= val;
                    o.GetComponent<SlideSurface>().steepSlideSpeed *= val;
                }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Show Particles", "slope_particles",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.GetComponent<SlideSurface>().slideParticles = [null, null, null];
                }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Water = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Maggoted", "water_maggot",
                (o, value) =>
                {
                    o.GetComponent<MiscFixers.Water>().maggot = value.GetValue();
                }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Voided", "water_void",
                (o, value) =>
                {
                    o.GetComponent<MiscFixers.Water>().abyss = value.GetValue();
                    o.transform.GetChild(0).gameObject.LocateMyFSM("Volt Travel").enabled = false;
                }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Salty", "water_salty",
                (o, value) =>
                {
                    o.GetComponent<MiscFixers.Water>().salty = value.GetValue();
                }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Hazard", "water_hazard",
                (o, value) =>
                {
                    o.GetComponent<SurfaceWaterRegion>().isFlowHazard = value.GetValue();
                }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Flow Speed", "water_flow_speed",
                (o, value) =>
                {
                    o.GetComponent<SurfaceWaterRegion>().flowSpeed = value.GetValue();
                }).WithDefaultValue(0).WithPriority(-1))
    ]);
    
    private static readonly int WaveSpeed = Shader.PropertyToID("_WaveSpeed");
    private static readonly int WaveHeight = Shader.PropertyToID("_WaveHeight");
    private static readonly int WaveFrequency = Shader.PropertyToID("_WaveFrequency");

    public static readonly List<ConfigType> Waves = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Speed", "waves_speed",
                (o, value) =>
                {
                    var val = value.GetValue();
                    foreach (var rend in o.GetComponentsInChildren<MeshRenderer>())
                    {
                        rend.material.SetFloat(Speed, rend.material.GetFloat(Speed) * val);
                        rend.material.SetFloat(WaveSpeed, rend.material.GetFloat(WaveSpeed) * val);
                    }
                }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Height", "waves_height",
                (o, value) =>
                {
                    var val = value.GetValue();
                    foreach (var rend in o.GetComponentsInChildren<MeshRenderer>())
                    {
                        rend.material.SetFloat(WaveHeight, rend.material.GetFloat(WaveHeight) * val);
                    }
                }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Frequency", "waves_frequency",
                (o, value) =>
                {
                    var val = value.GetValue();
                    foreach (var rend in o.GetComponentsInChildren<MeshRenderer>())
                    {
                        rend.material.SetFloat(WaveFrequency, rend.material.GetFloat(WaveFrequency) * val);
                    }
                }).WithDefaultValue(1))
    ]);

    public static readonly List<ConfigType> DreamBlock = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Show Particles", "show_particles_dream",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    o.GetComponent<DreamBlock>().SetupParticles();
                }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> CradlePlat = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Moved", "cradle_plat_stay")
            .WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Move Distance (Y)", "cradle_plat_dist_y",
                (o, value) =>
                {
                    o.GetComponent<CrankPlat>().endPoint.transform.SetLocalPositionY(value.GetValue());
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Move Distance (X)", "cradle_plat_dist_x",
                (o, value) =>
                {
                    o.GetComponent<CrankPlat>().endPoint.transform.SetLocalPositionX(value.GetValue());
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Hit Force", "cradle_plat_force",
                (o, value) =>
                {
                    o.GetComponent<CrankPlat>().hitForce = value.GetValue();
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Max Hit Speed", "cradle_max_speed",
                (o, value) =>
                {
                    o.GetComponent<CrankPlat>().maxHitSpeed = value.GetValue();
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Max Return Speed", "cradle_max_return",
                (o, value) =>
                {
                    o.GetComponent<CrankPlat>().maxReturnSpeed = value.GetValue();
                }).WithPriority(-1))
    ]);

    private static readonly string[] CrumbleHazardStates = ["Drop Antic", "Drop", "Return Antic"];
    public static readonly List<ConfigType> CrumblePlat = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Respawn on Hazard", "crumble_hazard_respawn",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    var fsm = o.LocateMyFSM("Control");

                    foreach (var s in CrumbleHazardStates)
                    {
                        var drop = fsm.GetState(s);
                        drop.transitions = drop.transitions
                            .Where(trans => trans.EventName != "HAZARD RESPAWNED").ToArray();
                    }
                }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Respawn Time", "crumble_respawn_time",
                (o, value) =>
                {
                    o.LocateMyFSM("Control").FsmVariables.FindFsmFloat("Return Time").Value = value.GetValue();
                }).WithDefaultValue(3))
    ]);

    public static readonly List<ConfigType> PersistentUsable = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Used", "usable_stay"))
    ]);

    public static readonly List<ConfigType> SilkSpool = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Stay Used", "spool_used",
                    (o, value) =>
                    {
                        if (value.GetValue()) return;
                        o.RemoveComponent<PersistentIntItem>();
                    })
                .WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> SilkHeart = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Give Silk Heart", "heart_get",
                    (o, value) =>
                    {
                        if (value.GetValue()) return;
                        o.LocateMyFSM("Control").GetState("Set Data").DisableAction(0);
                    }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> MaskAndSpool = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Collected", "mask_stay")
            .WithDefaultValue(2))
    ]);

    public static readonly List<ConfigType> SilkLever = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Pulled", "silk_lever_stay", (o, item) =>
        {
            o.GetComponent<Lever>().persistent = item;
            
            item.OnSetSaveState += value =>
            {
                if (!value) return;
                EventManager.BroadcastEvent(o, "OnPull");
                EventManager.BroadcastEvent(o, "LoadedPulled");
            };
        }))
    ]);

    private static readonly ConfigType RenderLayer = ConfigurationManager.RegisterConfigType(
        new IntConfigType("Render Layer", "obj_layer",
                (o, value) =>
                {
                    foreach (var comp in o.GetComponentsInChildren<Renderer>())
                        comp.sortingOrder = value.GetValue();
                }, (o, value, _) =>
                {
                    foreach (var comp in o.GetComponentsInChildren<Renderer>())
                        comp.sortingOrder = value.GetValue();
                })
            .WithDefaultValue(0));
    
    public static readonly List<ConfigType> Sandcarver = GroupUtils.Merge(Visible,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Appear Range", "sandcarver_range", (o, value) =>
            {
                o.GetComponentInChildren<CircleCollider2D>().radius = value.GetValue();
            }).WithDefaultValue(4))
    ]);

    public static readonly List<ConfigType> CameraView = GroupUtils.Merge(Stretchable, [
        RenderLayer,
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("On UI", "ui_camera_target_on_ui",
                (o, value) =>
                {
                    o.GetOrAddComponent<CameraObjects.CustomCameraTarget>().onUI = value.GetValue();
                }).WithDefaultValue(false).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("UI Offset", "ui_camera_target_offset",
                (o, value) =>
                {
                    var cct = o.GetOrAddComponent<CameraObjects.CustomCameraTarget>();
                    var val = value.GetValue();
                    cct.xOffset = val.x;
                    cct.yOffset = val.y;
                }).WithDefaultValue(Vector2.zero).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("UI Shift With", "ui_camera_target_anchor",
                (o, value) =>
                {
                    o.GetOrAddComponent<CameraObjects.CustomCameraTarget>().anchorTo = value.GetValue();
                }).WithOptions("None", "LastMask", "LastTool").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("UI Hide with HUD", "ui_camera_target_hide_with_hud",
                (o, value) =>
                {
                    o.GetOrAddComponent<CameraObjects.CustomCameraTarget>().ignoreHudOut = !value.GetValue();
                }).WithDefaultValue(true).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Dialogue = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Dialogue", "shakra_text", (o, value) =>
            {
                o.GetComponent<MiscFixers.Npc>().text = value.GetValue();
            }).WithDefaultValue("Sample Text").WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Npcs = GroupUtils.Merge(Visible, GroupUtils.Merge(Dialogue, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Needolin Dialogue", "needolin_on", (o, value) =>
            {
                if (value.GetValue()) return;
                o.RemoveComponentsInChildren<NeedolinTextOwner>();
            }).WithDefaultValue(true))
    ]));

    public static readonly List<ConfigType> Pavo = GroupUtils.Merge(Npcs, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Distance L", "pavo_dist_l", (o, value) =>
            {
                o.GetComponent<MiscFixers.Pavo>().walkL = value.GetValue();
            }).WithDefaultValue(2)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Distance R", "pavo_dist_r", (o, value) =>
            {
                o.GetComponent<MiscFixers.Pavo>().walkR = value.GetValue();
            }).WithDefaultValue(2))
    ]);

    public static readonly List<ConfigType> MrMushroom = GroupUtils.Merge(Visible, GroupUtils.Merge(Dialogue, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Notice Dialogue", "mr_mushroom_notice_dlg", (o, value) =>
            {
                o.GetComponent<MiscFixers.MrMushroom>().noticeText = value.GetValue();
            }).WithDefaultValue("Sample Text")),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "mr_mushroom_mode", (o, value) =>
            {
                o.GetComponent<MiscFixers.MrMushroom>().mode = value.GetValue();
            }).WithOptions("Normal", "Final").WithDefaultValue(0))
    ]));

    public static readonly List<ConfigType> SeerZi = GroupUtils.Merge(Npcs, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Awake", "zi_awake", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<MiscFixers.Zi>().DoWake();
            }).WithDefaultValue(true))

    ]);

    public static readonly List<ConfigType> MaskMaker = GroupUtils.Merge(Npcs, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Unmasked Dialogue", "mask_maker_unmasked_text", (o, value) =>
            {
                o.GetComponent<MiscFixers.MaskMaker>().unmasked = value.GetValue();
            }).WithDefaultValue("Sample Text").WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Shakra = GroupUtils.Merge(Npcs, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Attack Enemies", "shakra_attack", (o, value) =>
            {
                if (value.GetValue()) return;
                Object.Destroy(o.LocateMyFSM("Attack Enemies"));
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Sherma = GroupUtils.Merge(Npcs, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Start State", "sherma_awake", (o, value) =>
            {
                o.GetComponent<MiscFixers.Sherma>().startState = value.GetValue();
            }).WithOptions("Idle", "Asleep", "Singing").WithDefaultValue(0))
    ]);
    
    public static readonly List<ConfigType> Caretaker = GroupUtils.Merge(Npcs, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Call Out", "caretaker_call", (o, value) =>
            {
                o.GetComponent<MiscFixers.Caretaker>().hail = value.GetValue();
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> Silkfly = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Direction", "silkfly_x", (o, value) =>
            {
                o.GetComponent<MiscFixers.Silkfly>().xOffset = value.GetValue();
            }).WithDefaultValue(5)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Direction", "silkfly_y", (o, value) =>
            {
                o.GetComponent<MiscFixers.Silkfly>().yOffset = value.GetValue();
            }).WithDefaultValue(5))
    ]);

    public static readonly List<ConfigType> Fayforn = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Feather Effect", "makes_snow", (o, value) =>
            {
                if (value.GetValue()) return;
                var featherChild = o.transform.Find("feather_loop");
                if (featherChild)
                {
                    Object.Destroy(featherChild.gameObject);
                }
            }).WithDefaultValue(true))
    ]);
    
    private static readonly int HeatSpeed = Shader.PropertyToID("_SpeedY");

    public static readonly List<ConfigType> HeatPlane = GroupUtils.Merge(Generic, [
        
        ConfigurationManager.RegisterConfigType(new Vector2ConfigType("Scale", "heat_effect_scale",
                (o, value) =>
                {
                    var val = value.GetValue();
                    o.transform.SetScaleX(o.transform.GetScaleX() * val.x);
                    o.transform.SetScaleZ(o.transform.GetScaleZ() * val.y);
                },
                (o, value, ctx) =>
                {
                    if (ctx != ConfigurationManager.PreviewContext.Cursor) return;
                    if (EditManager.CurrentObject is not PlaceableObject placeable) return;
                    o.transform.SetScale2D(placeable.Prefab.transform.localScale * value.GetValue() * EditManager.CurrentScale);
                })
            .WithDefaultValue(Vector2.one)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Speed", "heat_speed",
                (o, value) =>
                {
                    var mr = o.GetComponent<MeshRenderer>();
                    mr.material.SetFloat(HeatSpeed, -0.5f * value.GetValue());
                }).WithDefaultValue(1).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Decorations = GroupUtils.Merge(Visible, [
        RenderLayer
    ]);

    public static readonly List<ConfigType> StretchDecor = GroupUtils.Merge(Stretchable, GroupUtils.Merge(Decorations, []));
    
    public static readonly List<ConfigType> StretchColourDecor = GroupUtils.Merge(StretchDecor, [
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Colour", "png_sprite_colour",
                (o, value) =>
                {
                    var col = value.GetValue();
                    if (o.GetComponent<MiscFixers.PreviewState>()) col.a = Mathf.Max(col.a, 0.1f);
                    o.GetComponentInChildren<SpriteRenderer>().color = col;
                }, true).WithDefaultValue(Color.white).WithPriority(-1))
    ]);
    
    public static readonly List<ConfigType> Vines = GroupUtils.Merge(Decorations, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Damage Player", "vines_hurt_player",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.RemoveComponentsInChildren<DamageHero>();
                })
                .WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> PersistentBreakable = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Broken", "breakable_stay"))
    ]);

    public static readonly List<ConfigType> Statue = GroupUtils.Merge(PersistentBreakable, [
        ConfigurationManager.RegisterConfigType(new IntConfigType(
            "Hits To Break", "statue_total_hits", (o, value) =>
            {
                var bh = o.GetComponent<BreakableHolder>();
                bh.totalHits = bh.hitsLeft = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(new IntConfigType(
            "Shards Per Hit", "statue_shards_per", (o, value) =>
            {
                o.GetComponent<BreakableHolder>().payoutPerHit = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(new IntConfigType(
            "Final Hit Shards", "statue_shards_final", (o, value) =>
            {
                o.GetComponent<BreakableHolder>().finalPayout = value.GetValue();
            }))
    ]);

    public static readonly List<ConfigType> BodySack = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(new BoolConfigType(
            "Drop Corpse", "corpse_in_bag", (o, value) =>
            {
                if (!value.GetValue()) o.RemoveComponentsInChildren<BreakableGenerateCorpse>();
            }).WithDefaultValue(true))
    ]);

    private static readonly ConfigType IsBreakable = ConfigurationManager.RegisterConfigType(new BoolConfigType(
        "Breakable", "breakable_on", (o, value) =>
        {
            if (!value.GetValue()) o.RemoveComponentsInChildren<Breakable>();
        }).WithDefaultValue(true));
    
    public static readonly List<ConfigType> BreakableDecor = GroupUtils.Merge(Decorations, [IsBreakable]);

    public static readonly List<ConfigType> WispLanterns = GroupUtils.Merge(Bell, GroupUtils.Merge(PersistentBreakable, [IsBreakable]));

    public static readonly List<ConfigType> BreakableWall = GroupUtils.Merge(PersistentBreakable, [
        ConfigurationManager.RegisterConfigType(new IntConfigType("Required Hits", "breakable_hits", (o, value) =>
        {
            o.LocateMyFSM("breakable_wall_v2").FsmVariables.FindFsmInt("Hits").Value = value.GetValue();
        }).WithDefaultValue(4))
    ]);

    public static readonly List<ConfigType> ExplodingWall = GroupUtils.Merge(PersistentBreakable, [
        ConfigurationManager.RegisterConfigType(new BoolConfigType("Include Wall", "exploding_wall_wall", (o, value) =>
        {
            if (value.GetValue()) return;
            o.GetComponent<BoxCollider2D>().enabled = false;
            o.transform.GetChild(1).gameObject.SetActive(false);
            o.transform.GetChild(2).gameObject.SetActive(false);
            o.transform.GetChild(3).gameObject.SetActive(false);
        }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> LifebloodCocoons = GroupUtils.Merge(PersistentBreakable, [
        ConfigurationManager.RegisterConfigType(new IntConfigType("Lifeseed Count", "lifeblood_count", (o, value) =>
        {
            var fling = o.GetComponent<HealthCocoon>().flingPrefabs[2];
            fling.MinAmount = fling.MaxAmount = value.GetValue();
        }).WithDefaultValue(2).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> TrackPoint = [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Track ID", "track_id", (o, value) =>
            {
                o.GetComponent<SplineObjects.SplinePoint>().id = value.GetValue();
            }).WithDefaultValue("1").WithPriority(-1))
    ];

    public static readonly List<ConfigType> TrackStartPoint = GroupUtils.Merge(Visible, GroupUtils.Merge(TrackPoint, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Speed", "track_speed", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().speed = value.GetValue();
            }).WithDefaultValue(10)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Width", "track_width", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().width = value.GetValue();
            }).WithDefaultValue(0.3f)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Colour", "track_colour", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().LineColour = value.GetValue();
            }, true).WithDefaultValue(new Color(1, 1, 1, 0.1f)))
    ]));

    private static readonly int Default = LayerMask.NameToLayer("Default");

    public static readonly List<ConfigType> Colliders = GroupUtils.Merge(Stretchable, GroupUtils.Merge(Decorations, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Collision Type", "collider_type", (o, value) =>
                {
                    switch (value.GetValue())
                    {
                        case 0:
                            o.RemoveComponentsInChildren<Collider2D>();
                            break;
                        case 1:
                            o.layer = (int)PhysLayers.ENEMY_ATTACK;
                            var collider = o.GetComponentInChildren<Collider2D>();
                            var dh = collider.gameObject.AddComponent<DamageHero>();
                            dh.OnDamagedHero = new UnityEvent();
                            dh.hazardType = HazardType.SPIKES;
                            dh.gameObject.AddComponent<NonBouncer>();
                            break;
                        case 2:
                            o.GetComponentInChildren<Collider2D>().isTrigger = false;
                            o.layer = (int)PhysLayers.TERRAIN;
                            break;
                        case 3:
                            o.layer = (int)PhysLayers.TERRAIN;
                            var col = o.GetComponentInChildren<Collider2D>();
                            col.gameObject.AddComponent<PlatformEffector2D>().surfaceArc = 120;
                            col.isTrigger = false;
                            col.usedByEffector = true;
                            break;
                        case 4:
                            o.layer = Default;
                            foreach (var c in o.GetComponentsInChildren<Collider2D>())
                            {
                                c.isTrigger = false;
                                c.gameObject.layer = Default;
                            }
                            break;
                    }
                }
            ).WithOptions("None", "Hazard", "Solid", "Semi-Solid", "Barrier")),
        
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Fallthrough Time", "collider_fallthrough",
                (o, value) =>
                {
                    o.GetComponentInChildren<Collider2D>().gameObject
                        .AddComponent<Fallthrough>().fallthroughTime = value.GetValue();
                }
            ))
    ]));

    public static readonly List<ConfigType> BellPlat3 = GroupUtils.Merge(Colliders, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Signs", "show_signs",
                (o, value) =>
                {
                    for (var i = 0; i < 3; i++) if (!value.GetValue()) o.transform.GetChild(1).GetChild(i).gameObject.SetActive(false);
                }
            ).WithDefaultValue(true))
    ]);

    private static readonly ConfigType AlphaColour = ConfigurationManager.RegisterConfigType(
        new FloatConfigType("Colour A", "colour_alpha", (o, value) =>
        {
            var sr = o.GetComponent<SpriteRenderer>();
            var color = sr.color;
            color.a = value.GetValue();
            sr.color = color;
        }).WithDefaultValue(1));
    public static readonly List<ConfigType> ColouredShapes = GroupUtils.Merge(Colliders, [
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Colour", "sprite_colour", (o, value) =>
            {
                var col = value.GetValue();
                if (o.GetComponent<MiscFixers.PreviewState>()) col.a = Mathf.Max(col.a, 0.1f);
                o.GetComponent<SpriteRenderer>().color = col;
            }, true).WithDefaultValue(Color.white)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Has Physics", "coloured_shapes_has_physics", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.AddComponent<Rigidbody2D>().collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Gravity Scale (Physics)", "coloured_shapes_gravity_scale", (o, value) =>
            {
                var rb2d = o.GetComponent<Rigidbody2D>();
                if (!rb2d) return;
                rb2d.gravityScale = value.GetValue();
            }).WithPriority(2)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Mass (Physics)", "coloured_shapes_mass", (o, value) =>
            {
                var rb2d = o.GetComponent<Rigidbody2D>();
                if (!rb2d) return;
                rb2d.mass = value.GetValue();
            }).WithPriority(2)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Friction (Physics)", "coloured_shapes_friction", (o, value) =>
            {
                var rb2d = o.GetComponent<Rigidbody2D>();
                if (!rb2d) return;
                if (!rb2d.sharedMaterial) rb2d.sharedMaterial = new PhysicsMaterial2D();
                rb2d.sharedMaterial.friction = value.GetValue();
            }).WithPriority(2))
    ]);
    
    public static readonly List<ConfigType> StretchableColouredShapes = 
        GroupUtils.Merge(Stretchable, GroupUtils.Merge(ColouredShapes, []));
    
    public static readonly List<ConfigType> Line = GroupUtils.Merge(Colliders, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Point Set ID", "point_id", (o, value) =>
            {
                o.GetComponent<LineObject>().id = value.GetValue();
            }).WithDefaultValue("1").WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Visual Width", "line_width", (o, value) =>
            {
                o.GetComponent<LineObject>().width = value.GetValue();
            }).WithDefaultValue(0.2f)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Colour", "line_colour", (o, value) =>
            {
                o.GetComponent<LineObject>().LineColour = value.GetValue();
            }, true).WithDefaultValue(Color.white))
    ]);
    
    public static readonly List<ConfigType> Colourer = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "colourer_target", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().targetId = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Applied", "colourer_active", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().startApplied = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Colour RGB", "colourer_colour_set", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().Colour = value.GetValue();
            }, false).WithDefaultValue(Color.white)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour A", "colourer_alpha", (o, value) =>
            {
                var oc = o.GetComponent<ObjectColourer>();
                oc.useAlphaByDefault = true;
                oc.a = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Colour Particles", "colourer_particles", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().particles = value.GetValue();
            }).WithOptions("True", "False", "Only").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Tint Mode", "colourer_mode", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().mode = value.GetValue();
            }).WithOptions("Multiply", "Set", "Brighten").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Recursive", "colourer_recursive", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().recursive = value.GetValue();
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> HueShifter = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "huecolourer_target", (o, value) =>
            {
                o.GetComponent<HueShifter>().targetId = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Applied", "huecolourer_active", (o, value) =>
            {
                o.GetComponent<HueShifter>().startApplied = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Hue Shift", "huecolourer_shift", (o, value) =>
            {
                o.GetComponent<HueShifter>().setHue = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Saturation", "huecolourer_saturation", (o, value) =>
            {
                o.GetComponent<HueShifter>().setSat = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Brightness", "huecolourer_brightness", (o, value) =>
            {
                o.GetComponent<HueShifter>().setBri = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Contrast", "huecolourer_contrast", (o, value) =>
            {
                o.GetComponent<HueShifter>().setCon = value.GetValue();
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Recursive", "huecolourer_recursive", (o, value) =>
            {
                o.GetComponent<HueShifter>().recursive = value.GetValue();
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> ColourerHsv = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new IdConfigType("Object ID", "hsvcolourer_target", (o, value) =>
            {
                o.GetComponent<ObjectColourerHsv>().targetId = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Applied", "hsvcolourer_active", (o, value) =>
            {
                o.GetComponent<ObjectColourerHsv>().startApplied = value.GetValue();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("HSV Shift", "hsvcolourer_shift", (o, value) =>
            {
                o.GetComponent<ObjectColourerHsv>().Colour = value.GetValue();
            }, false).WithDefaultValue(Color.black)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Colour Particles", "hsvcolourer_particles", (o, value) =>
            {
                o.GetComponent<ObjectColourerHsv>().particles = value.GetValue();
            }).WithOptions("True", "False", "Only").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Recursive", "hsvcolourer_recursive", (o, value) =>
            {
                o.GetComponent<ObjectColourerHsv>().recursive = value.GetValue();
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Gravity = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Gravity Scale", "gravity_scale",
            (o, value) =>
            {
                o.AddComponent<GravityLock>().level = value.GetValue();
            }
        ))
    ]);

    public class GravityLock : MonoBehaviour
    {
        public float level;
        public Rigidbody2D rb2d;

        private void Start()
        {
            rb2d = gameObject.GetComponentInChildren<Rigidbody2D>(true);
            if (!rb2d) rb2d = gameObject.AddComponent<Rigidbody2D>();
        }

        private void Update()
        {
            rb2d.gravityScale = level;
            rb2d.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    public static readonly List<ConfigType> TriggerActivator = GroupUtils.Merge(Gravity, [
        ConfigurationManager.RegisterConfigType(new IntConfigType("Trigger Layer", "activator_layer",
            (o, value) =>
            {
                o.GetComponent<MiscFixers.TriggerActivator>().layer = value.GetValue();
            }
        ))
    ]);

    public static readonly List<ConfigType> Kratt = GroupUtils.Merge(TriggerActivator, [
        ConfigurationManager.RegisterConfigType(new BoolConfigType("Interactable", "kratt_interactable",
            (o, value) =>
            {
                if (value.GetValue()) return;
                o.transform.Find("Hero Detector").gameObject.SetActive(false);
            }
        ).WithDefaultValue(false))
    ]);
    
    public static readonly List<ConfigType> CoralSpike = GroupUtils.Merge(PersistentBreakable, 
        GroupUtils.Merge(TriggerActivator, []));

    public static readonly List<ConfigType> FakePerformance = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Range Multiplier", "perform_range",
                (o, value) =>
                {
                    o.GetComponent<FakePerformanceRegion>().rangeMult = value.GetValue();
                }
            ).WithDefaultValue(1))
    ]);

    public static readonly List<ConfigType> PlayerDataSetter = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new StringConfigType("Data ID", "pd_id",
                (o, value) =>
                {
                    o.GetComponent<PlayerDataSetter>().dataName = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Set/Compare Value", "pd_value",
                (o, value) =>
                {
                    o.GetComponent<PlayerDataSetter>().value = value.GetValue();
                }
            ))
    ]);

    public static readonly List<ConfigType> Fleas = GroupUtils.Merge(Decorations, [
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Fly Away", "flea_flee",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    var leave = o.LocateMyFSM("Call Out").GetState("Leave Antic");
                    leave.transitions = [];
                    ((Tk2dPlayAnimationWithEvents)leave.actions[2]).clipName = "RescueToFly";
                }
            ).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Benches = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(new BoolConfigType("Save Respawn", "bench_spawn",
            (o, value) =>
            {
                if (value.GetValue()) return;
                var fsm = o.GetComponentsInChildren<PlayMakerFSM>().First(fsm => fsm.FsmName == "Bench Control");
                var burst = fsm.GetState("Rest Burst");
                burst.DisableAction(9);
                burst.DisableAction(10);
                burst.DisableAction(11);
                fsm.FsmVariables.FindFsmBool("Set Respawn").value = false;
            }
        ).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(new Vector3ConfigType("Sit Offset", "bench_offset",
            (o, value) =>
            {
                var pos = o.GetComponentsInChildren<PlayMakerFSM>()
                    .First(fsm => fsm.FsmName == "Bench Control").FsmVariables.FindFsmVector3("Adjust Vector");
                pos.Value += value.GetValue();
            }
        ).WithDefaultValue(Vector3.zero))
    ]);

    public static readonly List<ConfigType> FullBellBench = GroupUtils.Merge(Benches, [
        ConfigurationManager.RegisterConfigType(new IntConfigType("Cost", "bell_bench_cost", 
                (o, value) =>
                {
                    var costRef = ScriptableObject.CreateInstance<CostReference>();
                    costRef.value = value.GetValue();
                    
                    o.transform.GetChild(14).gameObject.LocateMyFSM("Unlock Behaviour")
                        .FsmVariables.FindFsmObject("Cost Reference").Value = costRef;
                }
            ).WithDefaultValue(30))
    ]);

    public static readonly List<ConfigType> WalkTarget = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Speed Override", "walk_speed", 
                (o, value) =>
                {
                    o.GetComponent<WalkTarget>().speed = Mathf.Abs(value.GetValue());
                }
            ).WithPriority(1)),
        ConfigurationManager.RegisterConfigType(new ChoiceConfigType("Mode", "walk_anim", 
                (o, value) =>
                {
                    var wt = o.GetComponent<WalkTarget>();
                    wt.anim = value.GetStringValue();

                    wt.speed = value.GetValue() switch
                    {
                        1 => 8.5f,
                        2 => 20,
                        _ => 6
                    };
                }
            ).WithDefaultValue(0).WithOptions("Walk", "Run", "Sprint"))
    ]);

    public static readonly List<ConfigType> BellBench = GroupUtils.Merge(Benches, [
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Range", "bench_range", 
                (o, value) => 
                {
                    o.transform.GetChild(1).SetScaleX(o.transform.GetChild(1).GetScaleX() * value.GetValue()); 
                    o.transform.GetChild(2).SetScaleX(o.transform.GetChild(2).GetScaleX() * value.GetValue()); 
                    o.transform.GetChild(3).SetScaleX(o.transform.GetChild(3).GetScaleX() * value.GetValue()); 
                    o.transform.GetChild(4).SetScaleX(o.transform.GetChild(4).GetScaleX() * value.GetValue());
                    var bc = o.GetComponent<BoxCollider2D>();
                    bc.size = bc.size.Where(x: bc.size.x * value.GetValue()); 
                }
            ))
    ]);

    public static readonly List<ConfigType> ObjectSpinner = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "spinner_target", 
                (o, value) => 
                {
                    o.GetComponent<ObjectSpinner>().targetId = value.GetValue(); 
                }
            )),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Rotation Speed", "spinner_speed", 
                (o, value) =>
                {
                    o.GetComponent<ObjectSpinner>().speed = value.GetValue();
                }
            ).WithDefaultValue(100))
    ]);

    public static readonly List<ConfigType> FsmHook = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "fsm_hook_target", 
                (o, value) => 
                {
                    o.GetComponent<FsmHook>().targetId = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(
                new IntConfigType("Index", "fsm_hook_index", (o, value) =>
                {
                    o.GetComponent<FsmHook>().index = value.GetValue();
                }).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new StringConfigType("FSM Name", "fsm_hook_name", 
                (o, value) => 
                {
                    o.GetComponent<FsmHook>().fsmName = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new StringConfigType("Target State", "fsm_hook_state", 
                (o, value) => 
                {
                    o.GetComponent<FsmHook>().stateName = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new ChoiceConfigType("Detection Mode", "fsm_hook_target_mode", 
                (o, value) => 
                {
                    o.GetComponent<FsmHook>().inject = value.GetValue() == 1;
                }
            ).WithOptions("Observe", "Inject").WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new StringConfigType("FsmMaster Edits", "fsm_hook_json_edits", 
                (o, value) =>
                {
                    o.GetComponent<FsmHook>().fsmMasterData = value.GetValue();
                }
            ))
    ]);

    public static readonly List<ConfigType> EnemyManager = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "enemy_manager_target", 
                (o, value) => 
                {
                    o.GetComponent<EnemyManager>().targetId = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(
                new IntConfigType("Index", "enemy_manager_index", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().index = value.GetValue();
                }).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(
                new ChoiceConfigType("Corpse Mode", "enemy_manager_corpse_mode", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().corpseMode = value.GetValue();
                }).WithOptions("Normal", "BounceAway", "FallThrough", "None", "Custom")),
            ConfigurationManager.RegisterConfigType(
                new StringConfigType("Custom Corpse Prefab", "enemy_manager_custom_corpse", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().overrideCorpse = value.GetValue();
                })),
            ConfigurationManager.RegisterConfigType(
                new BoolConfigType("Override Blood Colour", "enemy_manager_override_blood", (o, value) =>
                {
                    if (!value.GetValue()) return;
                    o.GetComponent<EnemyManager>().overrideBlood = true;
                }).WithDefaultValue(false)),
            ConfigurationManager.RegisterConfigType(
                new ColourConfigType("Blood Colour", "enemy_manager_blood", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().bloodColour = value.GetValue();
                }, true).WithDefaultValue(Color.white)),
            ConfigurationManager.RegisterConfigType(
                new BoolConfigType("Override Hit Colour", "enemy_manager_override_hit", (o, value) =>
                {
                    if (!value.GetValue()) return;
                    o.GetComponent<EnemyManager>().overrideHit = true;
                }).WithDefaultValue(false)),
            ConfigurationManager.RegisterConfigType(
                new ColourConfigType("Hit Flash Colour", "enemy_manager_hit", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().hitColour = value.GetValue();
                }, false).WithDefaultValue(Color.white)),
            ConfigurationManager.RegisterConfigType(
                new StringConfigType("Hit Effects", "enemy_manager_hit_effects", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().hitEffectsProfile = value.GetValue();
                })),
            ConfigurationManager.RegisterConfigType(
                new StringConfigType("Death Effects", "enemy_manager_death_effects", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().deathEffectsProfile = value.GetValue();
                })),
            ConfigurationManager.RegisterConfigType(
                new StringConfigType("Journal Record", "enemy_manager_journal_record", (o, value) =>
                {
                    o.GetComponent<EnemyManager>().overrideJournalRecord = value.GetValue();
                }))
    ]);

    public static readonly List<ConfigType> ComponentHook = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "component_hook_target", 
                (o, value) => 
                {
                    o.GetComponent<ComponentHook>().id = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new StringConfigType("Component Name", "component_hook_name", 
                (o, value) => 
                {
                    o.GetComponent<ComponentHook>().componentName = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Recursive", "component_hook_recursive", 
                (o, value) => 
                {
                    o.GetComponent<ComponentHook>().recursive = value.GetValue();
                }
            ).WithDefaultValue(true)),
            ConfigurationManager.RegisterConfigType(new ChoiceConfigType("Mode", "component_hook_mode", 
                (o, value) =>
                {
                    o.GetComponent<ComponentHook>().mode = value.GetValue();
                }
            ).WithOptions("Destroy", "Disable", "Enable", "None").WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new StringConfigType("Field Name", "component_hook_field", 
                (o, value) => 
                {
                    o.GetComponent<ComponentHook>().fieldName = value.GetValue();
                }
            ))
    ]);

    public static readonly List<ConfigType> ObjectAnchor = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "anchor_target", 
                (o, value) => 
                {
                    o.GetComponent<ObjectAnchor>().targetId = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new IdConfigType("Parent ID (Optional)", "anchor_parent", 
                (o, value) => 
                {
                    o.GetComponent<ObjectAnchor>().parentId = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Path Distance", "anchor_dist", 
                (o, value) => 
                {
                    o.GetComponent<ObjectAnchor>().trackDistance = value.GetValue();
                }
            ).WithDefaultValue(10)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Start Distance", "anchor_start_dist", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().startOffset = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Move Speed", "anchor_speed", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().speed = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Path Rotation", "anchor_rot", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().startRotation = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Path Rotation over Time", "anchor_rot_speed", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().rotationSpeed = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Smoothing", "anchor_smoothing", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().smoothing = value.GetValue();
                }
            ).WithDefaultValue(0.5f)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Pause Time", "anchor_pause_time", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().pauseTime = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Stick Player", "anchor_stick", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().stickPlayer = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Start Moving", "anchor_moving", 
                (o, value) =>
                {
                    o.GetComponent<ObjectAnchor>().moving = value.GetValue();
                }
            ).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> ObjectMover = GroupUtils.Merge(Generic, [
            ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "mover_target", 
                (o, value) => 
                {
                    o.GetComponent<ObjectMover>().targetId = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new Vector2ConfigType("Offset", "mover_offset", 
                (o, value) =>
                {
                    var om = o.GetComponent<ObjectMover>();
                    var val = value.GetValue();
                    om.xOffset = val.x;
                    om.yOffset = val.y;
                }
            ).WithDefaultValue(Vector2.zero)),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Rotation", "mover_rot", 
                (o, value) => 
                {
                    o.GetComponent<ObjectMover>().rotation = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Clear Velocity", "mover_clear_vel", 
                (o, value) => 
                {
                    o.GetComponent<ObjectMover>().clearVelocity = value.GetValue();
                }
            ).WithDefaultValue(true)),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Move X", "mover_do_x", 
                (o, value) => 
                {
                    o.GetComponent<ObjectMover>().moveX = value.GetValue();
                }
            ).WithDefaultValue(true)),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Move Y", "mover_do_y", 
                (o, value) => 
                {
                    o.GetComponent<ObjectMover>().moveY = value.GetValue();
                }
            ).WithDefaultValue(true)),
            ConfigurationManager.RegisterConfigType(new ChoiceConfigType("Position Source", "mover_mode", 
                (o, value) => 
                {
                    o.GetComponent<ObjectMover>().moveMode = value.GetValue();
                }
            ).WithOptions("Mover", "Self", "Player", "Absolute").WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new IdConfigType("Position Source ID", "mover_mode_2", 
                (o, value) =>
                {
                    o.GetComponent<ObjectMover>().moveTarget = value.GetValue();
                }
            ).WithPriority(1))
    ]);

    public static readonly List<ConfigType> ObjectShaker = [
            ConfigurationManager.RegisterConfigType(new IdConfigType("Object ID", "shaker_target", 
                (o, value) => 
                {
                    o.GetComponent<ObjectShaker>().path = value.GetValue();
                }
            )),
            ConfigurationManager.RegisterConfigType(new Vector3ConfigType("Jitter Min", "jitter_min", 
                (o, value) =>
                {
                    o.GetComponent<ObjectShaker>().amountMin = value.GetValue();
                }
            ).WithDefaultValue(Vector3.zero)),
            ConfigurationManager.RegisterConfigType(new Vector3ConfigType("Jitter Max", "jitter_max", 
                (o, value) =>
                {
                    o.GetComponent<ObjectShaker>().amountMax = value.GetValue();
                }
            ).WithDefaultValue(new Vector2(0.1f, 0.1f))),
            ConfigurationManager.RegisterConfigType(new FloatConfigType("Frequency", "jitter_frequency", 
                (o, value) => 
                {
                    o.GetComponent<ObjectShaker>().frequency = value.GetValue();
                }
            ).WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(new BoolConfigType("Start Active", "jitter_active", 
                (o, value) => 
                {
                    o.GetComponent<ObjectShaker>().startActive = value.GetValue();
                }
            ).WithDefaultValue(true))
    ];

    private static readonly ConfigType Invincible =
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Invincible", "invulnerable",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    o.AddComponent<EnemyInvulnerabilityMarker>();
                }));

    public static readonly List<ConfigType> SimpleEnemies = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Shell Shard Drops", "shell_shard",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).SetShellShards(value.GetValue()); })),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Small Rosary Drops", "small_money",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).SetGeoSmall(value.GetValue()); })),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Medium Rosary Drops", "med_money",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).SetGeoMedium(value.GetValue()); })),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Large Rosary Drops", "large_money",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).SetGeoLarge(value.GetValue()); })),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Pale Rosary Drops", "pale_money",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).SetGeoLargeSmooth(value.GetValue()); })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Fling Drops", "fling_money",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).megaFlingGeo = value.GetValue(); })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Give Silk", "give_silk",
                (o, value) => { o.GetComponentInChildren<HealthManager>(true).doNotGiveSilk = !value.GetValue(); })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Pogoable", "enemy_can_pogo",
                (o, value) => {
                    if (!value.GetValue())
                    {
                        foreach (var t in o.GetComponentsInChildren<Transform>(true)) 
                            t.gameObject.AddComponent<NonBouncer>();
                    } })),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Recoil Speed", "enemy_recoil_speed",
                (o, value) =>
                {
                    var rc = o.GetComponent<Recoil>();
                    if (!rc) return;
                    rc.SetRecoilSpeed(value.GetValue());
                })),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Increment Journal", "enemy_increment_journal",
                (o, value) => {
                {
                    if (!value.GetValue()) o.AddComponent<JournalKillDisablerMarker>();
                } })),
        Invincible
    ]);

    public static readonly List<ConfigType> Garpid = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Loop", "garpid_loop",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Dormant").AddAction(() => fsm.SendEvent("ALERT"));
                }).WithDefaultValue(true)),
        Invincible
    ]);

    public static readonly List<ConfigType> NonPersistentEnemies = GroupUtils.Merge(SimpleEnemies, [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Health", "enemy_hp",
                (o, value) =>
                {
                    o.GetComponentInChildren<HealthManager>(true).hp = value.GetValue();
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Enable Health Scaling", "enemy_hp_scale",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.AddComponent<EnemyFixers.DisableHealthScaling>();
                }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Enemies = GroupUtils.Merge(NonPersistentEnemies, [
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Dead", "enemy_stay_dead", 
            (o, item) => {
                item.OnSetSaveState += b =>
                {
                    o.GetComponent<HealthManager>().isDead = b;
                    if (b) item.SetValueOverride(true);
                };
                item.OnGetSaveState += (out b) => { b = o.GetComponent<HealthManager>().isDead; };
            }))
    ]);

    public static readonly List<ConfigType> Lilypad = GroupUtils.Merge(NonPersistentEnemies, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Is Trap", "nuphar_mode", (o, value) =>
            {
                var val = value.GetValue();
                o.LocateMyFSM("Control").FsmVariables.FindFsmBool("Is Enemy").value = 
                    val == 0 || (val == 2 && Random.value > 0.5f);
            }).WithOptions("True", "False", "Random").WithDefaultValue(2))
    ]);

    public static readonly List<ConfigType> Squirrm = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Hide Range", "squirm_hide_range", (o, value) =>
            {
                o.GetComponent<EnemyFixers.Squirrm>().hideRange.radius = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Needolin Range", "squirm_needolin_range", (o, value) =>
            {
                o.GetComponent<EnemyFixers.Squirrm>().musicRange.radius = value.GetValue();
            }).WithDefaultValue(5))
    ]);

    public static readonly List<ConfigType> Yumama = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Yumas on Death", "yumama_spawn_yumas", (o, value) =>
            {
                if (!value.GetValue())
                {
                    var ede = o.GetComponent<EnemyDeathEffects>();
                    ede.PreInstantiate();
                    Object.Destroy(ede.GetInstantiatedCorpse(AttackTypes.Generic).transform.GetChild(0).gameObject);
                }
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Blueblood = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Boss Type", "blueblood_type", (o, value) =>
            {
                if (value.GetValue() == 1) return;
                var bb = o.GetComponent<EnemyFixers.Blueblood>();
                if (!bb) return;
                var fsm = bb.fsm;
                if (fsm) fsm.FsmVariables.FindFsmBool("At Bay Town").Value = true;
            }).WithOptions("First", "Second").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> CustomEnemy = GroupUtils.Merge(Enemies, 
        GroupUtils.Merge(Stretchable, GroupUtils.Merge(Gravity, [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Contact Damage", "custom_enemy_contact_dmg", (o, value) =>
            {
                o.GetComponent<DamageHero>().damageDealt = value.GetValue();
            }).WithDefaultValue(1))
    ])));

    public static readonly List<ConfigType> Hornfly = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Hop Distance (L/R)", "hornfly_hop_range", (o, value) =>
            {
                o.GetComponent<EnemyFixers.Hornfly>().hopDistance = value.GetValue();
            }).WithDefaultValue(new Vector2(4, 4)))
    ]);

    public static readonly List<ConfigType> FlyIn = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Spawn Mode", "spawn_telegraph_flyin", (o, value) =>
            {
                if (value.GetValue() == 1)
                {
                    o.GetComponent<EnemyFixers.FlyIn>().SetFlyIn();
                }
            }).WithOptions("None", "Fly In").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> Cogworker = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "cogworker_mode", (o, value) =>
            {
                switch (value.GetValue())
                {
                    case 1:
                        o.GetComponent<EnemyFixers.FlyIn>().SetFlyIn();
                        break;
                    case 2:
                        o.GetComponent<tk2dSpriteAnimator>().defaultClipId = 1;
                        break;
                }
            }).WithOptions("Battler", "FlyIn", "Worker").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Alert Radius", "cogworker_alert_radius", (o, value) =>
            {
                o.transform.Find("Alert Range").GetComponent<CircleCollider2D>().radius = value.GetValue();
            }).WithDefaultValue(5))
    ]);

    public static readonly List<ConfigType> Freshfly = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Spawn Mode", "spawn_telegraph_freshfly", (o, value) =>
            {
                if (value.GetValue() == 0) return;
                o.GetComponent<EnemyFixers.Freshfly>().mode = value.GetValue();
            }).WithOptions("Normal", "Fly In", "Egg").WithPriority(-1))
    ]);
    
    public static readonly List<ConfigType> Aknids = GroupUtils.Merge(Enemies,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Emit Acid", "aknids_acid", (o, value) =>
            {
                if (!value.GetValue())
                {
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Break")?.DisableAction(0);
                    fsm.GetState("Shake")?.DisableAction(3);
                }
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Karaka = GroupUtils.Merge(Enemies,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Idle", "karaka_idle", (o, value) =>
            {
                if (value.GetValue())
                {
                    o.GetComponent<EnemyFixers.Karaka>().stayIdle = true;
                }
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Aknid = GroupUtils.Merge(Enemies,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Spit Attack", "aknid_cut_attack", (o, value) =>
            {
                if (value.GetValue())
                {
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Choice").DisableAction(0);
                }
            }).WithDefaultValue(false))
    ]);
    
    public static readonly List<ConfigType> AknidMother = GroupUtils.Merge(Aknids,
    [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Spawn Children", "aknid_mother_child", (o, value) =>
            {
                if (!value.GetValue())
                {
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Hatchling").DisableAction(1);

                    var ede = o.GetComponent<EnemyDeathEffects>();
                    ede.PreInstantiate();
                    ede.GetInstantiatedCorpse(AttackTypes.Generic).transform.GetChild(0)
                        .gameObject.LocateMyFSM("Control").GetState("State 1").DisableAction(1);
                }
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Custom Sounds", "aknid_mother_sound", (o, value) =>
            {
                if (value.GetValue()) o.GetComponent<EnemyFixers.AknidMother>().active = true;
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Furm = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Silver Chance", "furm_silver", (o, value) =>
            {
                var silver = o.LocateMyFSM("Control").GetState("Silver?");
                silver.DisableAction(1);
                var eve = (SendRandomEventV4)silver.actions[2];
                eve.enabled = true;
                var val = Mathf.Clamp(value.GetValue(), 0, 1);
                eve.weights[0] = 1 - val;
                eve.weights[1] = val;
            }).WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> WingedFurm = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Target Offset", "winged_furm_offset", (o, value) =>
            {
                o.LocateMyFSM("Tween").FsmVariables.FindFsmVector3("Move Pos").Value = 
                    o.transform.position + (Vector3)value.GetValue();
            }).WithDefaultValue(new Vector2(0, 5)).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> YPatroller = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Target Y Offset", "patroller_y", (o, value) =>
            {
                o.GetComponent<EnemyFixers.PatrollerFix>().yOffset = value.GetValue();
            }).WithDefaultValue(0).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Patroller = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Target Offset", "patroller_offset", (o, value) =>
            {
                var pf = o.GetComponent<EnemyFixers.PatrollerFix>();
                var val = value.GetValue();
                pf.xOffset = val.x;
                pf.yOffset = val.y;
            }).WithDefaultValue(new Vector2(5, 0)).WithPriority(-1))
    ]);
    
    public static readonly List<ConfigType> HugeFlea = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Count as Flea", "huge_flea_count",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.LocateMyFSM("Control").GetState("Stun").DisableAction(0);
                }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Gromling = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Constant Ambush", "gromling_constant",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Ambush Ready").AddAction(() => fsm.SendEvent("AMBUSH"));
                }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Hide Time", "gromling_hide",
                (o, value) =>
                {
                    var fsm = o.LocateMyFSM("Control");
                    var val = value.GetValue();
                    var wr = (WaitRandom)fsm.GetState("Dig Away Pause").actions[0];
                    wr.timeMin = val;
                    wr.timeMax = val;
                }).WithDefaultValue(1))
    ]);
    
    public static readonly List<ConfigType> Grom = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Heal", "grom_heal",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Reparent").DisableAction(2);
                }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Dust Offset", "grom_offset",
                (o, value) =>
                {
                    if (value.GetValue() == 0) return;
                    var i1 = o.transform.Find("Antic Rocks");
                    i1.SetLocalPositionY(i1.localPosition.y + value.GetValue());
                    var i2 = o.transform.Find("Antic Dust");
                    i2.SetLocalPositionY(i2.localPosition.y + value.GetValue());
                }).WithDefaultValue(0))
    ]);
    
    public static readonly List<ConfigType> Slowdown = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Death Slowdown", "boss_slowdown",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.GetOrAddComponent<EnemyFixers.DisableDeathSlowdown>();
                    var ede = o.GetComponentInChildren<EnemyDeathEffects>(true);
                    if (ede)
                    {
                        ede.PreInstantiate();
                        var corpse = ede.GetInstantiatedCorpse(AttackTypes.Generic);
                        if (corpse) corpse.GetOrAddComponent<EnemyFixers.DisableDeathSlowdown>();
                    }
                }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Bosses = GroupUtils.Merge(Slowdown, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Show Boss Title", "boss_title",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.GetOrAddComponent<EnemyFixers.DisableBossTitle>();
                }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> FourthChorus = GroupUtils.Merge(Bosses, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Spawn Platforms", "boss_plats",
                (o, value) =>
                {
                    o.GetComponent<EnemyFixers.FourthChorus>().doPlats = value.GetValue();
                }).WithDefaultValue(true))
    ]);

    private static readonly ConfigType DamagesEnemies = ConfigurationManager.RegisterConfigType(
        new BoolConfigType("Damages Enemies", "damages_enemies",
            (o, value) =>
            {
                if (value.GetValue()) return;
                o.RemoveComponentsInChildren<DamageEnemies>();
            })
    );

    public static readonly List<ConfigType> EnemyDamager = GroupUtils.Merge(Generic, [
        DamagesEnemies
    ]);

    public static readonly List<ConfigType> Damager = GroupUtils.Merge(EnemyDamager, [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Damage Amount", "damager_amount", (o, value) =>
            {
                foreach (var c in o.GetComponentsInChildren<DamageHero>(true))
                    c.SetDamageAmount(value.GetValue());
            }))
    ]);

    public static readonly List<ConfigType> GarmondBoss = GroupUtils.Merge(Slowdown, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Lethal Damage", "garmond_lethal",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    foreach (var comp in o.GetComponentsInChildren<DamageHero>(true))
                        comp.damagePropertyFlags &= ~DamagePropertyFlags.NonLethal;
                }).WithDefaultValue(true)),
        DamagesEnemies
    ]);

    public static readonly List<ConfigType> ShakraBoss = GroupUtils.Merge(Slowdown, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Lethal Damage", "shakra_lethal",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    var fsm = o.LocateMyFSM("Attack Enemies");
                    var proj = fsm.FsmVariables.FindFsmGameObject("Projectile");
                    fsm.GetState("Throw 2").AddAction(() => 
                        proj.Value.GetComponentInChildren<DamageHero>(true)
                            .damagePropertyFlags &= ~DamagePropertyFlags.NonLethal, 4);
                    foreach (var comp in o.GetComponentsInChildren<DamageHero>(true))
                        comp.damagePropertyFlags &= ~DamagePropertyFlags.NonLethal;
                }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> LeafRoller = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Hidden", "hidden_leaf_roller",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    var anim = o.GetComponent<tk2dSpriteAnimator>();
                    anim.defaultClipId = anim.GetClipIdByName("Hidden");
                }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> CameraShaker = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shake Type", "camera_shake_type",
                (o, value) =>
                {
                    o.GetComponent<CameraShaker>().shakeType = value.GetValue();
                }).WithOptions("Tiny", "Small", "Medium", "Large").WithDefaultValue(2)
        )
    ]);

    public static readonly List<ConfigType> SavageBeastfly = GroupUtils.Merge(Bosses, [
        DamagesEnemies,
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Start Phase", "beastfly_phase",
                (o, value) =>
                {
                    var val = value.GetValue();
                    if (val == 0) return;
                    
                    var setHp = o.LocateMyFSM("Control").GetState("Set HP");
                    setHp.DisableAction(1);
                    if (val == 2) setHp.DisableAction(3);
                }).WithOptions("Phase 1", "Phase 2", "Phase 3").WithDefaultValue(0).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> MossMother = GroupUtils.Merge(Bosses, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Follow Player", "moss_mother_align",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.LocateMyFSM("Control").GetState("Idle").DisableAction(0);
                }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> LastJudge = GroupUtils.Merge(Bosses, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Start Phase", "lj_phase",
                (o, value) =>
                {
                    var val = value.GetValue();
                    if (val == 0) return;
                    var fsm = o.LocateMyFSM("Control");
                    var init = fsm.GetState("Init");
                    init.DisableAction(12);
                    init.DisableAction(13);
                    fsm.FsmVariables.FindFsmInt("HP P2").Value = int.MaxValue;
                    if (val == 2) fsm.FsmVariables.FindFsmInt("HP P3").Value = int.MaxValue;
                }).WithOptions("Phase 1", "Phase 2", "Phase 3").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> LastClaw = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Throw Attack", "lc_throw",
                (o, value) =>
                {
                    if (!value.GetValue()) return;
                    var choice = o.LocateMyFSM("Control").GetState("Attack Choice");
                    choice.actions[4].enabled = true;
                }).WithDefaultValue(false))
    ]);

    static ConfigGroup()
    {
        typeof(HealthManager).Hook(nameof(HealthManager.IsBlockingByDirection),
            (Func<HealthManager, int, AttackTypes, SpecialTypes, bool> orig, HealthManager self, int cardinalDirection,
                    AttackTypes attackType, SpecialTypes specialType) =>
                self.GetComponentInParent<EnemyInvulnerabilityMarker>() ||
                orig(self, cardinalDirection,
                    attackType, specialType));

        _ = new Hook(typeof(HealthManager).GetProperty(nameof(HealthManager.IsInvincible))!.GetGetMethod(),
            (Func<HealthManager, bool> orig, HealthManager self) => 
                self.GetComponentInParent<EnemyInvulnerabilityMarker>() || orig(self));

        _ = new Hook(typeof(HealthManager).GetProperty(nameof(HealthManager.WillAwardJournalKill))!.GetGetMethod(),
            (Func<HealthManager, bool> orig, HealthManager self) => 
                !self.GetComponentInParent<JournalKillDisablerMarker>() && orig(self));
    }

    public class EnemyInvulnerabilityMarker : MonoBehaviour;
    public class JournalKillDisablerMarker : MonoBehaviour;

    public static readonly List<ConfigType> Wakeable = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Awake", "mossgrub_walk", (o, value) =>
            {
                var wakeable = o.GetComponent<EnemyFixers.Wakeable>();
                if (value.GetValue()) wakeable.DoWake();
                else wakeable.DoUnwake();
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> WakeableBosses = GroupUtils.Merge(Wakeable,  GroupUtils.Merge(Bosses, []));
    
    public static readonly List<ConfigType> Moorwing = GroupUtils.Merge(Bosses, [DamagesEnemies]);
    
    public static readonly List<ConfigType> Boran = GroupUtils.Merge(Wakeable, [DamagesEnemies]);

    public static readonly List<ConfigType> Velocity = GroupUtils.Merge(Gravity, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Velocity", "velocity_apply_x", (o, value) =>
            {
                o.GetOrAddComponent<VelocityApplier>().x = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Velocity", "velocity_apply_y", (o, value) =>
            {
                o.GetOrAddComponent<VelocityApplier>().y = value.GetValue();
            }).WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> ShakraRing = GroupUtils.Merge(Velocity, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Hit Player", "shakra_ring_hit_player", (o, value) =>
            {
                if (!value.GetValue()) return;
                var done = false;
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Fly").AddAction(() =>
                {
                    if (done) return;
                    done = true;
                    fsm.SendEvent("TARGET HERO");
                });
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Terrain Bounces", "shakra_ring_terrain_bounces", (o, value) =>
            {
                ((SetIntValue)o.LocateMyFSM("Control").GetState("Init").Actions[2]).intValue = value.GetValue();
            }).WithDefaultValue(1))
    ]);

    public static readonly List<ConfigType> ConchBullet = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Fire on Start", "conch_bullet_fire_on_start", (o, value) =>
                {
                    if (value.GetValue() == 0) return;
                    var fsm = o.LocateMyFSM("Control");
                    fsm.GetState("Init").AddAction(() => fsm.SendEvent(value.GetStringValue()));
            }).WithOptions("False", "DL", "DR", "UL", "UR")
            .WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> VelocityDamager = GroupUtils.Merge(Velocity, [DamagesEnemies]);
    
    public static readonly List<ConfigType> Bubble = GroupUtils.Merge(Gravity, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Pop Naturally", "bubble_pop", (o, value) =>
            {
                if (!value.GetValue()) o.LocateMyFSM("Control").GetState("Idle").DisableAction(1);
            }).WithDefaultValue(true))
    ]);
    
    public static readonly List<ConfigType> Watcher = GroupUtils.Merge(WakeableBosses, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Nook Y Offset", "watcher_nook_y", (o, value) =>
            {
                o.LocateMyFSM("Control").FsmVariables.FindFsmFloat("Cliff Y")
                    .value = o.transform.GetPositionY() + value.GetValue();
            }).WithDefaultValue(1000))
    ]);
    
    public static readonly List<ConfigType> Flintbeetle = GroupUtils.Merge(Wakeable, [
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Patrol Min/Max Offset", "flintbeetle_patrol_offset", (o, value) =>
            {
                var fsm = o.LocateMyFSM("Control");
                fsm.FsmVariables.FindFsmFloat("Range Min").Value = o.transform.GetPositionX() + value.GetValue().x;
                fsm.FsmVariables.FindFsmFloat("Range Max").Value = o.transform.GetPositionX() + value.GetValue().y;
            }).WithDefaultValue(new Vector2(-10, 10)))
    ]);

    public static readonly List<ConfigType> BurningBug = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Immolator", "burning_bug_explode", (o, value) =>
            {
                var fsm = o.LocateMyFSM("Control");
                if (value.GetValue())
                {
                    o.GetComponent<tk2dSpriteAnimator>().Play("Immolater Idle");
                    var hm = o.GetComponent<HealthManager>();
                    hm.hasSpecialDeath = true;
                    o.GetComponent<EnemyDeathEffects>().doNotSpawnCorpse = true;
                    fsm.GetState("State").AddAction(() => fsm.SendEvent("IMMOLATER"), 3);
                }
                else fsm.GetState("Patrol Wait").AddAction(() => fsm.SendEvent("WAKE"));
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> HideBody = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Invisible Body", "surgeon_no_body", (o, value) =>
            {
                if (value.GetValue() && !o.GetComponent<MiscFixers.PreviewState>()) 
                    o.GetComponent<tk2dSprite>().scale = Vector3.zero;
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> HorizontalTeleplane = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Dig Range", "surgeon_range", (o, value) =>
            {
                o.GetComponent<EnemyFixers.Teleplane>().width = value.GetValue();
            }).WithDefaultValue(5))
    ]);

    public static readonly List<ConfigType> Surgeon = GroupUtils.Merge(HideBody, GroupUtils.Merge(HorizontalTeleplane, []));

    public static readonly List<ConfigType> Clawmaiden = GroupUtils.Merge(HideBody, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Teleplane Width", "teleplane_width", (o, value) =>
            {
                o.GetComponent<EnemyFixers.Teleplane>().width = value.GetValue();
            }).WithDefaultValue(5)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Teleplane Height", "teleplane_height", (o, value) =>
            {
                o.GetComponent<EnemyFixers.Teleplane>().height = value.GetValue();
            }).WithDefaultValue(5))
    ]);

    public static readonly List<ConfigType> Jailer = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Captured Scene", "jailer_scene", (o, value) =>
            {
                o.GetOrAddComponent<EnemyFixers.CustomJailer>().targetScene = value.GetValue();
            }).WithDefaultValue("Slab_03").WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Captured Door ID", "jailer_door", (o, value) =>
            {
                o.GetOrAddComponent<EnemyFixers.CustomJailer>().targetDoor = value.GetValue();
            }).WithDefaultValue("door_slabCaged").WithPriority(-1))
    ]);

    public static readonly List<ConfigType> MemoryZone = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Memory Scene", "memory_scene", (o, value) =>
            {
                o.GetOrAddComponent<MiscFixers.MemoryZone>().sceneId = value.GetValue();
            }).WithDefaultValue("Belltown").WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Memory Door ID", "memory_door", (o, value) =>
            {
                o.GetOrAddComponent<MiscFixers.MemoryZone>().doorId = value.GetValue();
            }).WithDefaultValue("door1").WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Hoker = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Roam Around", "hoker_wander", (o, value) =>
            {
                if (value.GetValue()) return;
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Peaceful").DisableAction(0);
                fsm.GetState("Idle").DisableAction(0);
                fsm.GetState("Fire").DisableAction(5);
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Metronome = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Tick Time", "metronome_time", (o, value) =>
            {
                MiscFixers.SetMetronomeTime(o, value.GetValue());
            }).WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Delay", "metronome_delay", (o, value) =>
            {
                MiscFixers.SetMetronomeDelay(o, value.GetValue());
            }).WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> TextDisplay = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Text", "display_text", (o, value) =>
            {
                o.GetComponent<TextDisplay>().text = value.GetValue();
            }).WithDefaultValue("Sample Text").WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Vertical Alignment", "display_align_v", (o, value) =>
            {
                o.GetComponent<TextDisplay>().verticalAlignment = value.GetValue();
            }).WithOptions("Top", "Middle", "Bottom").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Horizontal Alignment", "display_align_h", (o, value) =>
            {
                o.GetComponent<TextDisplay>().horizontalAlignment = value.GetValue();
            }).WithOptions("Left", "Middle", "Right").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Textbox Y Offset", "display_y_offset", (o, value) =>
            {
                o.GetComponent<TextDisplay>().offsetY = value.GetValue();
            }).WithDefaultValue(0).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> TitleDisplay = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Header", "title_header", (o, value) =>
            {
                o.GetComponent<TitleDisplay>().header = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Body", "title_body", (o, value) =>
            {
                o.GetComponent<TitleDisplay>().body = value.GetValue();
            }).WithDefaultValue("Sample Text")),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Footer", "title_footer", (o, value) =>
            {
                o.GetComponent<TitleDisplay>().footer = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "title_type", (o, value) =>
            {
                o.GetComponent<TitleDisplay>().type = value.GetValue();
            }).WithOptions("Large", "Left", "Right").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> Choice = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Text", "choice_text", (o, value) =>
            {
                o.GetComponent<ChoiceDisplay>().text = value.GetValue();
            }).WithDefaultValue("Sample Text")),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Requirement", "choice_currency", (o, value) =>
            {
                var val = value.GetValue();
                var choice = o.GetComponent<ChoiceDisplay>();
                switch (val)
                {
                    case 0:
                        choice.cost = 0;
                        break;
                    case 3:
                        choice.useItem = true;
                        break;
                }
                choice.currencyType = val == 1 ? CurrencyType.Money : CurrencyType.Shard;
            }).WithOptions("None", "Rosaries", "Shell Shards", "Item").WithDefaultValue(0).WithPriority(1)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Required Amount", "choice_cost", (o, value) =>
            {
                o.GetComponent<ChoiceDisplay>().cost = value.GetValue();
            }).WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Item ID", "choice_item_id", (o, value) =>
            {
                o.GetComponent<ChoiceDisplay>().item = value.GetValue();
            }).WithDefaultValue("Simple Key")),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Consume Item", "choice_take_item", (o, value) =>
            {
                o.GetComponent<ChoiceDisplay>().takeItem = value.GetValue();
            }).WithDefaultValue(true))
    ]);

    public static readonly ConfigType PngUrl = ConfigurationManager.RegisterConfigType(
        new StringConfigType("PNG URL", "png_url",
            (o, value) => { o.GetComponentInChildren<PngObject>().url = value.GetValue(); }, (o, value, _) =>
            {
                var prev = o.GetOrAddComponent<PngPreview>();
                var point = (prev?.point).GetValueOrDefault(true);
                var pivot = (prev?.pivot).GetValueOrDefault(new Vector2(0.5f, 0.5f));
                var ppu = (prev?.ppu).GetValueOrDefault(100);
                var vcount = (prev?.vcount).GetValueOrDefault(1);
                var hcount = (prev?.hcount).GetValueOrDefault(1);
                CustomAssetManager.DoLoadSprite(value.GetValue(), point, ppu, hcount, vcount, pivot,
                    sprites =>
                    {
                        if (o)
                        {
                            var sr = o.GetComponent<SpriteRenderer>();
                            if (sr) sr.sprite = sprites[0];
                        }
                        EditorUI.RefreshItem();
                    });
            }).WithPriority(-1));

    public static readonly ConfigType Aa = ConfigurationManager.RegisterConfigType(
        new BoolConfigType("Anti Aliasing", "png_antialias",
                (o, value) => { o.GetComponentInChildren<PngObject>().point = !value.GetValue(); },
                (o, value, _) => { o.GetOrAddComponent<PngPreview>().point = !value.GetValue(); })
            .WithDefaultValue(true).WithPriority(-2));

    public static readonly List<ConfigType> Png = GroupUtils.Merge(Generic, [
        PngUrl,
        Aa,
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Pixels Per Unit", "png_ppu",
                    (o, value) => { o.GetComponentInChildren<PngObject>().ppu = value.GetValue(); },
                    (o, value, _) => { o.GetOrAddComponent<PngPreview>().ppu = value.GetValue(); })
                .WithDefaultValue(100)
                .WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Pivot", "png_pivot",
                    (o, value) => { o.GetComponentInChildren<PngObject>().pivot = value.GetValue(); },
                    (o, value, _) => { o.GetOrAddComponent<PngPreview>().pivot = value.GetValue(); })
                .WithDefaultValue(new Vector2(0.5f, 0.5f))
                .WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new DoubleIntConfigType("Frame Counts", "png_allframecount",
                    (o, value) =>
                    {
                        var p = o.GetComponentInChildren<PngObject>();
                        var val = value.GetValue();
                        p.vcount = val.Item1;
                        p.hcount = val.Item2;
                    },
                    (o, value, _) =>
                    {
                        var p = o.GetOrAddComponent<PngPreview>();
                        var val = value.GetValue();
                        p.vcount = val.Item1;
                        p.hcount = val.Item2;
                    })
                .WithDefaultValue((1, 1))
                .WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Empty Frame Count", "png_eframecount",
                    (o, value) => { o.GetComponentInChildren<PngObject>().dummy = value.GetValue(); })
                .WithDefaultValue(0)
                .WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Start Frame", "png_sframe",
                    (o, value) =>
                    {
                        o.GetComponentInChildren<PngObject>().frame = Math.Max(0, value.GetValue());
                    })
                .WithDefaultValue(0)
                .WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Frames per Second", "png_frametime",
                    (o, value) =>
                    {
                        var png = o.GetComponentInChildren<PngObject>();
                        if (value.GetValue() == 0) png.frameTime = 0;
                        else png.frameTime = 1 / Mathf.Max(0.01f, value.GetValue());
                    })
                .WithDefaultValue(10)
                .WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Reversed", "png_reversed",
                (o, value) =>
                {
                    o.GetComponentInChildren<PngObject>().reversed = value.GetValue();
                }).WithDefaultValue(false).WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Loop", "png_loop",
                (o, value) =>
                {
                    o.GetComponentInChildren<PngObject>().loop = value.GetValue();
                }).WithDefaultValue(true).WithPriority(-2)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Play on Start", "png_start_playing",
                (o, value) =>
                {
                    o.GetComponentInChildren<PngObject>().playing = value.GetValue();
                }).WithDefaultValue(true).WithPriority(-2))
    ]);

    public static readonly List<ConfigType> PhysicalPng = GroupUtils.Merge(Png,
        GroupUtils.Merge(StretchColourDecor, []));
    
    private static readonly int SwaySpeed = Shader.PropertyToID("_SwaySpeed");
    private static readonly int SwayAmount = Shader.PropertyToID("_SwayAmount");
    private static readonly int HeightOffset = Shader.PropertyToID("_HeightOffset");
    private static readonly int PushAmount = Shader.PropertyToID("_PushAmount");
    private static readonly int SwayMultiplier = Shader.PropertyToID("_SwayMultiplier");
    
    public static readonly List<ConfigType> Sway = GroupUtils.Merge(PhysicalPng,
        [
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Sway Speed", "sway_speed",
                        (o, value) =>
                        {
                            o.GetComponentInChildren<SpriteRenderer>().material.SetFloat(SwaySpeed, value.GetValue());
                        })
                    .WithDefaultValue(0.4f)),
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Sway Amount", "sway_amount",
                        (o, value) =>
                        {
                            o.GetComponentInChildren<SpriteRenderer>().material.SetFloat(SwayAmount, value.GetValue());
                        })
                    .WithDefaultValue(0.018f)),
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Sway Offset", "sway_offset",
                        (o, value) =>
                        {
                            o.GetComponentInChildren<SpriteRenderer>().material.SetFloat(HeightOffset, value.GetValue());
                        })
                    .WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Push Amount", "sway_push",
                        (o, value) =>
                        {
                            o.GetComponentInChildren<SpriteRenderer>().material.SetFloat(PushAmount, value.GetValue());
                        })
                    .WithDefaultValue(0)),
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Sway Multiplier", "sway_multiplier",
                        (o, value) =>
                        {
                            o.GetComponentInChildren<SpriteRenderer>().material.SetFloat(SwayMultiplier, value.GetValue());
                        })
                    .WithDefaultValue(1)),
            ConfigurationManager.RegisterConfigType(
                new BoolConfigType("Disable Sway on Contact", "sway_hitbox",
                        (o, value) =>
                        {
                            if (value.GetValue()) o.RemoveComponent<GrassBehaviour>();
                        })
                    .WithDefaultValue(true)),
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Collider Width", "sway_width",
                        (o, value) =>
                        {
                            var bc2d = o.GetComponent<BoxCollider2D>();
                            bc2d.size = new Vector2(value.GetValue(), bc2d.size.y);
                        })
                    .WithDefaultValue(1)),
            ConfigurationManager.RegisterConfigType(
                new FloatConfigType("Collider Height", "sway_height",
                        (o, value) =>
                        {
                            var bc2d = o.GetComponent<BoxCollider2D>();
                            bc2d.size = new Vector2(bc2d.size.x, value.GetValue());
                        })
                    .WithDefaultValue(1))
        ]);

    public static readonly List<ConfigType> FullPng = GroupUtils.Merge(PhysicalPng, 
        [
            ConfigurationManager.RegisterConfigType(
                new ChoiceConfigType("Shader Type", "png_glow",
                        (o, value) =>
                        {
                            o.GetComponentInChildren<PngObject>().glow = value.GetValue();
                        })
                    .WithOptions("Reflective", "Normal", "Haze")
                    .WithDefaultValue(1)
                    .WithPriority(-2))
        ]);

    public static readonly List<ConfigType> PngUI = GroupUtils.Merge(PhysicalPng, [
        RenderLayer,
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Offset", "ui_png_offset",
                (o, value) =>
                {
                    var uo = o.GetOrAddComponent<UIPngObject>();
                    var val = value.GetValue();
                    uo.xOffset = val.x;
                    uo.yOffset = val.y;
                }).WithDefaultValue(Vector2.zero).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shift With", "ui_png_anchor",
                (o, value) =>
                {
                    o.GetOrAddComponent<UIPngObject>().anchorTo = value.GetValue();
                }).WithOptions("None", "LastMask", "LastTool").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Hide with HUD", "ui_png_hide_with_hud",
                (o, value) =>
                {
                    o.GetOrAddComponent<UIPngObject>().ignoreHudOut = !value.GetValue();
                }).WithDefaultValue(true).WithPriority(-1))
    ]);

    private static readonly ConfigType WavUrl = ConfigurationManager.RegisterConfigType(
        new StringConfigType("WAV URL", "wav_url",
            (o, value) => { o.GetComponentInChildren<WavObject>().url = value.GetValue(); }).WithPriority(-1));
    
    public static readonly List<ConfigType> Wav = GroupUtils.Merge(Generic, [
        WavUrl,
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Volume", "wav_volume",
                (o, value) => { o.GetComponent<WavObject>().Volume = value.GetValue(); })
                .WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Pitch", "wav_pitch",
                (o, value) => { o.GetComponent<WavObject>().pitch = value.GetValue(); })
                .WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Sound Type", "wav_mode",
                (o, value) => { o.GetComponent<WavObject>().globalSound = value.GetValue() == 1; })
                .WithOptions("Local", "Global").WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Volume Type", "wav_volume_mode",
                (o, value) => { o.GetComponent<WavObject>().soundType = value.GetValue(); })
                .WithOptions("Master", "Music", "Sound").WithDefaultValue(0)
                .WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Loop Sound", "wav_loop",
                (o, value) => { o.GetComponent<WavObject>().loop = value.GetValue(); })
                .WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Sync ID", "wav_sync_id",
                (o, value) => { o.GetComponent<WavObject>().syncId = value.GetValue(); }))
    ]);

    public static readonly List<ConfigType> Mp4 = GroupUtils.Merge(Decorations, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("MP4 URL", "mp4_url",
                (o, value) => { o.GetOrAddComponent<Mp4Object>().url = value.GetValue(); }, (o, value, context) =>
                {
                    var player = o.GetOrAddComponent<VideoPlayer>();
                    if (player.playbackSpeed > 0) player.playbackSpeed = 0;
                    CustomAssetManager.DoLoadVideo(player,
                        context == ConfigurationManager.PreviewContext.Cursor ? null : o.transform.GetScaleX(),
                        value.GetValue());
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Play on Start", "mp4_start_playing",
                (o, value) =>
                {
                    o.GetOrAddComponent<Mp4Object>().playOnStart = value.GetValue();
                }).WithDefaultValue(true).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Loop Video", "mp4_loop",
                    (o, value) =>
                    {
                        if (!value.GetValue()) return;
                        o.GetComponent<VideoPlayer>().isLooping = value.GetValue();
                    })
                .WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Playback Speed", "mp4_speed",
                (o, value) => { o.GetComponent<VideoPlayer>().playbackSpeed = value.GetValue(); })
                .WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shader Type", "mp4_glow",
                    (o, value) =>
                    {
                        o.GetComponentInChildren<Mp4Object>().glow = value.GetValue();
                    })
                .WithOptions("Reflective", "Normal", "Haze")
                .WithDefaultValue(1)
                .WithPriority(-2)),
        AlphaColour
    ]);
    
    public static readonly List<ConfigType> Txt = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Text", "txt_text",
                    (o, value) => { o.GetComponent<CustomText>().defaultText = value.GetValue(); })
                .WithDefaultValue("Sample Text")),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Vertical Alignment", "txt_align_v", (o, value) =>
            {
                o.GetComponent<CustomText>().verticalAlignment = value.GetValue();
            }).WithOptions("Top", "Middle", "Bottom").WithDefaultValue(1).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Horizontal Alignment", "txt_align_h", (o, value) =>
            {
                o.GetComponent<CustomText>().horizontalAlignment = value.GetValue();
            }).WithOptions("Left", "Middle", "Right").WithDefaultValue(1).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("On HUD", "txt_hud",
                    (o, value) => { o.GetComponent<CustomText>().onHud = value.GetValue(); })
                .WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Area Size", "txt_size",
                    (o, value) => { o.GetComponent<CustomText>().textAreaSize = value.GetValue(); })
                .WithDefaultValue(new Vector2(20, 10))),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Offset", "txt_offset",
                    (o, value) => { o.GetComponent<CustomText>().offset = value.GetValue(); })
                .WithDefaultValue(Vector2.zero)),
        ConfigurationManager.RegisterConfigType(
            new ColourConfigType("Colour", "txt_colour",
                    (o, value) => { o.GetComponent<CustomText>().textColour = value.GetValue(); }, true)
                .WithDefaultValue(Color.white))
    ]);

    public static readonly List<ConfigType> TriggerZones = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Trigger Type", "trigger_type",
                    (o, value) =>
                    {
                        var val = value.GetValue();
                        o.GetComponent<TriggerZone>().mode = val;

                        switch (val)
                        {
                            case 3:
                                o.AddComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
                                o.layer = 7;
                                break;
                            case 4:
                                o.layer = (int)PhysLayers.HERO_ONLY;
                                break;
                        }
                    })
                .WithOptions("Player", "Nail Swing", "Enemy", "Other Zone", "Activator").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shape", "trigger_shape",
                    (o, value) =>
                    {
                        if (value.GetValue() == 0) return;
                        o.GetComponent<PolygonCollider2D>().enabled = true;
                        o.GetComponent<BoxCollider2D>().enabled = false;
                    }, (o, value, _) =>
                    {
                        o.GetComponent<SpriteRenderer>().sprite =
                            value.GetValue() == 0 ? TriggerZone.SquareZone : TriggerZone.CircleZone;
                    })
                .WithOptions("Square", "Circle").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Trigger Layer", "trigger_layer",
                (o, value) =>
                {
                    var zone = o.GetComponent<TriggerZone>();
                    zone.layer = value.GetValue();
                    zone.usingLayer = true;
                }).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> HitResponder = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shape", "hit_responder_shape",
                    (o, value) =>
                    {
                        if (value.GetValue() == 0) return;
                        o.GetComponent<PolygonCollider2D>().enabled = true;
                        o.GetComponent<BoxCollider2D>().enabled = false;
                    }, (o, value, _) =>
                    {
                        o.GetComponent<SpriteRenderer>().sprite =
                            value.GetValue() == 0 ? Behaviour.Utility.HitResponder.SquareZone : Behaviour.Utility.HitResponder.CircleZone;
                    })
                .WithOptions("Square", "Circle").WithDefaultValue(0).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> CustomHazard = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Damage Type", "custom_hazard_damage_type",
                    (o, value) =>
                    {
                        var val = value.GetStringValue();

                        if (!Enum.TryParse<HazardType>(val.Replace(" ", "_").ToUpper(), out var ht))
                        {
                            switch (val)
                            {
                                case "Coal 1":
                                    ht = HazardType.COAL;
                                    break;
                                case "Coal 2":
                                    ht = HazardType.COAL_SPIKES;
                                    break;
                                case "Zap Vines":
                                    ht = HazardType.ZAP;
                                    break;
                                default:
                                {
                                    ht = HazardType.STEAM;
                                    var ch = o.GetComponent<CustomHazard>();
                                    ch.overrideMultiHit = true;
                                    ch.multihitType = val switch
                                    {
                                        "Double Slash" => MultihitTypes.Regular,
                                        "Lag Hit" => MultihitTypes.LagHit,
                                        "Weak" => MultihitTypes.Weak,
                                        "Double N/E" => MultihitTypes.NoEffect,
                                        "Zap Hit" => MultihitTypes.Zap,
                                        "Double Hit" => MultihitTypes.DoubleStrike,
                                        _ => MultihitTypes.Pollen
                                    };
                                    break;
                                }
                            }
                        }
                        
                        o.GetComponent<DamageHero>().hazardType = ht;
                    })
                .WithOptions(
                    "Enemy",
                    "Spikes",
                    "Acid",
                    "Coal 1",
                    "Coal 2",
                    "Lava",
                    "Zap Vines",
                    "Zap Hit",
                    "Double Slash",
                    "Double Hit",
                    "Double N/E",
                    "Lag Hit",
                    "Weak",
                    "Steam",
                    "Pollen",
                    "Pit",
                    "Respawn Pit").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shape", "custom_hazard_shape",
                    (o, value) =>
                    {
                        if (value.GetValue() == 0) return;
                        o.GetComponent<PolygonCollider2D>().enabled = true;
                        o.GetComponent<BoxCollider2D>().enabled = false;
                    }, (o, value, _) =>
                    {
                        o.GetComponent<SpriteRenderer>().sprite =
                            value.GetValue() == 0 ? Behaviour.Utility.CustomHazard.SquareZone : Behaviour.Utility.CustomHazard.CircleZone;
                    })
                .WithOptions("Square", "Circle").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Pogoable", "custom_hazard_pogoble",
                    (o, value) =>
                    {
                        if (!value.GetValue()) return;
                        o.GetComponent<NonBouncer>().active = false;
                    })
                .WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> CustomEnemyDamager = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Shape", "enemy_damager_shape",
                    (o, value) =>
                    {
                        if (value.GetValue() == 0) return;
                        o.GetComponent<PolygonCollider2D>().enabled = true;
                        o.GetComponent<BoxCollider2D>().enabled = false;
                    }, (o, value, _) =>
                    {
                        o.GetComponent<SpriteRenderer>().sprite =
                            value.GetValue() == 0 ? UtilityObjects.SquareDamager : UtilityObjects.CircleDamager;
                    })
                .WithOptions("Square", "Circle").WithDefaultValue(0)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Damage Type", "enemy_damager_damage_type", 
                    (o, value) =>
                    {
                        var val = value.GetStringValue();
                        o.GetComponent<DamageEnemies>().attackType = val switch
                        {
                            "Water" => AttackTypes.RuinsWater,
                            "Zap" => AttackTypes.Lightning,
                            "Needle" => AttackTypes.Nail,
                            _ => Enum.Parse<AttackTypes>(val)
                        };
                    }).WithDefaultValue(1)
                .WithOptions(
                    "Generic",
                    "Needle",
                    "Spell",
                    "Splatter",
                    "Water",
                    "Lava",
                    "Explosion",
                    "Coal",
                    "Fire",
                    "Zap",
                    "Trap",
                    "Heavy")
        ),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Amount", "enemy_damager_hp_amount", 
                (o, value) =>
                {
                    o.GetComponent<DamageEnemies>().damageDealt = value.GetValue();
                }).WithDefaultValue(10)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Multi Hit", "enemy_damager_multihit", 
                (o, value) =>
                {
                    o.GetComponent<DamageEnemies>().multiHitter = value.GetValue();
                }).WithDefaultValue(false)
        )
    ]);

    public static readonly List<ConfigType> FleaCounter = GroupUtils.Merge(Png, [
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Start Score", "flea_counter_start", (o, value) =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().currentCount = value.GetValue();
        }).WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Bronze Score", "flea_counter_first", (o, value) =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().bronze = value.GetValue();
        }).WithDefaultValue(5).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Silver Score", "flea_counter_second", (o, value) =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().silver = value.GetValue();
        }).WithDefaultValue(10).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Gold Score", "flea_counter_third", (o, value) =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().gold = value.GetValue();
        }).WithDefaultValue(15).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "flea_counter_mode", (o, value) =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().high = value.GetValue() == 0;
        }).WithOptions("Highest", "Lowest").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Title Header", "flea_counter_header", (o, value) =>
            {
                o.GetComponent<MiscFixers.CustomFleaCounter>().header = value.GetValue();
            }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Title Footer", "flea_counter_footer", (o, value) =>
            {
                o.GetComponent<MiscFixers.CustomFleaCounter>().footer = value.GetValue();
            }).WithPriority(-1))
    ]);
        
    public static readonly List<ConfigType> Interaction = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Label", "interaction_label_new",
                (o, value) =>
                {
                    o.GetComponent<CustomInteraction>().label = value.GetValue();
                }).WithDefaultValue("INSPECT")),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Hide on Interact", "interaction_hide",
                    (o, value) =>
                    {
                        o.GetComponent<CustomInteraction>().hideOnInteract = value.GetValue();
                    }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Offset", "interaction_offset",
                    (o, value) =>
                    {
                        var ci = o.GetComponent<CustomInteraction>();
                        var val = value.GetValue();
                        ci.xOffset = val.x;
                        ci.yOffset = val.y;
                    }).WithDefaultValue(Vector2.zero))
    ]);

    public static readonly List<ConfigType> RosaryBead = GroupUtils.Merge(Gravity, GroupUtils.Merge(Png, [
        ConfigurationManager.RegisterConfigType(new IntConfigType("Rosary Worth", "bead_worth",
            (o, value) =>
            {
                var gc = o.GetComponent<GeoControl>();
                if (!gc) return;
                var costRef = ScriptableObject.CreateInstance<CostReference>();
                costRef.value = value.GetValue();
                gc.valueReference = costRef;
            }
        )),
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Delete after Time", "delete_after_time",
            (o, value) =>
            {
                o.AddComponent<DeleteAfterTime>().value = value.GetValue();
            }
        )),
        ConfigurationManager.RegisterConfigType(new BoolConfigType("Collectable", "bead_collectable",
            (o, value) =>
            {
                if (value.GetValue()) return;
                o.RemoveComponent<EventRegister>();
                o.RemoveComponent<GeoControl>();
            }
        ).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(MakePersistenceConfigType("Stay Collected", "rosary_stay")
            .WithDefaultValue(0))
    ]));

    public class DeleteAfterTime : MonoBehaviour
    {
        public float value;

        private void Update()
        {
            value -= Time.deltaTime;
            if (value <= 0) Destroy(gameObject);
        }
    }

    public static readonly List<ConfigType> HazardRespawn = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Collision Trigger", "hrp_collision", (o, value) =>
            {
                if (value.GetValue()) return;
                o.RemoveComponent<Collider2D>();
            }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Collision Width", "hrp_width", (o, value) =>
            {
                if (EditManager.IsEditing) return;
                var bc2d = o.GetComponent<BoxCollider2D>();
                bc2d.size = bc2d.size.Where(x: value.GetValue());
            }, (o, value, _) => o.transform.SetScaleX(o.transform.GetScaleX() * value.GetValue()))
                .WithDefaultValue(1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Collision Height", "hrp_height", (o, value) =>
            {
                if (EditManager.IsEditing) return;
                var bc2d = o.GetComponent<BoxCollider2D>();
                bc2d.size = bc2d.size.Where(y: value.GetValue());
            }, (o, value, _) => o.transform.SetScaleY(o.transform.GetScaleY() * value.GetValue()))
                .WithDefaultValue(1))
    ]);
    
    private static readonly int ReflectionOffset = Shader.PropertyToID("_ReflectionOffset");

    public static readonly List<ConfigType> Mirror = GroupUtils.Merge(Stretchable, GroupUtils.Merge(PhysicalPng, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Alpha Colour", "mirror_alpha", (o, value) =>
            {
                o.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, value.GetValue() * 1.75f);
            }).WithDefaultValue(0.75f)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Reflection Offset", "mirror_offset", (o, value) =>
            {
                var mat = o.GetComponent<SpriteRenderer>().material;
                mat.SetFloat(ReflectionOffset, value.GetValue());
            }).WithDefaultValue(-4.1f))
    ]));
    
    private static readonly int Speed = Shader.PropertyToID("_Speed");
    
    public static readonly List<ConfigType> FlowingWater = GroupUtils.Merge(Stretchable, GroupUtils.Merge(Decorations,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Speed", "water_effect_speed", (o, value) =>
            {
                foreach (var mr in o.GetComponentsInChildren<MeshRenderer>())
                {
                    var mat = mr.material;
                    mat.SetFloat(Speed, mat.GetFloat(Speed) * value.GetValue());
                }
            }).WithDefaultValue(1))
    ]));
    
    private static readonly int SpeedX = Shader.PropertyToID("_SpeedX");
    private static readonly int SpeedY = Shader.PropertyToID("_SpeedY");
    
    public static readonly List<ConfigType> FlowingLava = GroupUtils.Merge(Stretchable, GroupUtils.Merge(Decorations,
    [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Speed", "lava_effect_speed", (o, value) =>
            {
                foreach (var mr in o.GetComponentsInChildren<MeshRenderer>())
                {
                    var mat = mr.material;
                    mat.SetFloat(SpeedY, mat.GetFloat(SpeedY) * value.GetValue());
                }
            }).WithDefaultValue(1))
    ]));
    
    public static readonly List<ConfigType> Scroller = GroupUtils.Merge(Stretchable, GroupUtils.Merge(Decorations,
    [
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Scroll Speed", "scroll_effect_speed", (o, value) =>
            {
                var mr = o.GetComponent<MeshRenderer>();
                var mat = mr.material;
                var val = value.GetValue();
                mat.SetFloat(SpeedX, val.x);
                mat.SetFloat(SpeedY, val.y);
            }).WithDefaultValue(new Vector2(-0.03f, 0)))
    ]));

    public static readonly List<ConfigType> PoleRing = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Height", "ring_height", (o, value) =>
            {
                o.transform.position -= o.transform.rotation * new Vector3(value.GetValue(), 0);
                o.transform.GetChild(0).GetChild(0).Translate(0, value.GetValue(), 0);
            }).WithDefaultValue(5).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> MapperRing = GroupUtils.Merge(TriggerActivator, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Fall Over", "ring_fall", (o, value) =>
            {
                if (value.GetValue()) return;
                o.RemoveComponent<CogRollThenFallOver>();
            }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Velocity", "ring_x_vel", (o, value) =>
            {
                o.GetComponent<MiscFixers.MapperRing>().x = value.GetValue();
            }).WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Velocity", "ring_y_vel", (o, value) =>
            {
                o.GetComponent<MiscFixers.MapperRing>().y = value.GetValue();
            }).WithDefaultValue(0).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> Transitions = GroupUtils.Merge(Stretchable, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Gate Type", "trans_type",
                    (o, value) =>
                    {
                        o.GetComponent<CustomTransitionPoint>().pointType = value.GetValue();
                    })
                .WithOptions("Door", "Left", "Right", "Top", "Bottom", "Wake").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Always Enter", "trans_facing_type",
                    (o, value) =>
                    {
                        var val = value.GetValue();
                        if (val == 0) return;
                        
                        var tp = o.GetComponent<TransitionPoint>();
                        if (val == 1) tp.alwaysEnterLeft = true;
                        else tp.alwaysEnterRight = true;
                    })
                .WithOptions("None", "Left", "Right").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Door ID", "trans_id", (o, value) =>
            {
                o.name = value.GetValue();
            }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Target Door ID", "trans_other_id",
                (o, value) =>
                {
                    o.GetComponent<TransitionPoint>().entryPoint = value.GetValue();
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Target Scene", "trans_other_scene",
                (o, value) =>
                {
                    o.GetComponent<TransitionPoint>().targetScene = value.GetValue();
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Entry Delay", "trans_delay",
                (o, value) =>
                {
                    o.GetComponent<TransitionPoint>().entryDelay = value.GetValue();
                }).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Trigger Type", "trans_collide",
                (o, value) =>
                {
                    o.GetComponent<TransitionPoint>().isADoor = value.GetValue() == 1;
                    if (value.GetValue() == 2) o.GetComponent<BoxCollider2D>().offset = new Vector2(-9999, -9999);
                }).WithOptions("Collision", "Door", "None").WithDefaultValue(0).WithPriority(-1)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Active in Editor", "trans_edit_mode_active",
                (o, value) =>
                {
                    o.GetComponent<CustomTransitionPoint>().applyInEditMode = value.GetValue();
                }).WithDefaultValue(true).WithPriority(-1))
    ]);

    public static readonly List<ConfigType> BindSource = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Target Scene", "bind_source_scene", (o, value) =>
            {
                o.GetComponent<InteractableFixers.BindSource>().sceneId = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Target Door ID", "bind_source_door", (o, value) =>
            {
                o.GetComponent<InteractableFixers.BindSource>().doorId = value.GetValue();
            })),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Bind Count", "bind_source_count", (o, value) =>
            {
                o.GetComponent<InteractableFixers.BindSource>().bindCount = value.GetValue();
            }).WithDefaultValue(3)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Interactable", "bind_source_can_interact", (o, value) =>
            {
                if (value.GetValue()) return;
                o.GetComponent<PlayMakerNPC>().enabled = false;
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Skarrwing = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start on Ceiling", "buzzer_ceiling", (o, value) =>
            {
                if (value.GetValue()) return;
                var fsm = o.LocateMyFSM("Control");
                fsm.GetState("Initiate").AddAction(() =>
                    {
                        fsm.FsmVariables.FindFsmBool("Roosting").Value = false;
                    }, 0);
            }).WithDefaultValue(false))
    ]);

    public static readonly List<ConfigType> SpearSkarr = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Awake", "spear_awake", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<EnemyFixers.Wakeable>().DoWake();
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Judge = GroupUtils.Merge(Enemies, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Awake", "judge_awake", (o, value) =>
            {
                if (!value.GetValue()) return;
                o.GetComponent<EnemyFixers.Wakeable>().DoWake();
            }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> Bindings = GroupUtils.Merge(Mutable, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Binding Active", "binding_active",
                (o, value) => { o.GetComponent<Binding>().active = value.GetValue(); }).WithDefaultValue(true)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Reversible", "binding_toggle",
                (o, value) => { o.GetComponent<Binding>().reversible = value.GetValue(); }).WithDefaultValue(false)),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Appear in UI", "binding_ui",
                (o, value) => { o.GetComponent<Binding>().uiVisible = value.GetValue(); }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> KeyListener = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Keybind", "key_listener_key",
                (o, value) =>
                {
                    if (!Enum.TryParse<KeyCode>(value.GetValue(), true, out var key)) return;
                    o.GetComponent<KeyListener>().key = key;
                }))
    ]);

    public static readonly List<ConfigType> Bumpers = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Mode", "bumper_mode",
                (o, value) =>
                {
                    o.GetComponent<Bumper>().SetEvil(value.GetValue() == 1);
                },
                (o, value, _) =>
                {
                    o.GetComponent<SpriteRenderer>().sprite =
                        value.GetValue() == 0 ? Bumper.NormalIcon : Bumper.EvilIcon;
                }).WithOptions("Regular", "Fire").WithDefaultValue(0))
    ]);

    public static readonly List<ConfigType> Remover = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Filter", "remover_filter",
                (o, value) =>
                {
                    o.GetComponent<ObjectRemover>().filter = value.GetValue();
                }))
    ]);

    public static readonly List<ConfigType> DisableRenderer = GroupUtils.Merge(Remover, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Disable All In Range", "remover_all_in_range",
                (o, value) =>
                {
                    o.GetComponent<ObjectRemover>().allInRange = value.GetValue();
                })),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Range", "remover_range",
                (o, value) =>
                {
                    o.GetComponent<ObjectRemover>().range = value.GetValue();
                }).WithDefaultValue(25))
    ]);

    public static readonly List<ConfigType> RoomClearer = GroupUtils.Merge(Remover, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Transitions", "remove_transitions",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().removeTransitions = value.GetValue(); })
                .WithDefaultValue(false).WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Benches", "remove_benches",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().removeBenches = value.GetValue(); })
                .WithDefaultValue(true).WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Blur", "remove_blur",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().removeBlur = value.GetValue(); })
                .WithDefaultValue(true).WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Music", "remove_music",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().removeMusic = value.GetValue(); })
                .WithDefaultValue(true).WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Tilemap", "remove_tilemap",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().removeTilemap = value.GetValue(); })
                .WithDefaultValue(true).WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Remove Other", "remove_other",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().removeOther = value.GetValue(); })
                .WithDefaultValue(true).WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Recursive", "recursive_clear_room",
                    (o, value) => { o.GetOrAddComponent<RoomClearerConfig>().recursive = value.GetValue(); })
                .WithDefaultValue(false).WithPriority(-1)
        )
    ]);

    public static readonly List<ConfigType> ObjectRemover = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Path", "remover_path",
                (o, value) => { o.GetOrAddComponent<ObjectRemoverConfig>().objectPath = value.GetValue(); })
                .WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Index", "remover_index",
                (o, value) => { o.GetOrAddComponent<ObjectRemoverConfig>().index = value.GetValue(); })
                .WithDefaultValue(0).WithPriority(-1)
        )
    ]);

    public static readonly List<ConfigType> ObjectEnabler = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new StringConfigType("Path", "enabler_path",
                (o, value) => { o.GetComponent<ObjectEnabler>().objectPath = value.GetValue(); })
                .WithPriority(-1)
        ),
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Index", "enabler_index",
                    (o, value) => { o.GetComponent<ObjectEnabler>().index = value.GetValue(); })
                .WithDefaultValue(0).WithPriority(-1)
        )
    ]);
    
    public static readonly List<ConfigType> PlayerHazards = GroupUtils.Merge(Decorations, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Damages Player", "damages_player",
                (o, value) =>
                {
                    if (value.GetValue()) return;
                    o.RemoveComponentsInChildren<DamageHero>();
                    o.RemoveComponentsInChildren<CogMultiHitter>();
                    var dmg = o.transform.Find("damager");
                    if (dmg) dmg.gameObject.RemoveComponent<PlayMakerFSM>();
                })
        )
    ]);
    
    public static readonly List<ConfigType> Hazards = GroupUtils.Merge(PlayerHazards, [
        DamagesEnemies
    ]);
    
    public static readonly List<ConfigType> StretchableHazards = GroupUtils.Merge(Stretchable, 
        GroupUtils.Merge(Hazards, []));

    public static readonly List<ConfigType> WhiteSpikes = GroupUtils.Merge(Mutable, GroupUtils.Merge(Hazards, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Up", "wp_spikes_up",
                (o, value) =>
                {
                    o.GetComponentInChildren<WhiteSpikes>().up = value.GetValue(); 
                }).WithDefaultValue(true)
        ),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Delay", "wp_spikes_delay",
                (o, value) =>
                {
                    o.GetComponentInChildren<WhiteSpikes>().shiftDelay = value.GetValue();
                }).WithDefaultValue(0)
        ),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Speed", "wp_spikes_speed",
                (o, value) =>
                {
                    o.GetComponentInChildren<WhiteSpikes>().speed = value.GetValue();
                }).WithDefaultValue(1)
        )
    ]));

    public static readonly List<ConfigType> Cogs = GroupUtils.Merge(Hazards, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Rotation Speed", "cog_rot_speed",
                (o, value) =>
                {
                    o.GetComponentInChildren<CurveRotationAnimation>().OffsetZ = value.GetValue();
                })
        )
    ]);

    public static readonly List<ConfigType> Binoculars = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Camera Speed", "freecam_speed",
                (o, value) => { o.GetComponent<Binoculars>().speed = value.GetValue() * 10; }).WithDefaultValue(2)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Zoom", "freecam_start_zoom",
                (o, value) => { o.GetComponent<Binoculars>().startZoom = value.GetValue(); })),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Zoom Minimum", "freecam_min_zoom",
                (o, value) => { o.GetComponent<Binoculars>().minZoom = value.GetValue(); })),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Zoom Maximum", "freecam_max_zoom",
                (o, value) => { o.GetComponent<Binoculars>().maxZoom = value.GetValue(); })),
        ConfigurationManager.RegisterConfigType(
            new Vector2ConfigType("Start Offset", "freecam_offset",
                (o, value) => { o.GetComponent<Binoculars>().startOffset = value.GetValue(); }))
    ]);

    public static readonly List<ConfigType> CloverPod = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Grown", "start_grown",
                    (o, value) =>
                    {
                        o.GetComponent<ActivatingBase>().startActive = value.GetValue();
                    }).WithDefaultValue(false))
    ]);
    
    public static readonly List<ConfigType> CoralBranch = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Start Grown", "coral_branch_start_grown",
                    (o, value) =>
                    {
                        if (!value.GetValue()) return;
                        o.GetComponent<ActivatingBase>().startActive = true;
                        o.GetComponent<JitterSelfForTime>().startInactive = true;
                    }).WithDefaultValue(true))
    ]);

    public static readonly List<ConfigType> BellPod = GroupUtils.Merge(CloverPod, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Pitch", "bell_pod_pitch",
                    (o, value) =>
                    {
                        var bp = o.GetComponentInChildren<BouncePod>(true);
                        var bs = bp.bounceSounds;
                        bs.PitchMin = value.GetValue();
                        bs.PitchMax = value.GetValue();
                        bp.bounceSounds = bs;
                    }).WithDefaultValue(1))
    ]);

    public static readonly List<ConfigType> FallingBell = GroupUtils.Merge(Hazards, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Reset Time", "bell_reset",
                    (o, value) =>
                    {
                        ((Wait)o.LocateMyFSM("Control").GetState("Reset Pause").actions[0]).time = value.GetValue();
                    }).WithDefaultValue(1))
    ]);

    public static readonly List<ConfigType> GrindPlat = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Fall Distance", "grind_plat_dist",
                    (o, value) =>
                    {
                        o.LocateMyFSM("Control").FsmVariables.FindFsmFloat("Drop Y").Value = 
                            o.transform.GetPositionY() - value.GetValue();
                    }).WithDefaultValue(5)),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Stay Time", "grind_plat_time",
                    (o, value) =>
                    {
                        ((Wait)o.LocateMyFSM("Control").GetState("Land Grind").actions[4]).time = value.GetValue();
                    }).WithDefaultValue(1.5f))
    ]);

    public static readonly List<ConfigType> BlackStrand = GroupUtils.Merge(Generic, [
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Require Act 3", "require_act_3_blackstrand",
                    (o, value) => 
                    {
                        if (value.GetValue()) return;
                        o.RemoveComponent<DeactivateIfPlayerdataFalse>();
                    })
                .WithDefaultValue(false).WithPriority(-1)
        )
    ]);

    public static readonly List<ConfigType> BounceFlea = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Direction", "bounce_flea_dir",
                    (o, value) =>
                    {
                        if (value.GetValue() == 0) return;
                        o.GetComponent<MiscFixers.BounceFlea>().isRight = true;
                    })
                .WithOptions("Left", "Right").WithDefaultValue(0)
        ),
        ConfigurationManager.RegisterConfigType(
            new BoolConfigType("Fly Away on Hit", "bounce_flea_leave",
                    (o, value) =>
                    {
                        o.GetComponent<MiscFixers.BounceFlea>().flyAway = value.GetValue();
                    })
                .WithDefaultValue(true)
        ),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Distance", "bounce_flea_dist",
                    (o, value) =>
                    {
                        o.GetComponent<MiscFixers.BounceFlea>().distance = value.GetValue();
                    })
                .WithDefaultValue(10)
        ),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Wave Top Offset", "bounce_flea_wave_top",
                    (o, value) =>
                    {
                        o.GetComponent<MiscFixers.BounceFlea>().topYOffset = value.GetValue();
                    })
                .WithDefaultValue(2)
        ),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Wave Bottom Offset", "bounce_flea_wave_bot",
                    (o, value) =>
                    {
                        o.GetComponent<MiscFixers.BounceFlea>().botYOffset = value.GetValue();
                    })
                .WithDefaultValue(-2)
        )
    ]);

    public static readonly List<ConfigType> DodgeFlea = GroupUtils.Merge(Visible, [
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Direction", "dodge_flea_dir",
                    (o, value) =>
                    {
                        o.GetComponent<MiscFixers.DodgeFlea>().dir = value.GetValue();
                    })
                .WithOptions("Left", "Right", "DiagLeft", "DiagRight", "Down").WithDefaultValue(0)
        ),
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Max Flight Distance", "dodge_flea_max_dist",
                    (o, value) =>
                    {
                        o.GetComponent<MiscFixers.DodgeFlea>().dist = value.GetValue();
                    })
                .WithDefaultValue(50)
        )
    ]);

    private static ChoiceConfigType MakePersistenceConfigType(string name, string id,
        Action<GameObject, PersistentBoolItem> action = null)
    {
        var cc = new ChoiceConfigType(name, id, (o, value) =>
        {
            var val = value.GetValue();

            if (val == 0)
            {
                o.RemoveComponentsInChildren<PersistentBoolItem>();
                o.RemoveComponentsInChildren<PersistentIntItem>();
            }
            else
            {
                var item1 = o.GetComponentInChildren<PersistentBoolItem>();
                var item2 = o.GetComponentInChildren<PersistentIntItem>();
                var b = o.GetComponent<EnemyFixers.FakePersistentMarker>();
                if ((!item1 && !item2) || b)
                {
                    var it = o.GetOrAddComponent<PersistentBoolItem>();
                    it.itemData = new PersistentBoolItem.PersistentBoolData
                    {
                        ID = o.name,
                        SceneName = o.scene.name
                    };
                    action?.Invoke(o, it);
                }

                o.AddComponent<SemiPersistentBool>().semiPersistent = val == 1;
            }
        }).WithOptions("False", "Bench", "True");
        cc.WithPriority(-1);
        return cc;
    }

    public static void Init()
    {
        // Deprecated
        
        ConfigurationManager.RegisterConfigType(
            new ChoiceConfigType("Label", "interaction_label",
                (o, value) =>
                {
                    if (!Enum.TryParse<InteractableBase.PromptLabels>(CustomInteraction.Labels[value.GetValue()],
                            out var result)) return;
                    o.GetComponent<CustomInteraction>().interactLabel = result;
                }).WithOptions(CustomInteraction.Labels).WithDefaultValue(0));

        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Vertical Frame Count", "png_framecount",
                    (o, value) => { o.GetComponentInChildren<PngObject>().vcount = value.GetValue(); },
                    (o, value, _) => { o.GetOrAddComponent<PngPreview>().vcount = value.GetValue(); })
                .WithDefaultValue(1)
                .WithPriority(-2));
        ConfigurationManager.RegisterConfigType(
            new IntConfigType("Horizontal Frame Count", "png_hframecount",
                    (o, value) => { o.GetComponentInChildren<PngObject>().hcount = value.GetValue(); },
                    (o, value, _) => { o.GetOrAddComponent<PngPreview>().hcount = value.GetValue(); })
                .WithDefaultValue(1)
                .WithPriority(-2));
        
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Offset X", "freecam_offset_x",
                (o, value) => { o.GetComponent<Binoculars>().startOffset.x = value.GetValue(); }));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Start Offset Y", "freecam_offset_y",
                (o, value) => { o.GetComponent<Binoculars>().startOffset.y = value.GetValue(); }));

        ConfigurationManager.RegisterConfigType(new FloatConfigType("Sit Offset X", "bench_offset_x",
            (o, value) =>
            {
                var pos = o.GetComponentsInChildren<PlayMakerFSM>()
                    .First(fsm => fsm.FsmName == "Bench Control").FsmVariables.FindFsmVector3("Adjust Vector");
                pos.Value += new Vector3(value.GetValue(), 0, 0);
            }
        ).WithDefaultValue(0));
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Sit Offset Y", "bench_offset_y",
            (o, value) =>
            {
                var pos = o.GetComponentsInChildren<PlayMakerFSM>()
                    .First(fsm => fsm.FsmName == "Bench Control").FsmVariables.FindFsmVector3("Adjust Vector");
                pos.Value += new Vector3(0, value.GetValue(), 0);
            }
        ).WithDefaultValue(0));
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Sit Offset Z", "bench_offset_z",
            (o, value) =>
            {
                var pos = o.GetComponentsInChildren<PlayMakerFSM>()
                    .First(fsm => fsm.FsmName == "Bench Control").FsmVariables.FindFsmVector3("Adjust Vector");
                pos.Value += new Vector3(0, 0, value.GetValue());
            }
        ).WithDefaultValue(0));


        ConfigurationManager.RegisterConfigType(new FloatConfigType("X Offset", "mover_x_offset",
            (o, value) =>
            {
                o.GetComponent<ObjectMover>().xOffset = value.GetValue();
            }
        ).WithDefaultValue(0));
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Y Offset", "mover_y_offset",
            (o, value) =>
            {
                o.GetComponent<ObjectMover>().yOffset = value.GetValue();
            }
        ).WithDefaultValue(0));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("UI X Offset", "ui_camera_target_x",
                (o, value) =>
                {
                    o.GetOrAddComponent<CameraObjects.CustomCameraTarget>().xOffset = value.GetValue();
                }).WithDefaultValue(0).WithPriority(-1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("UI Y Offset", "ui_camera_target_y",
                (o, value) =>
                {
                    o.GetOrAddComponent<CameraObjects.CustomCameraTarget>().yOffset = value.GetValue();
                }).WithDefaultValue(0).WithPriority(-1));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Offset", "interaction_offset_x",
                (o, value) =>
                {
                    o.GetComponent<CustomInteraction>().xOffset = value.GetValue();
                }).WithDefaultValue(0));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Offset", "interaction_offset_y",
                (o, value) =>
                {
                    o.GetComponent<CustomInteraction>().yOffset = value.GetValue();
                }).WithDefaultValue(2.5f));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("X Offset", "ui_png_x",
                (o, value) =>
                {
                    o.GetOrAddComponent<UIPngObject>().xOffset = value.GetValue();
                }).WithDefaultValue(0).WithPriority(-1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Y Offset", "ui_png_y",
                (o, value) =>
                {
                    o.GetOrAddComponent<UIPngObject>().yOffset = value.GetValue();
                }).WithDefaultValue(0).WithPriority(-1));
        
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Target X Offset", "patroller_x", (o, value) =>
            {
                o.GetComponent<EnemyFixers.PatrollerFix>().xOffset = value.GetValue();
            }).WithDefaultValue(5).WithPriority(-1));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Target X Offset", "winged_furm_x", (o, value) =>
            {
                var mp = o.LocateMyFSM("Tween").FsmVariables.FindFsmVector3("Move Pos");
                var mpPos = mp.Value;
                mpPos.x = o.transform.GetPositionX() + value.GetValue();
                mp.Value = mpPos;
            }).WithDefaultValue(0));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Target Y Offset", "winged_furm_y", (o, value) =>
            {
                var mp = o.LocateMyFSM("Tween").FsmVariables.FindFsmVector3("Move Pos");
                var mpPos = mp.Value;
                mpPos.y = o.transform.GetPositionY() + value.GetValue();
                mp.Value = mpPos;
            }).WithDefaultValue(5));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Width", "size_width",
                (o, value) => { o.transform.SetScaleX(o.transform.GetScaleX() * value.GetValue()); }));
        
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Height", "size_height",
            (o, value) => { o.transform.SetScaleY(o.transform.GetScaleY() * value.GetValue()); }));
        
        ConfigurationManager.RegisterConfigType(new FloatConfigType("Height", "heat_height",
            (o, value) => { o.transform.SetScaleZ(o.transform.GetScaleZ() * value.GetValue()); },
            (o, value, _) => { o.transform.SetScaleY(o.transform.GetScaleY() * value.GetValue()); }));


        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour R", "colour_red", (o, value) =>
            {
                var sr = o.GetComponent<SpriteRenderer>();
                var color = sr.color;
                color.r = value.GetValue();
                sr.color = color;
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour G", "colour_green", (o, value) =>
            {
                var sr = o.GetComponent<SpriteRenderer>();
                var color = sr.color;
                color.g = value.GetValue();
                sr.color = color;
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour B", "colour_blue", (o, value) =>
            {
                var sr = o.GetComponent<SpriteRenderer>();
                var color = sr.color;
                color.b = value.GetValue();
                sr.color = color;
            }).WithDefaultValue(1));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour R", "line_red", (o, value) =>
            {
                o.GetComponent<LineObject>().r = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour G", "line_green", (o, value) =>
            {
                o.GetComponent<LineObject>().g = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour B", "line_blue", (o, value) =>
            {
                o.GetComponent<LineObject>().b = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour A", "line_alpha", (o, value) =>
            {
                o.GetComponent<LineObject>().a = value.GetValue();
            }).WithDefaultValue(1));
        
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour R", "track_r", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().r = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour G", "track_g", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().g = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour B", "track_b", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().b = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour A", "track_a", (o, value) =>
            {
                o.GetComponent<SplineObjects.Spline>().a = value.GetValue();
            }).WithDefaultValue(0.1f));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour R", "png_col_r",
                (o, value) =>
                {
                    var sr = o.GetComponentInChildren<SpriteRenderer>();
                    var c = sr.color;
                    c.r = value.GetValue();
                    sr.color = c;
                }).WithDefaultValue(1).WithPriority(-1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour G", "png_col_g",
                (o, value) =>
                {
                    var sr = o.GetComponentInChildren<SpriteRenderer>();
                    var c = sr.color;
                    c.g = value.GetValue();
                    sr.color = c;
                }).WithDefaultValue(1).WithPriority(-1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour B", "png_col_b",
                (o, value) =>
                {
                    var sr = o.GetComponentInChildren<SpriteRenderer>();
                    var c = sr.color;
                    c.b = value.GetValue();
                    sr.color = c;
                }).WithDefaultValue(1).WithPriority(-1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour A", "png_col_a",
                (o, value) =>
                {
                    var sr = o.GetComponentInChildren<SpriteRenderer>();
                    var c = sr.color;
                    c.a = value.GetValue();
                    sr.color = c;
                }).WithDefaultValue(1).WithPriority(-1));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour R", "colourer_red", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().r = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour G", "colourer_green", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().g = value.GetValue();
            }).WithDefaultValue(1));
        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Colour B", "colourer_blue", (o, value) =>
            {
                o.GetComponent<ObjectColourer>().b = value.GetValue();
            }).WithDefaultValue(1));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Z Offset", "obj_z",
                (o, value) => { o.transform.SetPositionZ(o.transform.GetPositionZ() + value.GetValue()); },
                (o, value, arg3) =>
                {
                    if (arg3 == ConfigurationManager.PreviewContext.Cursor)
                    {
                        CursorManager.Offset.z += value.GetValue();
                    } else o.transform.SetPositionZ(o.transform.GetPositionZ() + value.GetValue());
                }).WithDefaultValue(0));

        ConfigurationManager.RegisterConfigType(
            new FloatConfigType("Z Offset", "enemy_z",
                (o, value) =>
                {
                    var sz = o.GetComponent<SetZ>();
                    if (sz) sz.z += value.GetValue();
                    o.transform.SetPositionZ(o.transform.GetPositionZ() + value.GetValue());
                },
                (o, value, arg3) =>
                {
                    if (arg3 == ConfigurationManager.PreviewContext.Cursor)
                    {
                        CursorManager.Offset.z += value.GetValue();
                    } else o.transform.SetPositionZ(o.transform.GetPositionZ() + value.GetValue());
                }).WithDefaultValue(0));
    }
}
