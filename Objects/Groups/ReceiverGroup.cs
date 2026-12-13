using System.Collections;
using System.Collections.Generic;
using Architect.Behaviour.Custom;
using Architect.Behaviour.Fixers;
using Architect.Behaviour.Utility;
using Architect.Content.Custom;
using Architect.Events;
using Architect.Prefabs;
using Architect.Utils;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace Architect.Objects.Groups;

public static class ReceiverGroup
{
    public static readonly List<EventReceiverType> Generic = [
        EventManager.RegisterReceiverType(new EventReceiverType("disable", "Disable", o =>
        {
            o.SetActive(false);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("enable", "Enable", o =>
        {
            o.SetActive(true);
        }, true))
    ];
    
    public static readonly List<EventReceiverType> ObjectShaker = [
        EventManager.RegisterReceiverType(new EventReceiverType("jitter_off", "Disable", o =>
        {
            o.GetComponent<ObjectShaker>().StopJitter();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("jitter_on", "Enable", o =>
        {
            o.GetComponent<ObjectShaker>().StartJitter();
        }))
    ];
    
    public static readonly List<EventReceiverType> GradeMarker = [
        EventManager.RegisterReceiverType(new EventReceiverType("grade_marker_off", "Deactivate", o =>
        {
            o.GetComponent<GradeMarker>().Deactivate();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("grade_marker_on", "Activate", o =>
        {
            o.GetComponent<GradeMarker>().Activate();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("grade_marker_off_gradual", "DeactivateGradual", o =>
        {
            o.GetComponent<GradeMarker>().DeactivateGradual();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("grade_marker_on_gradual", "ActivateGradual", o =>
        {
            o.GetComponent<GradeMarker>().ActivateGradual();
        }))
    ];
    
    public static readonly List<EventReceiverType> ObjectHook = [
        EventManager.RegisterReceiverType(new EventReceiverType("hook_disable_target", "Disable", o =>
        {
            var oh = o.GetComponent<ObjectHook>();
            oh.FindObject();
            var target = oh.o;
            if (target) target.SetActive(false);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("hook_enable_target", "Enable", o =>
        {
            var oh = o.GetComponent<ObjectHook>();
            oh.FindObject();
            var target = oh.o;
            if (target) target.SetActive(true);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("hook_rescan", "FindObject", o =>
        {
            var oh = o.GetComponent<ObjectHook>();
            oh.FindObject(true);
        }))
    ];
    
    public static readonly List<EventReceiverType> CollisionChanger = [
        EventManager.RegisterReceiverType(new EventReceiverType("collision_changer_disable", "DisableCollision", o =>
        {
            o.GetComponent<CollisionChanger>().DisableCollision();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("collision_changer_enable", "EnableCollision", o =>
        {
            o.GetComponent<CollisionChanger>().EnableCollision();
        }))
    ];
    
    public static readonly List<EventReceiverType> Prefab = [
        EventManager.RegisterReceiverType(new EventReceiverType("prefab_start", "Activate", o =>
        {
            o.SetActive(true);
        }, true)),
        EventManager.RegisterReceiverType(new EventReceiverType("prefab_destroy", "Destroy", o =>
        {
            o.GetComponent<Prefab>().Destroy();
        }, true))
    ];
    
    public static readonly List<EventReceiverType> AudioPlayer = [
        EventManager.RegisterReceiverType(new EventReceiverType("audio_player_play", "Play", o =>
        {
            o.GetComponent<AudioPlayer>().Play();
        }))
    ];
    
    public static readonly List<EventReceiverType> Wisp = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("wisp_go", "Fire", o =>
        {
            o.LocateMyFSM("Control").SetState("Fire Antic");
        }))
    ]);
    
    public static readonly List<EventReceiverType> FallingRock = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("falling_rock_fall", "Fall", o =>
        {
            o.LocateMyFSM("Control").SendEvent("STRIKE");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Silkfly = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("silkfly_fly", "Fly", o =>
        {
            o.LocateMyFSM("Control").SendEvent("NEEDOLIN");
        }))
    ]);
    
    public static readonly List<EventReceiverType> EnemyManager = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("enemy_manager_activate_corpse", "EnableCorpse", o =>
        {
            o.GetComponent<EnemyManager>().ActivateCorpse();
        }))
    ]);
    
    public static readonly List<EventReceiverType> ThreadEffect = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_thread", "Activate", o =>
        {
            var sp = o.GetComponent<MiscFixers.ThreadEffect>().sp;
            var a = o.GetComponentInChildren<AudioSource>(true);
            if (a) a.mute = false;
            sp.gameObject.SetActive(true);
            sp.PlayPossess();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Trobbiwork = [
        EventManager.RegisterReceiverType(new EventReceiverType("do_burst", "Burst", o =>
        {
            o.SetActive(false);
            o.GetComponent<Animator>().enabled = true;
            o.SetActive(true);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("trobbiwork_disable", "Disable", o =>
        {
            o.SetActive(false);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("trobbiwork_enable", "Enable", o =>
        {
            o.transform.GetChild(2).gameObject.SetActive(false);
            o.transform.GetChild(3).gameObject.SetActive(false);
            o.transform.GetChild(4).gameObject.SetActive(false);
            o.GetComponent<Animator>().enabled = false;
            o.SetActive(true);
        }, true))
    ];
    
    public static readonly List<EventReceiverType> BindSource = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_bind_stab", "Stab", o =>
        {
            ArchitectPlugin.Instance.StartCoroutine(TakeControl(o));
            HeroController.instance.transform.position = o.transform.position;
            o.LocateMyFSM("Control").SendEvent("INTERACT");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Shielder = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_shield_apply", "Apply", o =>
        {
            o.GetComponent<Shielder>().Shield();
        }))
    ]);
    
    public static readonly List<EventReceiverType> MushTablet = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("mush_deactivate", "Deactivate", o =>
        {
            o.LocateMyFSM("Inspection").SetState("Inactive");
        }))
    ]);

    private static IEnumerator TakeControl(GameObject moveTo)
    {
        yield return HeroController.instance.FreeControl(hero =>
        {
            hero.transform.position = moveTo.transform.position;
            return true;
        });
        HeroController.instance.RelinquishControl();
        HeroController.instance.transform.position = moveTo.transform.position;
    }
    
    public static readonly List<EventReceiverType> AbilityCrystal = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("crystal_clear", "ClearAll", _ =>
        {
            AbilityObjects.ActiveCrystals.Clear();
            AbilityObjects.RefreshCrystalUI();
        }))
    ]);
    
    public static readonly List<EventReceiverType> ObjectLayerer = [
        EventManager.RegisterReceiverType(new EventReceiverType("layerer_apply", "Apply", o =>
        {
            o.GetComponent<Layerer>().Apply();
        }))
    ];
    
    public static readonly List<EventReceiverType> MagmaRocks = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("magma_go", "Away", o =>
        {
            o.LocateMyFSM("Control").SendEvent("AWAY");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("magma_back", "Return", o =>
        {
            o.LocateMyFSM("Control").SendEvent("RETURN");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Scales = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("scales_tilt_l", "TiltLeft", o =>
        {
            o.transform.Find("Arm").GetComponent<PlayMakerFSM>().SendEvent("TILT L");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("scales_tilt_r", "TiltRight", o =>
        {
            o.transform.Find("Arm").GetComponent<PlayMakerFSM>().SendEvent("TILT R");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("scales_lock_l", "LockLeft", o =>
        {
            var fsm = o.transform.Find("Arm").GetComponent<PlayMakerFSM>();
            fsm.FsmVariables.FindFsmString("Lock Event").value = "LOCK L";
            fsm.SendEvent("DO LOCK");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("scales_lock_r", "LockRight", o =>
        {
            var fsm = o.transform.Find("Arm").GetComponent<PlayMakerFSM>();
            fsm.FsmVariables.FindFsmString("Lock Event").value = "LOCK R";
            fsm.SendEvent("DO LOCK");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("scales_lock_m", "LockMiddle", o =>
        {
            var fsm = o.transform.Find("Arm").GetComponent<PlayMakerFSM>();
            fsm.FsmVariables.FindFsmString("Lock Event").value = "LOCK M";
            fsm.SendEvent("DO LOCK");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Blast = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("servitor_blast", "Fire", o =>
        {
            o.LocateMyFSM("Control").SetState("Shoot");
        }))
    ]);
    
    public static readonly List<EventReceiverType> TriggerZone = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_tz_layer", "SetLayer", (o, b) =>
        {
            if (b == null) return;
            var tz = o.GetComponent<TriggerZone>();
            tz.usingLayer = true;
            tz.layer = Mathf.RoundToInt(b.GetVariable<float>("Layer"));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("disable_tz", "DisableImmediate", o =>
        {
            o.GetComponent<TriggerZone>().block = true;
            o.SetActive(false);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Ventrica = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("ventrica_leave", "Exit", o =>
        {
            o.GetComponent<PlayMakerFSM>().SendEvent("CONTINUE");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("ventrica_takeoff", "TakeOff", (o, b) =>
        {
            if (b == null) return;
            var fsm = o.GetComponent<PlayMakerFSM>();
            fsm.FsmVariables.FindFsmString("To Scene").value = b.GetVariable<string>("To Scene");
            fsm.FsmVariables.FindFsmString("Door Name").value = b.GetVariable<string>("To Door");
            fsm.SetState("Preload Scene");
        }))
    ]);
    
    public static readonly List<EventReceiverType> FsmHook = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("fsm_set_state", "SetState", o =>
        {
            o.GetComponent<FsmHook>().SetState();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fsm_clear_transitions", "WipeAllTransitions", o =>
        {
            o.GetComponent<FsmHook>().ClearEvents(true);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fsm_remove_transition", "WipeTransitions", o =>
        {
            o.GetComponent<FsmHook>().ClearEvents();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fsm_send_event", "SendEvent", (o, b) =>
        {
            o.GetComponent<FsmHook>().SendEvent(b?.GetVariable<string>("Event") ?? "");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fsm_disable_action", "DisableAction", (o, b) =>
        {
            o.GetComponent<FsmHook>().DisableAction(Mathf.RoundToInt(b?.GetVariable<float>("Action") ?? 0));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fsm_enable_action", "EnableAction", (o, b) =>
        {
            o.GetComponent<FsmHook>().EnableAction(Mathf.RoundToInt(b?.GetVariable<float>("Action") ?? 0));
        }))
    ]);
    
    public static readonly List<EventReceiverType> ComponentHook = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("component_hook_apply", "Apply", o =>
        {
            o.GetComponent<ComponentHook>().Setup();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("component_hook_set", "Set", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<ComponentHook>().SetValue(b.GetVariable<object>("New Value"));
        }))
    ]);
    
    public static readonly List<EventReceiverType> Dust = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("dust_on", "Emit", o =>
        {
            ArchitectPlugin.Instance.StartCoroutine(EmitDust(o));
        }))
    ]);

    private static IEnumerator EmitDust(GameObject o)
    {
        foreach (var s in o.GetComponentsInChildren<ParticleSystem>()) s.Play();
        yield return new WaitForSeconds(o.GetComponent<MiscFixers.Dust>().time);
        if (!o) yield break;
        foreach (var s in o.GetComponentsInChildren<ParticleSystem>()) s.Stop();
        o.BroadcastEvent("OnFinish");
    }
    
    public static readonly List<EventReceiverType> Velocity = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_velocity", "SetVelocity", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(
                b.GetVariable<float>("New X"),
                b.GetVariable<float>("New Y")
            );
        }))
    ]);
    
    public static readonly List<EventReceiverType> Thornbloom = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("thornbloom_fire", "Fire", (o, b) =>
        {
            var height = b?.GetVariable<float>("Fire Height", 5) ?? 5;
            var fsm = o.LocateMyFSM("Control");
            var rf = (RandomFloat)fsm.GetState("Pos Top").actions[0];
            rf.min = rf.max = o.transform.GetPositionY() + height;
            
            fsm.SendEvent("ATTACK TOP");
        }))
    ]);
    
    public static readonly List<EventReceiverType> ConchBullet = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("fire_dl", "FireDL", (o, b) =>
        {
            o.LocateMyFSM("Control").SendEvent("DL");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fire_dr", "FireDR", (o, b) =>
        {
            o.LocateMyFSM("Control").SendEvent("DR");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fire_ul", "FireUL", (o, b) =>
        {
            o.LocateMyFSM("Control").SendEvent("UL");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("fire_ur", "FireUR", (o, b) =>
        {
            o.LocateMyFSM("Control").SendEvent("UR");
        }))
    ]);
    
    public static readonly List<EventReceiverType> MapperRing = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_velocity_ring", "SetVelocity", (o, b) =>
        {
            if (b == null) return;
            var rb2d = o.GetComponent<Rigidbody2D>();
            o.transform.GetChild(0).gameObject.SetActive(true);
            rb2d.bodyType = RigidbodyType2D.Dynamic;
            rb2d.linearVelocity = new Vector2(
                b.GetVariable<float>("New X"),
                b.GetVariable<float>("New Y")
            );
        }))
    ]);
    
    public static readonly List<EventReceiverType> EnemyDamager = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_enemy_damager", "SetDamage", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<DamageEnemies>().damageDealt = (int)b.GetVariable<float>("New Damage");
        }, true))
    ]);
    
    public static readonly List<EventReceiverType> BounceFlea = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("bounce_flea_fly", "FlyStraight", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<MiscFixers.BounceFlea>().Fly(b, "ENTER HIGH");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("bounce_flea_wave", "FlyWave", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<MiscFixers.BounceFlea>().Fly(b, "ENTER WAVE");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("bounce_flea_away", "FlyAway", (o, b) =>
        {
            if (b == null) return;
            o.LocateMyFSM("Control").SendEvent("END");
        }))
    ]);
    
    public static readonly List<EventReceiverType> DodgeFlea = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("dodge_flea_fly", "Fly", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<MiscFixers.DodgeFlea>().Fly(b);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Activatable = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("grow_pod", "Grow", o =>
        {
            o.GetComponent<ActivatingBase>().SetActive(true);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("shrink_pod", "Shrink", o =>
        {
            o.GetComponent<ActivatingBase>().SetActive(false);
        }))
    ]);
    
    public static readonly List<EventReceiverType> BellPod = GroupUtils.Merge(Activatable, [
        EventManager.RegisterReceiverType(new EventReceiverType("bell_pod_ring", "Ring", o =>
        {
            o.GetComponentInChildren<BouncePod>(true).Ring();
        }))
    ]);
    
    public static readonly List<EventReceiverType> MaskAndSpool = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("collect_mask", "Collect", o =>
        {
            o.GetComponent<PlayMakerFSM>().SendEvent("GET");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Spine = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("spine_go", "Shoot", o =>
        {
            o.LocateMyFSM("Control").SendEvent("ANTIC");
        }))
    ]);
    
    public static readonly List<EventReceiverType> DialDoor = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("dial_rotate_l", "RotateLeft", o =>
        {
            var ddb = o.GetComponent<DialDoorBridge>();
            ddb.StartCoroutine(RotateAfterFrame(ddb, -1));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("dial_rotate_r", "RotateRight", o =>
        {
            var ddb = o.GetComponent<DialDoorBridge>();
            ddb.StartCoroutine(RotateAfterFrame(ddb, 1));
        }))
    ]);

    private static IEnumerator RotateAfterFrame(DialDoorBridge ddb, int direction)
    {
        yield return null;
        ddb.isRotated = !ddb.isRotated;
        yield return ddb.MoveRotate(direction);
    }
    
    public static readonly List<EventReceiverType> RuneBomb = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("bomb_trigger", "Activate", o =>
        {
            var obj = Object.Instantiate(o.transform.GetChild(0).gameObject, o.transform.position,
                o.transform.localRotation);
            var ls = obj.transform.localScale;
            ls.x *= o.transform.localScale.x;
            ls.y *= o.transform.localScale.x;
            obj.transform.localScale = ls;
            obj.SetActive(true);
        }))
    ]);
    
    public static readonly List<EventReceiverType> VoidBullet = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("vb_trigger", "Activate", o =>
        {
            var obj = Object.Instantiate(o.transform.GetChild(0).gameObject, o.transform.position,
                o.transform.localRotation);
            ((FlingObjectsFromGlobalPool)obj.LocateMyFSM("Control").GetState("Fire").actions[0]).gameObject = 
                o.transform.GetChild(1).gameObject;
            obj.SetActive(true);
        }))
    ]);
    
    public static readonly List<EventReceiverType> SilkAcid = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("silk_acid_trigger", "Activate", o =>
        {
            var obj = Object.Instantiate(o.transform.GetChild(0).gameObject, o.transform.position,
                o.transform.localRotation);
            obj.LocateMyFSM("Control").GetState("Idle").DisableAction(5);
            obj.SetActive(true);
        }))
    ]);
    
    public static readonly List<EventReceiverType> BlackThreader = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_black_thread", "Activate", (o, b) =>
        {
            HealthManager hm = null;
            if (b != null) hm = b.GetVariable<HealthManager>("New Enemy");
            o.GetComponent<BlackThreader>().BlackThread(hm);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("queue_bts", "Queue Attack", o =>
        {
            o.GetComponent<BlackThreader>().ForceAttack();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Roar = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_roar", "Roar", o =>
        {
            o.GetComponent<RoarEffect>().DoRoar();
        }))
    ]);
    
    public static readonly List<EventReceiverType> CoralSpike = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_rise", "Activate", o =>
        {
            o.GetComponent<PlayMakerFSM>().SendEvent("SPIKE UP");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Plasmifier = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_plasmify", "Activate", o =>
        {
            o.GetComponent<Plasmifier>().Plasmify();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Burst = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_zap", "Activate", o =>
        {
            var c = o.transform.GetChild(0);
            c.gameObject.SetActive(true);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Dropper = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("boulder_drop", "Drop", o =>
        {
            o.LocateMyFSM("Control").SendEvent("DROP");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Pilby = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("pilby_die", "Die", o =>
        {
            var detector = o.transform.Find("Skull King Detector");
            detector.GetComponent<TriggerEvent>().OnTriggerEnter2D(detector.GetComponent<BoxCollider2D>());
        }))
    ]);
    
    public static readonly List<EventReceiverType> CrankPlatform = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("crank_plat_reset", "Reset", o =>
        {
            var plat = o.GetComponent<CrankPlat>();
            plat.isComplete = false;
            plat.posT = 0;
            plat.SetCrankEnabled(true);
            plat.UpdatePos();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("crank_plat_hit", "Move", o =>
        {
            var plat = o.GetComponent<CrankPlat>();
            var force = plat.hitForce;
            plat.hitForce = 999999;
            plat.DoHit();
            plat.hitForce = force;
        }))
    ]);
    
    public static readonly List<EventReceiverType> PlayerDataSetter = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("pd_set", "SetValue", o =>
        {
            o.GetComponent<PlayerDataSetter>().SetValue();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("pd_check", "Call", o =>
        {
            o.GetComponent<PlayerDataSetter>().Relay();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Bumpers = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("bouncer_evil", "SetFire", o =>
        {
            o.GetComponent<Bumper>().SetEvil(true);
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("bouncer_normal", "SetNormal", o =>
        {
            o.GetComponent<Bumper>().SetEvil(false);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Item = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("item_pickup", "PickUp", o =>
        {
            var ip = o.GetComponentInChildren<CollectableItemPickup>();
            ip.canPickupTime = 0;
            ip.DoPickupInstant();
        }))
    ]);
    
    public static readonly List<EventReceiverType> LifebloodCocoons = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("lifeblood_get", "Collect", o =>
        {
            foreach (var _ in o.GetComponentsInChildren<HealthFlyer>(true)) GameManager.instance.AddBlueHealthQueued();
        }))
    ]);
    
    public static readonly List<EventReceiverType> CameraShaker = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("camera_shake", "Shake", o =>
        {
            o.GetComponent<CameraShaker>().Shake();
        }))
    ]);
    
    public static readonly List<EventReceiverType> TimeSlower = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_timechange", "SlowTime", o =>
        {
            o.GetComponent<TimeSlower>().SlowTime();
        }))
    ]);
    
    public static readonly List<EventReceiverType> ObjectSpinner = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("spinner_reverse", "Reverse", o =>
        {
            o.GetComponent<ObjectSpinner>().speed *= -1;
        }))
    ]);
    
    public static readonly List<EventReceiverType> WalkTarget = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("start_walk", "Start", o =>
        {
            o.GetComponent<WalkTarget>().StartWalk();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("end_walk", "Cancel", o =>
        {
            o.GetComponent<WalkTarget>().StopWalk();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Trap = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("activate_trap", "Activate", o =>
        {
            var fsm = o.LocateMyFSM("Control") ?? o.LocateMyFSM("FSM");
            fsm.SendEvent("ACTIVATE");
            fsm.SendEvent("TRAP");
            fsm.SendEvent("ROLL");
            fsm.SendEvent("ATTACK");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Gates = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("gate_open", "Open", o =>
        {
            o.GetComponent<Gate>()?.Open();
        }))
    ]);
    
    public static readonly List<EventReceiverType> AnimPlayer = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("play_anim", "Play", o =>
        {
            o.GetComponent<PlayerAnimPlayer>().Play();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("stop_anim", "Stop", o =>
        {
            o.GetComponent<PlayerAnimPlayer>().Stop();
        }))
    ]);
    
    public static readonly List<EventReceiverType> TeleportPoint = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_tp", "Teleport", o =>
        {
            HeroController.instance.transform.position = o.transform.position;
        }))
    ]);
    
    public static readonly List<EventReceiverType> CloseableGates = GroupUtils.Merge(Gates, [
        EventManager.RegisterReceiverType(new EventReceiverType("gate_close", "Close", o =>
        {
            o.GetComponent<Gate>().Close();
        }))
    ]);
    
    public static readonly List<EventReceiverType> BattleGate = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("bone_gate_close", "Close", o =>
        {
            o.GetComponent<PlayMakerFSM>().SendEvent("BG CLOSE");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("bone_gate_open", "Open", o =>
        {
            o.GetComponent<PlayMakerFSM>().SendEvent("BG OPEN");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Particles = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("confetti_burst", "Burst", (o, b) =>
        {
            o.ApplyToAllComponents<ParticleSystem>(ps => 
                ps.Emit(Mathf.RoundToInt(b?.GetVariable<float>("Count", 200) ?? 200)));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("particle_play", "Play", o =>
        {
            o.ApplyToAllComponents<ParticleSystem>(ps => ps.Play());
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("particle_pause", "Pause", o =>
        {
            o.ApplyToAllComponents<ParticleSystem>(ps => ps.Pause());
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("particle_stop", "Stop", o =>
        {
            o.ApplyToAllComponents<ParticleSystem>(ps => ps.Stop());
        }))
    ]);
    
    public static readonly List<EventReceiverType> Grass = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("grass_burst", "Burst", (o, b) =>
        {
            o.GetComponentInChildren<ParticleSystem>()
                .Emit(Mathf.RoundToInt(b?.GetVariable<float>("Count", 20) ?? 20));
        }))
    ]);
    
    public static readonly List<EventReceiverType> Displayable = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("display_text", "Show", o =>
        {
            o.GetComponent<IDisplayable>().Display();
        }))
    ]);
    
    public static readonly List<EventReceiverType> FleaCounter = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("increment_score", "Increment", o =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().Increment();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("decrement_score", "Decrement", o =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().Decrement();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("show_score", "ShowTitle", o =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().Announce();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("reset_score", "Reset", o =>
        {
            o.GetComponent<MiscFixers.CustomFleaCounter>().Reset();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("set_score", "Set", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<MiscFixers.CustomFleaCounter>().SetValue(b.GetVariable<float>("New Value"));
        }))
    ]);
    
    public static readonly List<EventReceiverType> Txt = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("txt_set_text", "SetText", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<CustomText>().SetText(b.GetVariable<string>("New Value"));
        }))
    ]);
    
    public static readonly List<EventReceiverType> Playable = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("start_play", "Play", o =>
        {
            o.GetComponent<IPlayable>().Play();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("stop_play", "Pause", o =>
        {
            o.GetComponent<IPlayable>().Pause();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("reset_play", "Reset", o =>
        {
            o.GetComponent<IPlayable>().Reset();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Png = GroupUtils.Merge(Playable, [
        EventManager.RegisterReceiverType(new EventReceiverType("png_flip_x", "FlipX", o =>
        {
            o.transform.SetScaleX(-o.transform.GetScaleX());
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("png_flip_y", "FlipY", o =>
        {
            o.transform.SetScaleY(-o.transform.GetScaleY());
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("png_set_width", "SetWidth", (o, b) =>
        {
            if (b == null) return;
            o.transform.SetScaleX(b.GetVariable<float>("New Width", 1));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("png_set_height", "SetHeight", (o, b) =>
        {
            if (b == null) return;
            o.transform.SetScaleY(b.GetVariable<float>("New Height", 1));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("png_set_frame", "SetFrame", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<PngObject>().SetFrame(Mathf.RoundToInt(b.GetVariable<float>("New Frame", 1)));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("png_reverse", "Reverse", o =>
        {
            o.GetComponent<PngObject>().Reverse();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("png_set_fps", "SetFPS", (o, b) =>
        {
            if (b == null) return;
            var png = o.GetComponentInChildren<PngObject>();
            var val = b.GetVariable<float>("New FPS", 1);
            if (val == 0) png.frameTime = 0;
            else png.frameTime = 1 / Mathf.Max(0.01f, val);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Wav = GroupUtils.Merge(Playable, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_volume", "SetVolume", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<WavObject>().Volume = b.GetVariable<float>("New Volume");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("set_pitch", "SetPitch", (o, b) =>
        {
            if (b == null) return;
            o.GetComponent<WavObject>().pitch = b.GetVariable<float>("New Pitch");
        }))
    ]);
    
    public static readonly List<EventReceiverType> PlayerHooks = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("damage_player", "Damage", PlayerHook.DamagePlayer)),
        EventManager.RegisterReceiverType(new EventReceiverType("hazard_player", "HazardDamage", PlayerHook.HazardDamagePlayer)),
        EventManager.RegisterReceiverType(new EventReceiverType("kill_player", "Kill", PlayerHook.KillPlayer)),
        EventManager.RegisterReceiverType(new EventReceiverType("silk_player", "GiveSilk", _ =>
        {
            PlayerHook.GiveSilk();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("full_silk_player", "MaxSilk", _ =>
        {
            PlayerHook.MaxSilk();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("unsilk_player", "TakeSilk", _ =>
        {
            PlayerHook.TakeSilk();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("no_silk_player", "ClearSilk", _ =>
        {
            PlayerHook.ClearSilk();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("heal_player", "Heal", _ =>
        {
            PlayerHook.HealPlayer();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("full_heal_player", "FullHeal", _ =>
        {
            PlayerHook.FullHealPlayer();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("disable_vignette", "VignetteOff", _ =>
        {
            PlayerHook.DisableVignette();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("enable_vignette", "VignetteOn", _ =>
        {
            PlayerHook.EnableVignette();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Duplicator = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("duplicate", "SpawnObject", o =>
        {
            o.GetComponent<ObjectDuplicator>().Duplicate();
        }))
    ]);
    
    public static readonly List<EventReceiverType> HazardRespawn = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_spawn", "SetSpawn", o =>
        {
            PlayerData.instance.SetHazardRespawn(o.GetComponent<HazardRespawnMarker>());
        }))
    ]);
    
    public static readonly List<EventReceiverType> Respawn = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("set_bench_spawn", "SetSpawn", o =>
        {
            PlayerData.instance.SetBenchRespawn(
                o.GetComponent<RespawnMarker>(), 
                GameManager.instance.sceneName, 
                0);
        }))
    ]);
    
    public static readonly List<EventReceiverType> ObjectAnchor = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("anchor_reset", "Reset", o =>
        {
            o.GetComponent<ObjectAnchor>().Reset();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("anchor_stop", "StopMoving", o =>
        {
            o.GetComponent<ObjectAnchor>().moving = false;
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("anchor_start", "StartMoving", o =>
        {
            o.GetComponent<ObjectAnchor>().moving = true;
        }))
    ]);
    
    public static readonly List<EventReceiverType> ObjectMover = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("mover_move", "Move", (o, b) =>
        {
            o.GetComponent<ObjectMover>().Move(
                b?.GetVariable<float>("Extra X") ?? 0,
                b?.GetVariable<float>("Extra Y") ?? 0,
                b?.GetVariable<float>("Extra Rot") ?? 0);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Relay = [
        EventManager.RegisterReceiverType(new EventReceiverType("do_relay", "Call", o =>
        {
            o.GetComponent<Relay>().DoRelay();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("relay_off", "Disable", o =>
        {
            o.GetComponent<Relay>().DisableRelay();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("relay_on", "Enable", o =>
        {
            o.GetComponent<Relay>().EnableRelay();
        }))
    ];
    
    public static readonly List<EventReceiverType> Enemies = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("enemy_die", "Die", o =>
        {
            var hm = o.GetComponentInChildren<HealthManager>();
            if (!hm)
            {
                var eh = o.GetComponent<EnemyHook>();
                if (!eh) return;
                if (!eh.hm) eh.DoCheck();
                hm = eh.hm;
            }
            if (!hm) return;
            var dm = hm.gameObject.GetOrAddComponent<EnemyFixers.DeathMarker>();
            if (Time.time - dm.time < 0.1f) return;
            dm.time = Time.time;
            hm.TakeDamage(new HitInstance
            {
                Source = o,
                AttackType = AttackTypes.Generic,
                NailElement = NailElements.None,
                DamageDealt = 999999999,
                ToolDamageFlags = ToolDamageFlags.None,
                SpecialType = SpecialTypes.None,
                SlashEffectOverrides = [],
                IgnoreInvulnerable = true,
                HitEffectsType = EnemyHitEffectsProfile.EffectsTypes.Minimal,
                SilkGeneration = HitSilkGeneration.None,
                Multiplier = 1
            });
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("enemy_invul", "MakeInvulnerable", o =>
        {
            var hm = o.GetComponentInChildren<HealthManager>();
            if (!hm)
            {
                var eh = o.GetComponent<EnemyHook>();
                if (!eh) return;
                if (!eh.hm) eh.DoCheck();
                hm = eh.hm;
            }
            if (!hm) return;
            hm.gameObject.GetOrAddComponent<ConfigGroup.EnemyInvulnerabilityMarker>();
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("enemy_vul", "MakeVulnerable", o =>
        {
            var hm = o.GetComponentInChildren<HealthManager>();
            if (!hm)
            {
                var eh = o.GetComponent<EnemyHook>();
                if (!eh) return;
                if (!eh.hm) eh.DoCheck();
                hm = eh.hm;
            }
            if (!hm) return;
            hm.gameObject.RemoveComponent<ConfigGroup.EnemyInvulnerabilityMarker>();
        }))
    ]);
    
    public static readonly List<EventReceiverType> EnemyHook = GroupUtils.Merge(Enemies, [
        EventManager.RegisterReceiverType(new EventReceiverType("enemy_hook_set", "SetEnemy", (o, b) =>
        {
            var eh = o.GetComponent<EnemyHook>();
            if (!eh) return;
            var hm = b.GetVariable<HealthManager>("New Enemy");
            eh.Set(hm);
        }))
    ]);
    
    public static readonly List<EventReceiverType> FourthChorus = GroupUtils.Merge(Enemies, [
        EventManager.RegisterReceiverType(new EventReceiverType("disable_chorus_plats", "RemovePlats", o =>
        {
            var pl = o.GetComponent<EnemyFixers.FourthChorus>().plats;
            if (pl) pl.SetActive(false);
        }))
    ]);
    
    public static readonly List<EventReceiverType> Garpid = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("garpid_attack", "Attack", o =>
        {
            o.LocateMyFSM("Control").SendEvent("ALERT");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Wakeable = GroupUtils.Merge(Enemies, [
        EventManager.RegisterReceiverType(new EventReceiverType("enemy_wake", "Wake", o =>
        {
            o.GetComponent<EnemyFixers.Wakeable>().DoWake();
        }))
    ]);
    
    public static readonly List<EventReceiverType> Crawfather = GroupUtils.Merge(Wakeable, [
        EventManager.RegisterReceiverType(new EventReceiverType("crawfather_crowd_roar", "CrowdRoar", o =>
        {
            o.LocateMyFSM("Control").SendEvent("CROWD ROAR");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("crawfather_crowd_idle", "CrowdIdle", o =>
        {
            o.LocateMyFSM("Control").SendEvent("CROWD IDLE");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Binoculars = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("start_using", "StartUsing", o =>
        {
            o.GetComponent<Binoculars>().StartUsing();
        }))
    ]);
    
    public static readonly List<EventReceiverType> SpikeBall = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("swing_1", "Swing", o =>
        {
            o.LocateMyFSM("Control").SendEvent("TRAP");
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("swing_2", "SwingTwice", o =>
        {
            o.LocateMyFSM("Control").SendEvent("TRAP DOUBLE");
        }))
    ]);
    
    public static readonly List<EventReceiverType> Colourer = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_colour", "Colour", (o, b) =>
        {
            o.GetComponent<ObjectColourer>().Apply(Mathf.Max(0, b?.GetVariable<float>("Fade Time") ?? 0));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("do_colour_dynamic", "DynamicColour", (o, b) =>
        {
            o.GetComponent<ObjectColourer>().Apply(
                Mathf.Max(0, b.GetVariable<float>("Fade Time")),
                new Color(
                    b.GetVariable<float>("R", 1), 
                    b.GetVariable<float>("G", 1), 
                    b.GetVariable<float>("B", 1), 
                    b.GetVariable<float>("A", 1))
            );
        }))
    ]);
    
    public static readonly List<EventReceiverType> HueShifter = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_colour_hue", "Colour", (o, b) =>
        {
            o.GetComponent<HueShifter>().Apply(Mathf.Max(0, b?.GetVariable<float>("Fade Time") ?? 0));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("do_colour_dynamic_hue", "DynamicColour", (o, b) =>
        {
            o.GetComponent<HueShifter>().Apply(
                Mathf.Max(0, b.GetVariable<float>("Fade Time")),
                b.GetVariable<float>("H", 1),
                b.GetVariable<float>("S", 1),
                b.GetVariable<float>("B", 1),
                b.GetVariable<float>("C", 1)
            );
        }))
    ]);
    
    public static readonly List<EventReceiverType> ColourerHsv = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("do_colour_hsv", "Colour", (o, b) =>
        {
            o.GetComponent<ObjectColourerHsv>().Apply(Mathf.Max(0, b?.GetVariable<float>("Fade Time") ?? 0));
        })),
        EventManager.RegisterReceiverType(new EventReceiverType("do_colour_dynamic_hsv", "DynamicColour", (o, b) =>
        {
            o.GetComponent<ObjectColourerHsv>().Apply(
                Mathf.Max(0, b.GetVariable<float>("Fade Time")),
                new Color(
                    b.GetVariable<float>("H", 1), 
                    b.GetVariable<float>("S", 1), 
                    b.GetVariable<float>("V", 1))
            );
        }))
    ]);
    
    public static readonly List<EventReceiverType> Transitions = GroupUtils.Merge(Generic, [
        EventManager.RegisterReceiverType(new EventReceiverType("transition", "Transition", o =>
        {
            ArchitectPlugin.Instance.StartCoroutine(Transition(o));
        }))
    ]);

    private static IEnumerator Transition(GameObject o)
    {
        var tp = o.GetComponent<TransitionPoint>();

        var wasADoor = tp.isADoor;
        tp.isADoor = false;
        yield return HeroController.instance.FreeControl();
        tp.OnTriggerEnter2D(HeroController.instance.GetComponent<Collider2D>());
        if (wasADoor) tp.isADoor = true;
    }
}