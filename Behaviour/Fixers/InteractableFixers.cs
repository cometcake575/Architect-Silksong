using System;
using System.Linq;
using Architect.Behaviour.Utility;
using Architect.Events;
using Architect.Utils;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace Architect.Behaviour.Fixers;

public static class InteractableFixers
{
    public static void Init()
    {
        typeof(AnimatorControlSequence).Hook(nameof(AnimatorControlSequence.PlayAnimatorFromStart),
            (Action<AnimatorControlSequence> orig, AnimatorControlSequence self) =>
            {
                if (!self.animator) return;
                orig(self);
            });
    }
    
    public static void FixMarchPlate(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");

        var activated = fsm.GetState("Activate Device");
        activated.DisableAction(0);
        
        activated.AddAction(() => obj.BroadcastEvent("OnActivate"), 0);
    }
    
    public static void FixSlabPlate(GameObject obj)
    {
        var plate = obj.GetComponent<TrapPressurePlate>();
        plate.OnPressed.AddListener(() => obj.BroadcastEvent("OnActivate"));
    }

    public static void FixLever(GameObject obj)
    {
        obj.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
        {
            if (!value) return;
            EventManager.BroadcastEvent(obj, "OnPull");
            EventManager.BroadcastEvent(obj, "LoadedPulled");
        };
    }

    public static void FixTrapWire(GameObject obj)
    {
        obj.LocateMyFSM("Control").GetState("Snap").AddAction(() => obj.BroadcastEvent("OnActivate"), 0);
    }

    public static void FixCogLever(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Activate").AddAction(() =>
        {
            obj.BroadcastEvent("OnPull");
            obj.BroadcastEvent("LoadedPulled");
        });
        fsm.GetState("Open Mechanism").AddAction(() =>
        {
            obj.BroadcastEvent("OnPull");
            obj.BroadcastEvent("FirstPulled");
        });
    }

    public static void FixReusableCogLever(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Hit").AddAction(() =>
        {
            obj.BroadcastEvent("OnActivate");
        });
    }

    public static void FixCogLeverPreload(GameObject obj)
    {
        obj.transform.GetChild(3).SetAsFirstSibling();
        obj.transform.GetChild(2).gameObject.SetActive(false);
        obj.transform.GetChild(4).gameObject.SetActive(false);
    }

    public static void FixButtonPreload(GameObject obj)
    {
        obj.transform.GetChild(0).gameObject.SetActive(false);
    }

    public static void FixButton(GameObject obj)
    {
        var plate = obj.GetComponent<PersistentPressurePlate>();
        
        plate.OnActivate.AddListener(() =>
        {
            obj.BroadcastEvent("OnPress");
            obj.BroadcastEvent("FirstPress");
        });
        
        plate.OnActivated.AddListener(() =>
        {
            obj.BroadcastEvent("OnPress");
            obj.BroadcastEvent("LoadedPressed");
        });
    }

    public static void FixCoralNut(GameObject obj)
    {
        obj.AddComponent<CoralNut>();
    }

    private class CoralNut : MonoBehaviour
    {
        private void OnEnable()
        {
            GetComponent<CircleCollider2D>().enabled = true;
        }
    }

    public static void FixActivator(GameObject obj)
    {
        var activator = obj.GetComponent<TimedActivator>();
        activator.OnActivated.AddListener(() => obj.BroadcastEvent("OnActivate"));
        activator.OnDeactivate.AddListener(() => obj.BroadcastEvent("OnDeactivate"));
    }

    public static void FixReusableLever(GameObject obj)
    {
        obj.LocateMyFSM("Control Lever").GetState("Hit Effect").AddAction(() =>
        {
            obj.BroadcastEvent("OnActivate");
        }, 0);
    }

    public static void FixCloverStatue(GameObject obj)
    {
        obj.LocateMyFSM("Control").GetState("Break").AddAction(() => obj.BroadcastEvent("OnActivate"), 0);
    }

    public static void FixSlabBlade(GameObject obj)
    {
        obj.transform.GetChild(2).gameObject.SetActive(false);
    }

    public static void FixSpikeBall(GameObject obj)
    {
        obj.transform.GetChild(1).GetChild(1).SetAsFirstSibling();
    }

    public static void FixGong(GameObject obj)
    {
        var activator = obj.GetComponentInChildren<TinkEffect>();
        activator.OnTinked.AddListener(() => obj.BroadcastEvent("OnActivate"));
        
        obj.GetComponentInChildren<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
    }

    public static void FixSilkLever(GameObject obj)
    {
        obj.transform.SetPositionZ(-0.15f);
        obj.transform.SetRotation2D(4.8057f);
        obj.transform.GetChild(0).gameObject.SetActive(false);
    }

    public static void FixDialDoor(GameObject obj)
    {
        for (var i = 4; i <= 8; i++) obj.transform.GetChild(i).gameObject.SetActive(false);
        obj.RemoveComponentsInChildren<CameraLockArea>();
        obj.transform.GetChild(0).SetRotation2D(0);
        obj.transform.GetChild(1).SetRotation2D(0);
    }

    public static void FixDialDoorRot(GameObject obj, float rot)
    {
        obj.AddComponent<DialDoor>().rot = rot;
    }

    public class DialDoor : MonoBehaviour
    {
        public float rot;
        private bool _started;
        
        private void Update()
        {
            if (_started) return;
            _started = true;
            GetComponent<DialDoorBridge>().SetInitialRotation(rot % 180 == 0);
        }
    }

    public static void FixShakraPole(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        var idle = fsm.GetState("Idle");
        idle.transitions = idle.transitions.Where(o => o.EventName == "HIT").ToArray();
        var hit = fsm.GetState("Hit");
        hit.transitions[0].toState = "Idle";
        hit.transitions[0].toFsmState = idle;
        hit.AddAction(() => obj.BroadcastEvent("OnActivate"));
    }

    public static void FixSilkVinesPreload(GameObject obj)
    {
        obj.RemoveComponent<DeactivateIfPlayerdataTrue>();
        obj.transform.SetPositionZ(0);
        obj.transform.GetChild(0).gameObject.SetActive(false);
        obj.transform.GetChild(2).GetChild(0).GetChild(0).gameObject.RemoveComponent<SilkPusher>();
        obj.transform.GetChild(2).GetChild(0).GetChild(0).gameObject.RemoveComponent<PolygonCollider2D>();
        obj.transform.GetChild(2).GetChild(0).gameObject.layer = LayerMask.NameToLayer("Terrain");
        obj.transform.GetChild(2).GetChild(0).GetComponent<PolygonCollider2D>().isTrigger = false;
        obj.transform.GetChild(2).GetChild(0).gameObject.AddComponent<SteepSlope>();
        for (var i = 1; i <= 4; i++) obj.transform.GetChild(2).GetChild(i).gameObject.SetActive(false);
    }

    public static void FixSilkVines(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Destroy").AddAction(() =>
        {
            obj.BroadcastEvent("OnBreak");
            obj.BroadcastEvent("FirstBreak");
        }, 0);
        obj.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
        {
            if (!value) return;
            EventManager.BroadcastEvent(obj, "OnBreak");
            EventManager.BroadcastEvent(obj, "LoadedBroken");
        };

        var vine = obj.transform.GetChild(2).GetChild(0).gameObject.LocateMyFSM("thick_silk_vine");
        vine.fsmTemplate = null;
        vine.GetState("Hit Check").AddAction(() => obj.BroadcastEvent("OnHit"), 0);
        var pc = obj.transform.GetChild(2).GetChild(0).GetComponent<PolygonCollider2D>();
        vine.GetState("Break").AddAction(() =>
        {
            pc.enabled = false;
            obj.BroadcastEvent("OnTempBreak");
        }, 0);
        vine.GetState("Reform").AddAction(() => pc.enabled = true, 0);
    }

    public static void FixExplodingWallPreload(GameObject obj)
    {
        obj.transform.Find("CamLock").gameObject.SetActive(false);
        for (var i = 0; i <= 2; i++) obj.transform.Find("wall2").GetChild(i).gameObject.SetActive(false);
        for (var i = 0; i <= 5; i++) obj.transform.Find("wall3").GetChild(i).gameObject.SetActive(false);
    }

    public static void FixExplodingWall(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Set PD 2").AddAction(() => fsm.SendEvent("FINISHED"), 1);
        fsm.GetState("Explode").AddAction(() =>
        {
            obj.BroadcastEvent("OnBreak");
            obj.BroadcastEvent("FirstBreak");
        }, 0);
        
        obj.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
        {
            if (!value) return;
            EventManager.BroadcastEvent(obj, "OnBreak");
            EventManager.BroadcastEvent(obj, "LoadedBroken");
        };
    }

    public static void FixFallingRock(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Explode").AddAction(() =>
        {
            obj.BroadcastEvent("OnBreak");
            obj.BroadcastEvent("FirstBreak");
        }, 0);
        
        obj.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
        {
            if (!value) return;
            EventManager.BroadcastEvent(obj, "OnBreak");
            EventManager.BroadcastEvent(obj, "LoadedBroken");
        };
    }

    public static void FixBindSource(GameObject obj)
    {
        obj.transform.Find("Crest Rune").gameObject.SetActive(false);
        obj.transform.Find("Bind Flash").gameObject.SetActive(false);
        obj.transform.Find("Crest Figure").gameObject.SetActive(false);

        var bc2d = obj.GetComponent<BoxCollider2D>();
        bc2d.size = new Vector2(3, 3);
        bc2d.offset = Vector2.zero;

        var fsm = obj.LocateMyFSM("Control");
        
        fsm.GetState("Check Unlocked").AddAction(() => fsm.SendEvent("FINISHED"), 0);
        fsm.GetState("Crest Msg").DisableAction(0);
        fsm.fsm.globalTransitions = [];
        
        fsm.GetState("Bind Burst").AddAction(() => obj.BroadcastEvent("OnBind"), 0);
        fsm.GetState("Final Bind Burst").AddAction(() => obj.BroadcastEvent("OnFinalBind"), 0);

        obj.AddComponent<BindSource>().fsm = fsm;
    }
    
    public static void FixBindSourceStand(GameObject obj)
    {
        obj.transform.GetChild(7).gameObject.SetActive(false);
        obj.transform.GetChild(8).gameObject.SetActive(false);
        obj.transform.GetChild(16).gameObject.SetActive(false);
        
        var bc2d = obj.GetComponent<BoxCollider2D>();
        bc2d.size = new Vector2(3, 3);
        bc2d.offset = Vector2.zero;
        
        var fsm = obj.LocateMyFSM("Inspection");
        
        fsm.GetState("Collected Check").AddAction(() => fsm.SendEvent("FINISHED"), 0);
        fsm.GetState("Msg Type?").AddAction(() => fsm.SendEvent("ITEM"), 1);
        fsm.GetState("Item Msg").AddAction(() => fsm.SendEvent("GET ITEM MSG END"), 0);
        
        fsm.GetState("End").DisableAction(4);
        
        fsm.GetState("Bind Burst").AddAction(() => obj.BroadcastEvent("OnFinalBind"), 0);
        
        obj.AddComponent<BindSourceStand>().fsm = fsm;
    }

    public class BindSource : MonoBehaviour
    {
        public string sceneId = "Tut_01";
        public string doorId = "top1";
        public int bindCount = 3;

        public PlayMakerFSM fsm;
        
        public void Start()
        {
            var rs = (BeginSceneTransition)fsm.GetState("Reload Scene").actions[3];
            rs.sceneName = sceneId;
            rs.entryGateName = doorId;

            fsm.FsmVariables.FindFsmInt("Binds").Value = bindCount;
        }
    }

    public class BindSourceStand : MiscFixers.Npc
    {
        public PlayMakerFSM fsm;
        
        public void Start()
        {
            var dialogue = (RunDialogue)fsm.GetState("Weaver Dialogue").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("Dialogue End").AddAction(() => gameObject.BroadcastEvent("OnFinishTalk"), 0);
        }
    }

    public static void FixBoneCarriage(GameObject obj)
    {
        for (var i = 1; i <= 10; i++) obj.transform.GetChild(i).gameObject.SetActive(false);
        var lift = obj.transform.GetChild(0);
        lift.localPosition = Vector3.zero;
        lift.SetPositionZ(-0.03f);
        
        lift.gameObject.AddComponent<BoneCarriage>().ml = lift.GetComponent<ManualLift>();
    }

    public class BoneCarriage : PreviewableBehaviour
    {
        public Vector3 startPos;
        public Vector3 leftOffset;
        public Vector3 rightOffset;

        public ManualLift ml;
        
        public void Start()
        {
            if (!ml) return;
            
            ml.leftTargetPos = startPos + leftOffset;
            ml.rightTargetPos = startPos + rightOffset;
        }
    }
}