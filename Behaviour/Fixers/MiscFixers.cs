using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using Architect.Behaviour.Custom;
using Architect.Behaviour.Utility;
using Architect.Content.Preloads;
using Architect.Editor;
using Architect.Events.Blocks;
using Architect.Events.Blocks.Operators;
using Architect.Objects.Placeable;
using Architect.Placements;
using Architect.Utils;
using GlobalSettings;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using MonoMod.RuntimeDetour;
using TeamCherry.Localization;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Architect.Behaviour.Fixers;

public static class MiscFixers
{
    public static Material SpriteMaterial;
    public static Material ScreenHazeMaterial;

    public static void Init()
    {
        PreloadManager.RegisterPreload(new BasicPreload(
            "Tut_02", "bone_plat_01", o =>
            {
                SpriteMaterial = o.GetComponent<SpriteRenderer>().material;
            }));
        PreloadManager.RegisterPreload(new BasicPreload(
            "Belltown", "Mapper Control/Mapper Scenery/Mapper_lamp/lamp/lamp/grey_halfway_lamp_single_breakable_bell (1)/lamp/Active/haze2 (1)", o =>
            {
                ScreenHazeMaterial = o.GetComponent<SpriteRenderer>().material;
            }));

        // Custom bench fix - if the bench was determined to be invalid, override it and use the saved data anyway
        // Fallback to first hazard respawn point
        #region Bench fixes
        typeof(GameManager).Hook("GetRespawnInfo",
            (GetRespawnInfo orig, GameManager self, out string scene, out string marker) =>
            {
                var savedRespawnScene = self.playerData.respawnScene;
                var savedRespawnMarker = self.playerData.respawnMarkerName;

                if (!string.IsNullOrEmpty(self.playerData.tempRespawnMarker))
                {
                    self.playerData.tempRespawnMarker = "Dummy";
                }

                orig(self, out scene, out marker);

                if (string.IsNullOrEmpty(self.playerData.tempRespawnMarker))
                {
                    scene = savedRespawnScene;
                    marker = savedRespawnMarker;
                }
            });
        
        typeof(GameManager).Hook("FindEntryPoint",
            (Func<GameManager, string, Scene, Vector2?> orig, GameManager self, string name, Scene scene) =>
            {
                if (EditManager.LoadPos) return EditManager.PosToLoad;
                var point = orig(self, name, scene);
                if (!point.HasValue)
                {
                    var hrm = SceneManager.GetActiveScene().GetRootGameObjects()
                        .SelectMany(obj => obj.GetComponentsInChildren<HazardRespawnMarker>(true))
                        .FirstOrDefault();
                    if (!hrm) return null;
                    return hrm.transform.position;
                }

                return point;
            });

        typeof(HeroController).Hook(nameof(HeroController.LocateSpawnPoint),
            (Func<HeroController, Transform> orig, HeroController self) =>
            {
                var point = orig(self);
                if (!point)
                {
                    var hrm = SceneManager.GetActiveScene().GetRootGameObjects()
                        .SelectMany(obj => obj.GetComponentsInChildren<HazardRespawnMarker>(true))
                        .FirstOrDefault();
                    return hrm ? hrm.transform : null;
                }

                return point;
            });

        #endregion
        
        #region Mask fix
        typeof(GameCameras).Hook(nameof(GameCameras.Start), 
            (Action<GameCameras> orig, GameCameras self) =>
            {
                orig(self);
                
                var health1Go = self.hudCamera.transform
                    .Find("In-game")
                    .Find("Anchor TL")
                    .Find("Hud Canvas Offset")
                    .Find("Hud Canvas")
                    .Find("Health")
                    .Find("Health 2+").gameObject;
                
                // Adds 90 extra masks for 100 total
                for (var i = 0; i < 90; i++)
                {
                    // 10 masks already exist with numbers 1 - 10, so we add 11 to i for our custom number
                    var num = 11 + i;
                    if (health1Go.transform.parent.Find($"Health {num}"))
                    {
                        // Masks are already added
                        continue;
                    }
                    
                    var healthGo = Object.Instantiate(health1Go, health1Go.transform.parent);
                    // Set health number
                    healthGo.LocateMyFSM("health_display").FsmVariables.FindFsmInt("Health Number").Value = num;
                    
                    // Set position
                    var indexInRow = num - 1;
                    var xPos = -10.32f + 0.94f * indexInRow;
                    healthGo.transform.localPosition = new Vector3(xPos, 7.7f, -2);
                }
            });
        #endregion
        
        typeof(WeaverLift).Hook(nameof(WeaverLift.Teleport),
            (Action<WeaverLift> orig, WeaverLift self) =>
            {
                orig(self);
                self.gameObject.BroadcastEvent("OnActivate");
            });
        
        typeof(BasicNPC).Hook(nameof(BasicNPC.OnEndDialogue),
            (Action<BasicNPC> orig, BasicNPC self) =>
            {
                self.gameObject.BroadcastEvent("OnFinish");
                orig(self);
            });
        
        typeof(MatchHeroFacing).Hook(nameof(MatchHeroFacing.DoMatch),
            (Action<MatchHeroFacing> orig, MatchHeroFacing self) =>
            {
                if (PreloadManager.HasPreloaded) orig(self);
            });

        typeof(LocalisedString).Hook(nameof(LocalisedString.ToString),
            (ToStringOrig orig, ref LocalisedString self, bool allowBlankText) =>
            {
                return self.Sheet switch
                {
                    "ArchitectMod" => SubstituteVars(self.Key),
                    "ArchitectMap" => GlobalArchitectData.Instance.MapLabel,
                    _ => orig(ref self, allowBlankText)
                };
            }, typeof(bool));
        
        typeof(Language).Hook(nameof(Language.Get),
            (Func<string, string, string> orig, string key, string sheetTitle) =>
                key.StartsWith("ArchitectMod_") ? SubstituteVars(key[13..]) : orig(key, sheetTitle),
            typeof(string), typeof(string));

        typeof(DialogueBox).Hook(nameof(DialogueBox.ParseTextForDialogueLines),
            (Func<string, List<DialogueBox.DialogueLine>> orig, string text) =>
            {
                var lines = orig(Regex.Replace(text.Replace("<br>", "\n"),
                    @"<(?!hpage|page\b)(.*?)>", match =>
                    {
                        var originalTag = match.Groups[1].Value;
                        return $"%1open{originalTag}%2close";
                    }));

                return lines.Select(line => new DialogueBox.DialogueLine
                {
                    IsPlayer = line.IsPlayer,
                    Text = line.Text.Replace("%1open", "<").Replace("%2close", ">"),
                    Event = line.Event
                }).ToList();
            });

        typeof(CustomSceneManager).Hook(nameof(CustomSceneManager.UpdateAppearanceRegion),
            (Action<CustomSceneManager, bool> orig, CustomSceneManager self, bool forceImmediate) =>
            {
                try
                {
                    orig(self, forceImmediate);
                } catch (ArgumentNullException) { } catch (NullReferenceException) { }
            });

        typeof(SimpleCounter).Hook(nameof(SimpleCounter.Start),
            (Action<SimpleCounter> orig, SimpleCounter self) =>
            {
                if (self.GetComponent<CustomFleaCounter>()) return;
                orig(self);
            });

        _ = new Hook(typeof(tk2dSprite).GetProperty("color")!.GetSetMethod(),
            (Action<tk2dSprite, Color> orig, tk2dSprite self, Color color) =>
            {
                var cl = self.GetComponentInParent<ColorLock>();
                if (cl && cl.enabled) return;
                orig(self, color);
            });

        _ = new Hook(typeof(SpriteRenderer).GetProperty("color")!.GetSetMethod(),
            (Action<SpriteRenderer, Color> orig, SpriteRenderer self, Color color) =>
            {
                var cl = self.GetComponentInParent<ColorLock>();
                if (cl && cl.enabled) return;
                orig(self, color);
            });

        HookUtils.OnFsmAwake += fsm =>
        {
            if (fsm.name == "door_act3_wakeUp") fsm.GetState("Init").DisableAction(1);
            if (EditManager.IsEditing && fsm.FsmName == "Detect Grab" && fsm.name == "Tendril") 
                fsm.gameObject.SetActive(false);
        };

        _ = new Hook(typeof(MaggotRegion).GetProperty(nameof(MaggotRegion.IsActive))!.GetGetMethod(),
            (Func<MaggotRegion, bool> orig, MaggotRegion self) =>
            {
                var water = self.GetComponent<Water>();
                return water ? water.maggot : orig(self);
            });

        _ = new Hook(typeof(AbyssWater).GetProperty(nameof(AbyssWater.IsActive),
                BindingFlags.NonPublic | BindingFlags.Instance)!.GetGetMethod(true),
            (Func<AbyssWater, bool> orig, AbyssWater self) =>
            {
                var water = self.GetComponent<Water>();
                return water ? water.abyss : orig(self);
            });
        
        typeof(GameManager).Hook("EnterHero", OnSceneLoad);

        _ = new Hook(typeof(SaltWater).GetProperty(nameof(SaltWater.IsActive))!.GetGetMethod(),
            (Func<SaltWater, bool> orig, SaltWater self) =>
            {
                var water = self.GetComponent<Water>();
                return water ? water.salty : orig(self);
            });

        _ = new Hook(typeof(SurfaceWaterRegion).GetProperty(nameof(SurfaceWaterRegion.HeroSurfaceY))!.GetGetMethod(),
            (Func<SurfaceWaterRegion, float> orig, SurfaceWaterRegion self) =>
            {
                var water = self.GetComponent<Water>();
                return water ? water.heroSurfaceY : orig(self);
            });
    }

    private static void OnSceneLoad(Action<GameManager> orig, GameManager self)
    {
        orig(self);
        if (self.entryGateName == "door_fastTravelExit" && !PlayerData.instance.defeatedBellBeast)
            ToolItemManager._activeState = ToolsActiveStates.Active;
    }

    public static string SubstituteVars(string txt)
    {
        return Regex.Replace(txt, @"\[\[(.*?)\]\]", match =>
        {
            var key = match.Groups[1].Value;
            return StringVarBlock.GetVar(key);
        });
    }

    public class ColorLock : MonoBehaviour
    {
        public bool permanent;
    }

    private delegate string ToStringOrig(ref LocalisedString self, bool allowBlankText);
    
    public delegate void GetRespawnInfo(GameManager self, out string a, out string b);
    
    public static void FixTollBench(GameObject obj)
    {
        obj.transform.GetChild(3).GetChild(1).GetChild(2).GetChild(0)
            .gameObject.AddComponent<PlaceableObject.SpriteSource>();
        Object.DestroyImmediate(obj.transform.GetChild(4).GetChild(2).gameObject);
        obj.AddComponent<CustomBench>();
    }
    
    public static void FixBench(GameObject obj)
    {
        obj.transform.SetPositionZ(0.009f);
        Object.DestroyImmediate(obj.transform.GetChild(2).gameObject);
        obj.AddComponent<CustomBench>();
    }
    
    public static void FixBed(GameObject obj)
    {
        obj.transform.SetPositionZ(-0.0586f);
        Object.DestroyImmediate(obj.transform.GetChild(2).gameObject);
        obj.AddComponent<CustomBench>();

        foreach (Transform child in obj.transform)
        {
            child.localPosition -= new Vector3(3.1496f, -5.3349f);
        }

        obj.transform.GetChild(0).gameObject.AddComponent<PlaceableObject.SpriteSource>();
    }
    
    public static void FixSackBench(GameObject obj)
    {
        obj.transform.SetPositionZ(0.009f);
        obj.AddComponent<CustomBench>(); 
    }
    
    public static PlayMakerFSM PostFixBench(GameObject obj)
    {
        var fsm = obj.GetComponentsInChildren<PlayMakerFSM>().First(o => o.FsmName == "Bench Control");
        fsm.fsmTemplate = null;
        fsm.GetState("Start Rest Anim").AddAction(() => obj.BroadcastEvent("OnSit"), 0);
        fsm.GetState("Get Off").AddAction(() => obj.BroadcastEvent("OnLeave"), 0);
        fsm.GetState("Set Custom Wake Up?").AddAction(() => obj.BroadcastEvent("OnSpawnAt"), 0);
        return fsm;
    }
    
    public static void AddBenchEvent(GameObject obj)
    {
        PostFixBench(obj);
    }
    
    public static void FixBedSpawn(GameObject obj)
    {
        var fsm = PostFixBench(obj);

        var sitting = false;

        var hornetFsm = obj.transform.GetChild(1).GetComponent<PlayMakerFSM>();
        hornetFsm.GetState("Sleep Timer").AddAction(() =>
        {
            if (!sitting) hornetFsm.SendEvent("BENCHREST ENDING");
        }, 0);
        hornetFsm.GetState("Start Laying Down").AddAction(() =>
        {
            if (!sitting) hornetFsm.SendEvent("BENCHREST ENDING");
        }, 0);
        
        fsm.GetState("Start Rest Anim").AddAction(() =>
        {
            sitting = true;
            hornetFsm.SendEvent("BENCHREST START");
        }, 0);
        fsm.GetState("Get Off").AddAction(() => sitting = false, 0);
        fsm.GetState("Set Custom Wake Up?").AddAction(() =>
        {
            sitting = true;
            hornetFsm.SendEvent("BENCHREST INIT");
        }, 0);
    }

    public class CustomBench : MonoBehaviour
    {
        private void Start()
        {
            var angle = transform.GetRotation2D();
            if (angle == 0) return;
            gameObject.AddComponent<RestBenchTilt>().tilt = angle;
        }
    }

    private static readonly int ParticleLayer = LayerMask.NameToLayer("Particle");

    public static void MarkRing(GameObject obj)
    {
        obj.AddComponent<MapperRing>();
        obj.RemoveComponent<DeactivateIfPlayerdataTrue>();
        obj.layer = ParticleLayer;
    }

    public class MapperRing : TriggerActivator
    {
        private Collider2D _col2d;
        private bool _ground;

        public float x;
        public float y;

        private void Start()
        {
            _col2d = GetComponent<Collider2D>();
            
            if (x == 0 && y == 0) return;
            var rb2d = GetComponent<Rigidbody2D>();
            rb2d.linearVelocityX = x;
            rb2d.linearVelocityY = y;
            rb2d.bodyType = RigidbodyType2D.Dynamic;
            transform.GetChild(0).gameObject.SetActive(true);
        }

        private void OnCollisionEnter2D(Collision2D _)
        {
            if (CheckTouchingGround())
            {
                _ground = true;
                gameObject.BroadcastEvent("OnLand");
            }
            gameObject.BroadcastEvent("OnCollide"); 
        }

        private void OnCollisionExit2D(Collision2D _)
        {
            if (_ground && !CheckTouchingGround())
            {
                _ground = false;
                gameObject.BroadcastEvent("InAir");
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.GetComponentInChildren<NailSlash>()) gameObject.BroadcastEvent("OnHit");
        }

        public bool CheckTouchingGround()
        {
            if (!_col2d) return true;
            var bounds1 = _col2d.bounds;
            double x1 = bounds1.min.x;
            bounds1 = _col2d.bounds;
            double y1 = bounds1.center.y;
            var vector21 = new Vector2((float)x1, (float)y1);
            Vector2 center = _col2d.bounds.center;
            var bounds2 = _col2d.bounds;
            double x2 = bounds2.max.x;
            bounds2 = _col2d.bounds;
            double y2 = bounds2.center.y;
            var vector22 = new Vector2((float)x2, (float)y2);
            bounds2 = _col2d.bounds;
            var distance = bounds2.extents.y + 0.16f;
            Debug.DrawRay(vector21, Vector2.down, Color.yellow);
            Debug.DrawRay(center, Vector2.down, Color.yellow);
            Debug.DrawRay(vector22, Vector2.down, Color.yellow);
            var raycastHit2D1 = Physics2D.Raycast(vector21, Vector2.down, distance, 256);
            var raycastHit2D2 = Physics2D.Raycast(center, Vector2.down, distance, 256);
            var raycastHit2D3 = Physics2D.Raycast(vector22, Vector2.down, distance, 256);
            return raycastHit2D1.collider || raycastHit2D2.collider || raycastHit2D3.collider;
        }
    }

    public static void FixKratt(GameObject obj)
    {
        var body = obj.GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        
        var fsm = obj.LocateMyFSM("Wounded Behaviour");
        fsm.GetState("Init").DisableAction(2);
        fsm.GetState("Land").DisableAction(2);
        fsm.GetState("Reactivate").DisableAction(1);
        fsm.GetState("Spoken?").AddAction(() => fsm.SendEvent("YES"), 0);
        
        fsm.GetState("Idle").AddAction(() =>
        {
            body.bodyType = RigidbodyType2D.Dynamic;
        });
        
        obj.GetComponent<EnemyHitEffectsRegular>().ReceivedHitEffect += (_, _) =>
        {
            obj.BroadcastEvent("OnHit");
        };
        
        obj.AddComponent<TriggerActivator>();
    }

    public class TriggerActivator : MonoBehaviour
    {
        public int layer;
    }
    
    public static void FixBreakable(GameObject obj)
    {
        var brk = obj.GetComponentInChildren<Breakable>();
        brk.onBreak.AddListener(() =>
        {
            obj.BroadcastEvent("FirstBreak");
            obj.BroadcastEvent("OnBreak");
        });
    }
    
    public static void FixLamp(GameObject obj)
    {
        obj.transform.GetChild(0).gameObject.AddComponent<DisablingBreakable>().target = obj;
        obj.transform.GetChild(0).GetChild(2).SetAsFirstSibling();
    }
    
    public static void FixBigLamp(GameObject obj)
    {
        obj.transform.GetChild(0).GetChild(0).gameObject.AddComponent<DisablingBreakable>().target = obj;
        obj.transform.SetPositionZ(0.05f);
        obj.transform.GetChild(0).GetChild(0).GetChild(2).SetAsFirstSibling();
    }

    public static void FixRing(GameObject obj)
    {
        var fsm = obj.GetComponentInChildren<PlayMakerFSM>();

        fsm.fsmTemplate = null;
        fsm.GetState("Grab Start").AddAction(() => obj.BroadcastEvent("OnGrab"), 0);
        fsm.GetState("Cooldown").AddAction(() => obj.BroadcastEvent("OnRelease"), 0);
    }

    public static void FixPoleRing(GameObject obj)
    {
        obj.transform.GetChild(0).GetChild(0).Translate(0, -10.13f, 0);
        obj.transform.GetChild(1).GetChild(1).localPosition = Vector3.zero;
        obj.transform.GetChild(1).GetChild(1).gameObject.RemoveComponent<FollowTransform>();
    }

    public static void FixBellSprite(GameObject obj)
    {
        obj.transform.GetChild(1).GetChild(0).GetChild(0).gameObject.AddComponent<PlaceableObject.SpriteSource>();
    }

    public static void FixBellBaby(GameObject obj)
    {
        obj.AddComponent<TriggerActivator>();
        obj.layer = ParticleLayer;
        
        var fsm = obj.LocateMyFSM("Control");
        
        var child = fsm.FsmVariables.FindFsmGameObject("Nearest Child");
        fsm.GetState("Idle").AddAction(() =>
        {
            if (!child.Value) child.Value = HeroController.instance.gameObject;
        }, 2);

        var mother = fsm.FsmVariables.FindFsmGameObject("Mother");
        fsm.GetState("Wait for Mother").AddAction(() =>
        {
            mother.Value = HeroController.instance.gameObject;
            fsm.SendEvent("MOTHER AWAKE");
        });
        
        fsm.GetState("Tink React").AddAction(() => obj.BroadcastEvent("OnHit"));
    }

    public static void FixMetronome(GameObject obj)
    {
        var plat = obj.GetComponent<MetronomePlat>();
        plat.ticker = obj.AddComponent<TimedTicker>();
        obj.AddComponent<MetronomeReactivator>();
    }

    public static void FixMemoryPlat(GameObject obj)
    {
        obj.transform.GetChild(2).GetChild(1).GetChild(2).GetChild(1).SetAsFirstSibling();
        Object.Destroy(obj.transform.GetChild(0).gameObject);
    }

    public static void SetMetronomeTime(GameObject obj, float delay)
    {
        obj.GetComponent<TimedTicker>().tickDelay = delay;
    }

    public static void SetMetronomeDelay(GameObject obj, float delay)
    {
        obj.GetComponent<TimedTicker>().timeElapsed = -delay;
    }
    
    private class MetronomeReactivator : MonoBehaviour
    {
        private void OnEnable()
        {
            var plat = gameObject.GetComponent<MetronomePlat>();
            if (!plat.didStart) return;
            plat.Start();
        }
    }

    public static void FixHoker(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Alt Pos?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
        var explode = fsm.GetState("Explode");
        explode.DisableAction(5);
        explode.AddAction(() =>
        {
            var ede = obj.GetComponent<EnemyDeathEffects>();
            ede.EmitSound();
            ede.EmitEffects(ede.EmitCorpse(
                90, 
                1, 
                AttackTypes.Generic, 
                NailElements.None, 
                null, 
                null, 
                out _));
            Object.Destroy(obj);
        });
    }

    public static void FixUpdraft(GameObject obj)
    {
        obj.transform.GetChild(0).gameObject.SetActive(false);
        obj.transform.SetScale2D(new Vector2(1, 1));
    }

    public static void DelayRotation(GameObject obj, float rot)
    {
        obj.AddComponent<RotateOnSpawn>().rotation = rot;
    }
    
    private class RotateOnSpawn : MonoBehaviour
    {
        public float rotation;

        private void Start()
        {
            transform.SetRotation2D(rotation);
        }
    }

    public static void FixGarmond(GameObject obj)
    {
        obj.RemoveComponent<ConstrainPosition>();
        
        var fsm = obj.LocateMyFSM("Control");
        fsm.fsmTemplate = null;

        fsm.GetState("Dormant").AddAction(() => fsm.SendEvent("QUICK TARGET"), 0);
        fsm.GetState("Black Thread?").AddAction(() => fsm.SendEvent("FINISHED"), 0);

        var endPoint = new GameObject("Battle End Point")
        {
            transform = { position = obj.transform.position }
        };
        fsm.GetState("Wait An Additional Frame")
            .AddAction(() => { fsm.FsmVariables.FindFsmGameObject("Battle End Point").Value = endPoint; }, 0);
        
        fsm.GetState("Idle").DisableAction(8);
        fsm.GetState("Chase Target").DisableAction(29);
        
        obj.AddComponent<Garmond>();
    }

    public static void FixGarmondBoss(GameObject obj)
    {
        EnemyFixers.BlockMusicOn(obj);
        FixGarmond(obj);

        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Dormant").AddAction(() => fsm.SendEvent("CITADEL REMEET"), 0);
        fsm.GetState("Cit NPC").AddAction(() => fsm.SendEvent("BATTLE START"), 0);
        
        fsm.GetState("Auto Target?").AddAction(() =>
        {
            fsm.FsmVariables.FindFsmGameObject("Target").value = HeroController.instance.gameObject;
            fsm.SendEvent("FINISHED");
        }, 0);
        
        fsm.GetState("Keep Bouncing?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
        
        fsm.GetState("Music").AddAction(() => fsm.SendEvent("FINISHED"), 0);

        fsm.GetState("Death Land").transitions = [];
        
        var roar = fsm.GetState("Enemy Roar");
        roar.DisableAction(2);
        roar.DisableAction(5);
        roar.DisableAction(6);
        roar.DisableAction(7);
        
        obj.transform.Find("Citadel Library NPC").gameObject.SetActive(false);
    }

    public static void FixWeaverLift(GameObject obj)
    {
        obj.transform.SetPositionZ(-0.2807f);
        obj.transform.GetChild(7).gameObject.AddComponent<PlaceableObject.SpriteSource>();
        for (var i = 1; i <= 6; i++) obj.transform.GetChild(i).gameObject.SetActive(false);
        for (var i = 10; i <= 11; i++) obj.transform.GetChild(i).gameObject.SetActive(false);
        obj.transform.GetChild(17).gameObject.SetActive(false);

        var wl = obj.GetComponent<WeaverLift>();
        var pb = obj.AddComponent<PersistentBoolItem>();
        pb.itemData = new PersistentBoolItem.PersistentBoolData { Value = true };
        wl.isUnlockedTarget = pb;
        
        obj.AddComponent<WeaverLiftModifier>().wl = wl;
    }

    public class WeaverLiftModifier : MonoBehaviour
    {
        public WeaverLift wl;
        public string target = string.Empty;

        public int mode;
        
        private bool _started;

        private void Update()
        {
            wl.cameraYPos = transform.GetPositionY();
            
            if (_started) return;
            _started = true;
            
            if (PlacementManager.Objects.TryGetValue(target, out var targetObj))
            {
                var t = targetObj.GetComponent<WeaverLift>();
                if (!t) return;
                if (mode == 0) wl.liftUp = t;
                else wl.liftDown = t;
            }
        }
    }

    public static void FixBasicNpc(GameObject obj)
    {
        obj.AddComponent<BasicNpcFix>();
    }

    public static void FixForgeDaughter(GameObject obj)
    {
        obj.transform.SetPositionZ(0.006f);
        obj.AddComponent<ForgeDaughter>();
    }

    public static void FixPavo(GameObject obj)
    {
        EnemyFixers.KeepActive(obj);
        obj.AddComponent<Pavo>();
    }

    public static void FixSadPavo(GameObject obj)
    {
        EnemyFixers.KeepActive(obj);
        obj.AddComponent<SadPavo>();
    }

    public static void FixPinPilgrim(GameObject obj)
    {
        EnemyFixers.KeepActive(obj);
        obj.transform.SetPositionZ(0.006f);
        obj.AddComponent<BasicNpcFix>();
        obj.transform.GetChild(3).gameObject.SetActive(false);
    }

    public static void FixSeth(GameObject obj)
    {
        obj.LocateMyFSM("Location").enabled = false;
        obj.AddComponent<Seth>();
    }

    public static void FixShakra(GameObject obj)
    {
        obj.AddComponent<Shakra>();
    }

    public static void FixZi(GameObject obj)
    {
        obj.transform.SetPositionZ(0.007f);
        obj.AddComponent<Zi>();
    }

    private static readonly int EnemyLayer = LayerMask.NameToLayer("Enemies");

    public static void FixSecondSentinelAlly(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.fsmTemplate = null;
        
        fsm.GetState("Ally Setup").DisableAction(2);
        
        fsm.GetState("Ally Wake").AddAction(() =>
        {
            // Finds target cursor
            var cursor = fsm.FsmVariables.FindFsmGameObject("Target Cursor").value;
            var cursorFsm = cursor.LocateMyFSM("Control");
            var target = cursorFsm.FsmVariables.FindFsmGameObject("Current Target");

            // Modifies the cursor's logic to target any enemy
            var getTarget = cursorFsm.GetState("Get Target");
            getTarget.DisableAction(0);
            getTarget.AddAction(() =>
            {
                var enemy = Object
                    .FindObjectsByType<Collider2D>(FindObjectsInactive.Exclude, FindObjectsSortMode.None)
                    .Where(h => h.gameObject != obj && h.gameObject.layer == EnemyLayer)
                    .OrderBy(h => (h.transform.position - obj.transform.position).sqrMagnitude)
                    .FirstOrDefault();
                if (enemy && (enemy.transform.position - obj.transform.position).sqrMagnitude < 512) 
                    target.value = enemy.gameObject;
            }, 1);
        }, 5);
    }

    public static void FixSherma(GameObject obj)
    {
        obj.RemoveComponent<DeactivateIfPlayerdataTrue>();
        obj.AddComponent<Sherma>();
    }

    public static void FixLoam(GameObject obj)
    {
        obj.transform.SetPositionZ(0.006f);
        obj.AddComponent<Loam>();
    }

    public static void FixArchitect(GameObject obj)
    {
        obj.transform.SetPositionZ(0.006f);

        obj.RemoveComponentsInChildren<CameraLockArea>();
        
        obj.GetComponentInChildren<BoxCollider2D>().size = new Vector2(7, 2);
        obj.GetComponent<InteractableBase>().interactLabel = InteractableBase.PromptLabels.Speak;
        
        obj.AddComponent<ArchitectNpc>();
    }

    public static void FixCaretaker(GameObject obj)
    {
        EnemyFixers.KeepActive(obj);
        obj.AddComponent<Caretaker>();
    }

    public static void FixFrightenedSherma(GameObject obj)
    {
        obj.AddComponent<FrightenedSherma>();
    }

    public static void FixShermaCaretaker(GameObject obj)
    {
        obj.AddComponent<ShermaCaretaker>();
    }
    
    public class Npc : MonoBehaviour
    {
        public string text = "Sample Text";
    }
    
    public class Garmond : Npc
    {
        private void Start()
        {
            var fsm = gameObject.transform.Find("Victory NPC").gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Check").AddAction(() => fsm.SendEvent("REPEAT"), 0);

            var ta1 = fsm.GetState("Repeat");
            ta1.DisableAction(0);
            var dialogue = (RunDialogue)ta1.actions[1];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;

            fsm.GetState("Dialogue End").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class MrMushroom : Npc
    {
        public int mode;

        public string noticeText = "SampleText";
        
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Control");
            
            fsm.GetState("Check").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            fsm.GetState("Talk Type").AddAction(() => fsm.SendEvent(mode == 0 ? "TYPE B" : "TYPE FINAL"), 0);

            var tb = fsm.GetState("Talk B");
            tb.DisableAction(0);
            
            var dialogue = (RunDialogue)tb.actions[1];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;

            var tf = fsm.GetState("Talk Final 1");
            tf.DisableAction(0);
            
            var dialogueF = (RunDialogue)tf.actions[1];
            dialogueF.Sheet = "ArchitectMod";
            dialogueF.Key = text;

            var dialogueF2 = (RunDialogueV4)fsm.GetState("Talk Final 2").actions[1];
            dialogueF2.Sheet = "ArchitectMod";
            dialogueF2.Key = noticeText;

            var ce = fsm.GetState("Convo End");
            var dialogueE = (RunDialogue)ce.actions[2];
            dialogueE.Sheet = "ArchitectMod";
            dialogueE.Key = noticeText;

            var eq = fsm.GetState("End Quest");
            eq.DisableAction(2);
            
            ce.AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
            eq.AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Loam : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Behaviour");
            fsm.GetState("State?").AddAction(() => fsm.SendEvent("FINISHED"), 4);
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Shakra : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Meet?").AddAction(() => fsm.SendEvent("MEET"), 1);
                
            var state = fsm.GetState("Act 3 Meet");
            state.DisableAction(0);
            var dialogue = (RunDialogue) state.actions[1];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            
            fsm.GetState("White Flower Check").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class ForgeDaughter : Npc
    {
        private void Start()
        {
            transform.Find("Shop Prompt").gameObject.SetActive(false);
            
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Already Met?").DisableAction(2);
            fsm.GetState("Demo?").AddAction(() => fsm.SendEvent("TRUE"), 0);
            fsm.GetState("Talk State Demo").AddAction(() => fsm.SendEvent("FINISHED"), 0);
                
            var state = fsm.GetState("Repeat Demo");
            state.DisableAction(1);
            var dialogue = (RunDialogue) state.actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            
            fsm.GetState("End").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class BasicNpcFix : Npc
    {
        private void Start()
        {
            var npc = GetComponent<BasicNPC>();
            var txt = npc.repeatText;
            txt.Sheet = "ArchitectMod";
            txt.Key = text;
            npc.talkText = [txt];
            npc.repeatText = txt;
            npc.returnText = txt;
        }
    }
    
    public class SadPavo : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Convo Check").AddAction(() => fsm.SendEvent("FINISHED"), 1);
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[2];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Pavo : Npc
    {
        public float walkL;
        public float walkR;

        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Convo").AddAction(() => fsm.SendEvent("FINISHED"), 3);
            fsm.GetState("Check Twisted Bud Convo").AddAction(() => fsm.SendEvent("TRUE"), 0);
            var tbd = fsm.GetState("Twisted Bud Convo");
            tbd.DisableAction(0);
            var dialogue = (RunDialogue)tbd.actions[1];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);

            fsm.FsmVariables.FindFsmGameObject("Turn Marker Left").Value = 
                new GameObject(name + " Turn Marker Left")
            {
                transform = { position = transform.position + new Vector3(-walkL, 0) }
            };
            fsm.FsmVariables.FindFsmGameObject("Turn Marker Right").Value = 
                new GameObject(name + " Turn Marker Right")
            {
                transform = { position = transform.position + new Vector3(walkR, 0) }
            };
        }
    }
    
    public class Seth : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Convo Check").AddAction(() => fsm.SendEvent("REPEAT"), 0);
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Zi : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Control");
            fsm.GetState("State?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            
            fsm.GetState("End Dlg").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }

        public void DoWake()
        {
            var fsm = gameObject.LocateMyFSM("Control");
            fsm.SendEvent("SING");
            fsm.GetState("Inert").AddAction(() => fsm.SendEvent("SING"), 0);
        }
    }
    
    public class Gilly : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Behaviour");
            fsm.GetState("Convo Check").AddAction(() => fsm.SendEvent("REPEAT"), 0);
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class MaskMaker : Npc
    {
        public string unmasked = "Sample Text";
        
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Masked State?").AddAction(() => fsm.SendEvent("ALREADY MET"), 0);
            fsm.GetState("Unmasked State?").AddAction(() => fsm.SendEvent("FINISHED"), 0);

            var mr = fsm.GetState("Already Met");
            mr.DisableAction(0);
            mr.DisableAction(1);
            var md = (RunDialogue)mr.actions[2];
            md.Sheet = "ArchitectMod";
            md.Key = text;

            var ur = fsm.GetState("Unmasked Repeat");
            ur.DisableAction(0);
            ur.DisableAction(1);
            var ud = (RunDialogue)ur.actions[2];
            ud.Sheet = "ArchitectMod";
            ud.Key = unmasked;
            
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Sherma : Npc
    {
        public int startState;
        
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Conversation Control");
            var asleep = fsm.GetState("Asleep");

            var choice = fsm.GetState("Choice");

            if (startState == 1)
            {
                asleep.DisableAction(1);
                choice.AddAction(() => fsm.SendEvent("REPEAT"), 0);
            }
            else
            {
                asleep.AddAction(() => fsm.SendEvent("WAKE"), 0);
                if (startState == 2)
                {
                    var idle = fsm.GetState("Idle");
                    idle.DisableAction(0);
                    idle.DisableAction(1);
                    idle.DisableAction(2);
                    var sing = fsm.GetState("Sing");
                    idle.AddAction(sing.actions[1], 1);
                    idle.AddAction(sing.actions[2], 2);
                    var se = fsm.GetState("Sing End");
                    choice.AddAction(se.actions[0], 0);
                    se.AddAction(() => fsm.SendEvent("READY"), 0);

                    idle.transitions = idle.transitions
                        .Where(i => i.EventName != "SING")
                        .ToArray();
                    
                    for (var i = 1; i < 9; i++) choice.DisableAction(i);
                    var anim = GetComponent<tk2dSpriteAnimator>();
                    choice.AddAction(() =>
                    {
                        fsm.StartCoroutine(RepeatSoon());
                    }, 1);
                    choice.transitions = choice.transitions.Where(o => o.EventName == "REPEAT").ToArray();

                    IEnumerator RepeatSoon()
                    {
                        yield return new WaitForSeconds(0.2f);
                        anim.Play("Listen");
                        fsm.SendEvent("REPEAT");
                    }
                } else choice.AddAction(() => fsm.SendEvent("REPEAT"), 0);
            }
            
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Pilby : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Behaviour");
            fsm.GetState("Location Check").AddAction(() => fsm.SendEvent("PILGRIMS REST"), 0);
            fsm.GetState("Pilgrims Rest Choice").AddAction(() => fsm.SendEvent("FINISHED"), 0);

            var dialogue = (RunDialogue)fsm.GetState("Repeat PR").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Flick : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Talked?").AddAction(() => fsm.SendEvent("TRUE"), 0);
            fsm.GetState("Delivery?").AddAction(() => fsm.SendEvent("FINISHED"), 0);

            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[2];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End Dlg").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class ArchitectNpc : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Behaviour");
            fsm.GetState("Start Pos").AddAction(() => fsm.SendEvent("BOTTOM"), 0);
            fsm.GetState("Met?").AddAction(() => fsm.SendEvent("FALSE"), 0);
            fsm.GetState("Is Act 3?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            
            var meet = fsm.GetState("Meet Dlg");
            meet.DisableAction(1);
            var dialogue = (RunDialogue) meet.actions[2];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            
            fsm.GetState("Shop Up").AddAction(() => fsm.SendEvent("SHOP CLOSED"), 0);
            fsm.GetState("Will Leave?").AddAction(() =>
            {
                gameObject.BroadcastEvent("OnFinish");
                fsm.SendEvent("FINISHED");
            }, 0);
        }
    }
    
    public class Caretaker : Npc
    {
        public bool hail;
        
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Dialogue");
            fsm.GetState("Hail Hero?").AddAction(() => fsm.SendEvent(hail ? "HAIL" : "FINISHED"), 0);
            fsm.GetState("Gone?").AddAction(() => fsm.SendEvent("FALSE"), 0);
            fsm.GetState("Delivery?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            fsm.GetState("Will Offer Snare?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            fsm.GetState("Lv1 Meet?").AddAction(() => fsm.SendEvent("SPEAK"), 0);
            var dialogue = (RunDialogue) fsm.GetState("Lv1 Meet").actions[1];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class Fleamaster : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Control");
            fsm.GetState("Outro Wave?").AddAction(() => fsm.SendEvent("CANCEL"), 0);
            fsm.GetState("Intro Type").AddAction(() => fsm.SendEvent("INTRO"), 0);
            fsm.GetState("Choice").AddAction(() => fsm.SendEvent("DECLINE"), 0);
            fsm.GetState("Decline").AddAction(() => fsm.SendEvent("CONVO_END"), 0);

            var dialogue = (RunDialogue)fsm.GetState("Intro").actions[0];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }
    
    public class FrightenedSherma : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Conversation Control");
            fsm.fsm.globalTransitions = [];

            var meet = fsm.GetState("Meet 1");
            meet.DisableAction(0);
            var dialogue = (RunDialogue)meet.actions[4];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;

            var turn = fsm.GetState("Turn Back");
            turn.DisableAction(0);
            turn.DisableAction(1);
            turn.DisableAction(2);
            turn.AddAction(() => fsm.SendEvent("FINISHED"), 4);
            
            fsm.GetState("Look Back").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            fsm.GetState("Meet 2").AddAction(() => fsm.SendEvent("CONVO_END"), 0);
            
            var end = fsm.GetState("End Dialogue");
            ((EndDialogue)end.actions[1]).ReturnControl.value = true;
            ((ActivateInteractible)end.actions[0]).Activate.value = true;
            end.AddAction(() => fsm.SendEvent("FINISHED"), 2);
            end.AddAction(new Wait { time = 0.1f }, 0);
            
            fsm.GetState("Start Battle").AddAction(() =>
            {
                fsm.SetState("Idle");
            }, 0);
        }
    }
    
    public class ShermaCaretaker : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Control");
            fsm.GetState("Start Asleep?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            fsm.GetState("Delivery?").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            fsm.GetState("Convo Check").AddAction(() => fsm.SendEvent("REPEAT"), 0);
            var dialogue = (RunDialogue)fsm.GetState("Repeat").actions[2];
            dialogue.Sheet = "ArchitectMod";
            dialogue.Key = text;
            fsm.GetState("End Dialogue").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }

    public static void FixFleaCounter(GameObject obj)
    {
        obj.transform.GetChild(2).gameObject.AddComponent<PngObject>();
        obj.AddComponent<CustomFleaCounter>();
    }

    private static readonly List<CustomFleaCounter> FleaCounters = [];
    
    public class CustomFleaCounter : MonoBehaviour
    {
        private static readonly Color Gold = UI.MaxItemsTextColor;
        private static readonly Color Silver = new(0.45f, 0.45f, 0.5f);
        private static readonly Color Bronze = new(0.4f, 0.2f, 0.05f);
        
        private SimpleCounter _counter;
        
        public string header; 
        public string footer; 
        
        public int currentCount;
        
        public int gold = int.MaxValue;
        public int silver = int.MaxValue;
        public int bronze = int.MaxValue;
        
        public bool high;

        private Color _color;
        private Color _prevColor;

        private string _currentEvent;
        
        private void Awake()
        {
            _counter = GetComponent<SimpleCounter>();
            _counter.counterText.text = currentCount.ToString();
            
            transform.SetScale2D(Vector2.one);
            
            RefreshGold(false);
        }

        public void Increment()
        {
            currentCount++;
            _counter.counterText.text = currentCount.ToString();
            
            RefreshGold(true);
        }

        public void SetValue(float value)
        {
            currentCount = Mathf.RoundToInt(value);
            _counter.counterText.text = currentCount.ToString();
            
            RefreshGold(true);
        }

        public void Reset()
        {
            currentCount = 0;
            _counter.counterText.text = currentCount.ToString();
            
            RefreshGold(true);
        }

        public void Decrement()
        {
            currentCount--;
            _counter.counterText.text = currentCount.ToString();
            
            RefreshGold(true);
        }

        public void Announce() => TitleUtils.DisplayTitle(header, currentCount.ToString(), footer, 0);

        private void RefreshGold(bool effect)
        {
            if (high)
            {
                if (currentCount >= gold)
                {
                    _color = Gold;
                    _currentEvent = "OnGold";
                }
                else if (currentCount >= silver)
                {
                    _color = Silver;
                    _currentEvent = "OnSilver";
                }
                else if (currentCount >= bronze)
                {
                    _color = Bronze;
                    _currentEvent = "OnBronze";
                }
                else
                {
                    _color = Color.white;
                    _currentEvent = "OnWhite";
                }
            }
            else
            {
                if (currentCount <= gold)
                {
                    _color = Gold;
                    _currentEvent = "OnGold";
                }
                else if (currentCount <= silver)
                {
                    _color = Silver;
                    _currentEvent = "OnSilver";
                }
                else if (currentCount <= bronze)
                {
                    _color = Bronze;
                    _currentEvent = "OnBronze";
                }
                else
                {
                    _color = Color.white;
                    _currentEvent = "OnWhite";
                }
            }

            var doEvent = false;
            if (_color != _prevColor && effect)
            {
                _counter.hitTargetEffect.SetActive(true);
                doEvent = true;
            }

            _counter.counterText.color = _color;
            _prevColor = _color;
            
            if (doEvent) gameObject.BroadcastEvent(_currentEvent);
        }

        private void OnEnable()
        {
            FleaCounters.Add(this);
        }
        
        private void OnDisable()
        {
            FleaCounters.Remove(this);
        }

        private void Update()
        {
            gameObject.transform.SetPosition2D(new Vector2(0, FleaCounters.IndexOf(this) * 1.5f));
        }
    }

    public static void FixConfetti(GameObject obj)
    {
        obj.AddComponent<ParticleObject>();
        var system = obj.GetComponent<ParticleSystem>();
        
        var main = system.main;
        main.maxParticles = 100000;

        var emission = system.emission;
        emission.rateOverTime = 0;
    }

    public static void FixBilePlat(GameObject obj)
    {
        obj.transform.GetChild(1).SetAsFirstSibling();
    }

    public static void FixFleamaster(GameObject obj)
    {
        obj.AddComponent<Fleamaster>();
    }

    public static void FixChoirClapper(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Init").DisableAction(0);
        fsm.GetState("Rest").AddAction(() =>
        {
            fsm.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
            fsm.SetState("Roar End");
        }, 2);

        var bt = fsm.FsmVariables.FindFsmBool("Black Threaded");
        fsm.GetState("Walk").AddAction(() =>
        {
            if (bt.value) return;
            var bts = obj.GetComponent<BlackThreadState>();
            if (bts && bts.CheckIsBlackThreaded()) bt.value = true;
        }, 0);

        fsm.FsmVariables.FindFsmFloat("Ground Y").value = obj.transform.position.y;
    }

    public static void FixCoral(GameObject obj)
    {
        obj.SetActive(true);
        obj.GetComponent<ActivatingBase>().SetActive(true, true);
        obj.RemoveComponent<RandomlyFlipScale>();
        obj.RemoveComponent<RandomRotationDelay>();
    }

    public static void FixFlea(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Call Out");
        fsm.FsmVariables.FindFsmObject("Quest Target").Clear();
        fsm.GetState("Rescue 2").AddAction(() => obj.BroadcastEvent("OnSave"));
    }

    public static void FixSpecialPngs(GameObject obj)
    {
        obj.AddComponent<PngObject>().ignoreGlow = true;
        obj.transform.SetScale2D(new Vector2(2, 2));
        obj.transform.SetPositionZ(-0.1f);
        obj.transform.SetRotation2D(0);
    }

    public static void FixPilby(GameObject obj)
    {
        obj.AddComponent<Pilby>();
    }

    public static void FixToll(GameObject obj)
    {
        obj.RemoveComponent<CurrencyCounterAppearRegion>();
        obj.AddComponent<Toll>();
    }

    public class Toll : MonoBehaviour
    {
        public string text = "Sample Text";

        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Behaviour (special)");

            var confirm = fsm.GetState("Confirm");
            confirm.DisableAction(0);
            
            var dialogue = confirm.actions[1];
            switch (dialogue)
            {
                case DialogueYesNoV2 ynv2:
                    ynv2.TranslationSheet = "ArchitectMod";
                    ynv2.TranslationKey = text;
                    break;
                case GetLocalisedString gls:
                {
                    gls.Enabled = false;
                    var str = fsm.FsmVariables.FindFsmString("Prompt Text Override");
                    confirm.AddAction(() => str.Value = text);
                    break;
                }
            }

            var give = fsm.GetState("Give Object");
            if (give == null) return;
            give.DisableAction(0);
            give.AddAction(() => gameObject.BroadcastEvent("OnPay"), 0);
        }
    }

    public static void FixShamanShell(GameObject obj)
    {
        obj.GetComponentInChildren<BoxCollider2D>().enabled = true;
        obj.transform.SetRotation2D(0);
        obj.transform.SetPositionZ(0.006f);
    }

    public static void FixStatue(GameObject obj)
    {
        var bh = obj.GetComponent<BreakableHolder>();
        bh.Broken.AddListener(() =>
        {
            obj.BroadcastEvent("OnBreak");
        });
    }

    public static void FixFixerStatue(GameObject obj)
    {
        obj.transform.GetChild(1).gameObject.SetActive(false);
        FixStatue(obj);
    }

    public static void FixDecoration(GameObject obj)
    {
        obj.AddComponent<ParticleObject>();
        obj.transform.SetScale2D(Vector2.one);
        obj.transform.SetPositionZ(0.006f);
    }

    public static void FixWebDecoration(GameObject obj)
    {
        FixDecoration(obj);
        FollowCam(obj);
    }

    public static void FollowCam(GameObject obj)
    {
        var fc = obj.AddComponent<FollowCamera>();
        fc.followX = true;
        fc.followY = true;
    }

    public static void FixSnow(GameObject obj)
    {
        var vars = obj.LocateMyFSM("FSM").FsmVariables;
        vars.FindFsmFloat("X Min").Value = -1000;
        vars.FindFsmFloat("Y Min").Value = -1000;
    }

    public static void FixGrindPlat(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        fsm.FsmVariables.FindFsmBool("Drop Self").Value = true;
        fsm.FsmVariables.FindFsmFloat("Drop Y").Value = obj.transform.GetPositionY() - 5;
    }

    public static void FixBreakableWall(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("breakable_wall_v2");
        fsm.fsmTemplate = null;
        var idle = fsm.GetState("Idle");
        var t2d = (Trigger2dEvent)idle.actions[2];
        var rd = (ReceivedDamage)idle.actions[4];
        rd.sendEventHeavy = rd.sendEvent;
        t2d.sendEvent = rd.sendEvent;

        var hit2 = fsm.GetState("Hit 2");
        var rd2 = (ReceivedDamage)hit2.actions[2];
        rd2.sendEventHeavy = rd2.sendEvent;
        
        obj.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
        {
            if (!value) return;
            obj.BroadcastEvent("OnBreak");
            obj.BroadcastEvent("LoadedBroken");
        };
        fsm.GetState("Break").AddAction(() =>
        {
            obj.BroadcastEvent("OnBreak");
            obj.BroadcastEvent("FirstBreak");
        });
    }

    public static void FocusFirstChild(GameObject obj) => obj.transform.GetChild(1).SetAsFirstSibling();

    public static void FixGilly(GameObject obj)
    {
        EnemyFixers.KeepActive(obj);
        obj.AddComponent<Gilly>();
    }

    public static void FixMaskMaker(GameObject obj)
    {
        obj.AddComponent<MaskMaker>();
    }

    public static void FixWater(GameObject obj)
    {
        obj.transform.localScale = Vector3.one;
        var bc1 = obj.GetComponent<BoxCollider2D>();
        var bc2 = obj.transform.GetChild(0).GetComponent<BoxCollider2D>();
        var bc3 = obj.transform.GetChild(0).GetChild(0).GetComponent<BoxCollider2D>();
        bc1.size = Vector2.one * 5;
        bc2.size = Vector2.one * 5;
        bc3.size = Vector2.one * 5;
        
        bc1.offset = Vector2.zero;
        bc2.offset = Vector2.zero;
        bc3.offset = Vector2.zero;
        
        obj.AddComponent<Water>();
    }

    public static void FixSpaArea(GameObject obj)
    {
        obj.transform.localScale = Vector3.one;
        var bc1 = obj.GetComponent<BoxCollider2D>();
        bc1.size = Vector2.one * 5;
        bc1.offset = Vector2.zero;
        
        obj.transform.GetChild(5).gameObject.SetActive(false);
    }

    public class Water : PreviewableBehaviour
    {
        private SurfaceWaterRegion _swr;
        private MaggotRegion _mr;
        private BoxCollider2D _col;
        private SurfaceWaterFloat _swl;
        private Vector3 _lastPos;

        public bool maggot;
        public bool abyss;
        public bool salty;

        public float heroSurfaceY;
        
        private void Start()
        {
            _swr = GetComponent<SurfaceWaterRegion>();
            _mr = GetComponent<MaggotRegion>();
            _col = GetComponent<BoxCollider2D>();
            _swl = GetComponentInChildren<SurfaceWaterFloat>();
            _lastPos = transform.position;

            transform.GetChild(0).position = transform.position + new Vector3(0, 0.45f);
        }

        private void Update()
        {
            if (isAPreview) return;
            if (!_col) return;
            var sizeY = transform.GetScaleY() * _col.size.y;
            var offset = sizeY / 2 + 0.6f * Mathf.Min(transform.GetScaleY() * _col.size.y, 1);
            if (_swl) _swl.waterLevel = offset - 0.5f;
            heroSurfaceY = transform.GetPositionY() + offset;
            _mr.heroMaggotsYPos = HeroController.instance.transform.GetPositionY() - transform.GetPositionY() - 1;
            var sm = _mr.spawnedHeroMaggots;
            if (sm)
            {
                sm.transform.rotation = transform.rotation;
                sm.transform.SetPositionY(transform.position.y + _mr.heroMaggotsYPos);
            }
            if (_swr.isHeroInside && _lastPos != transform.position)
            {
                HeroController.instance.transform.position += transform.position - _lastPos;
            }

            _lastPos = transform.position;
        }
    }

    public static void FixSongclavePilgrim(GameObject obj)
    {
        foreach (var fsm in obj.GetComponents<PlayMakerFSM>())
        {
            if (fsm.FsmName == "Rest Animation") continue;
            fsm.enabled = false;
        }
        EnemyFixers.KeepActive(obj);

        obj.AddComponent<BasicNpcFix>();
        obj.RemoveComponent<BasicNPCRepeatDialogueLeaveCondition>();
        obj.RemoveComponent<NPCEncounterStateController>();
    }

    public static void FixRotation(GameObject obj)
    {
        obj.transform.SetRotation2D(0);
    }

    public static void FixDust(GameObject obj)
    {
        obj.transform.SetRotation2D(0);
        obj.AddComponent<Dust>();
    }

    public class Dust : MonoBehaviour
    {
        public float time = 1;
    }

    public static void FixThreadEffect(GameObject obj)
    {
        var sp = obj.GetComponentInChildren<SilkPossession>(true);
        sp.possessedEnemy = obj;
        obj.AddComponent<ThreadEffect>().sp = sp;
        obj.GetComponentInChildren<AudioSource>(true).mute = true;
        
        sp.transform.localPosition = Vector3.zero;
    }

    public class ThreadEffect : MonoBehaviour
    {
        public SilkPossession sp;
    }

    public static void FixBlackStrand(GameObject obj)
    {
        obj.transform.SetRotation2D(45);
        obj.transform.SetPositionZ(0.009f);
    }

    public static void FixSilkfly(GameObject obj)
    {
        obj.RemoveComponent<RandomScale>();
        var fsm = obj.LocateMyFSM("Control");
        fsm.GetState("Pause").AddAction(() => fsm.SendEvent("FINISHED"), 0);
        fsm.GetState("Spawn Buddies").AddAction(() => fsm.SendEvent("FINISHED"), 0);
        var s = obj.AddComponent<Silkfly>();
        fsm.GetState("Start").AddAction(() =>
        {
            var target = new GameObject("[Architect] Silkfly Target")
            {
                transform =
                {
                    position = obj.transform.position + new Vector3(s.xOffset, s.yOffset)
                }
            };
            fsm.FsmVariables.FindFsmGameObject("Correct Gate").Value = target;
        }, 0);
        
        fsm.GetState("Leave").AddAction(() => obj.BroadcastEvent("OnActivate"), 0);
    }

    public class Silkfly : MonoBehaviour
    {
        public float xOffset = 5;
        public float yOffset;
    }

    public static void FixDisabledBreakable(GameObject obj)
    {
        obj.AddComponent<DisablingBreakable>().target = obj;
    }

    public class DisablingBreakable : MonoBehaviour
    {
        public GameObject target;
        
        private void OnDisable()
        {
            ArchitectPlugin.Instance.StartCoroutine(Reactivate());
        }

        private IEnumerator Reactivate()
        {
            yield return null;
            if (!this) yield break;
            var brk = GetComponentInChildren<Breakable>(true);
            if (!brk) brk = GetComponentInParent<Breakable>(true);
            if (!brk.isBroken) yield break;
            target.SetActive(true);
            target.BroadcastEvent("OnBreak");
            Destroy(gameObject);
        }
    }

    public static void FixSilkeaterCocoon(GameObject obj)
    {
        obj.transform.Find("Break Effects").gameObject.AddComponent<SilkCocoon>().obj = obj;
    }

    public class SilkCocoon : MonoBehaviour
    {
        public GameObject obj;
        
        private void OnEnable() => obj.BroadcastEvent("OnBreak");
    }

    public static void FixChest(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Chest Control");
        fsm.fsmTemplate = null;
        var spawn = fsm.GetState("Spawn Items");
        var geoL = fsm.FsmVariables.FindFsmInt("Geo Large");
        spawn.AddAction(new FlingObjectsFromGlobalPoolV3
        {
            GameObjects = new FsmArray
            {
                values = [Gameplay.LargeGeoPrefab]
            },
            SpawnPoint = fsm.FsmVariables.FindFsmGameObject("Self"),
            SpawnMin = geoL,
            SpawnMax = geoL,
            SpeedMin = 25,
            SpeedMax = 38,
            AngleMin = 78,
            AngleMax = 102,
            OriginVariationX = 0,
            OriginVariationY = 0,
            spreadFrames = 4,
            Position = new FsmVector3
            {
                value = new Vector3(0.25f, 0.25f, 0)
            }
        });
    }

    public static void FixSimpleBreakableWall(GameObject obj)
    {
        FixBreakable(obj);
        obj.GetComponent<PersistentBoolItem>().OnSetSaveState += value =>
        {
            if (!value) return;
            obj.BroadcastEvent("OnBreak");
            obj.BroadcastEvent("LoadedBroken");
        };
    }

    public static void FixBubble(GameObject obj)
    {
        obj.AddComponent<Bubble>();
    }
    
    public class Bubble : MonoBehaviour
    {
        private string _scene = string.Empty;

        private void Start()
        {
            _scene = GameManager.instance.sceneName;
        }
        
        private void Update()
        {
            if (_scene != GameManager.instance.sceneName)
            {
                GetComponent<PlayMakerFSM>().SetState("Recycle");
                _scene = GameManager.instance.sceneName;
            }
        }
    }

    public static void FixQuietPilgrim(GameObject obj)
    {
        obj.AddComponent<BasicNpcFix>();
        EnemyFixers.KeepActive(obj);
    }

    public static void RotateCocoon(GameObject obj, float rot)
    {
        obj.transform.SetRotation2D(rot);
        var cocoon = obj.GetComponent<HealthCocoon>();
        foreach (var prefab in cocoon.flingPrefabs)
        {
            prefab.Prefab = Object.Instantiate(prefab.Prefab);
            prefab.Prefab.SetActive(false);
            prefab.Prefab.transform.SetRotation2D(-rot);
        }
    }

    public static void FixJuggleFlea(GameObject obj)
    {
        var fsm = obj.LocateMyFSM("Control");
        
        fsm.GetState("Enter L").DisableAction(0);
        fsm.GetState("Enter R").DisableAction(0);
        
        fsm.FsmVariables.FindFsmFloat("Entry X").Value = obj.transform.GetPositionX();
        fsm.FsmVariables.FindFsmFloat("Entry Y").Value = obj.transform.GetPositionY();
        
        fsm.FsmVariables.FindFsmFloat("Platform Max X").Value = obj.transform.GetPositionX() + 8;
        fsm.FsmVariables.FindFsmFloat("Platform Min X").Value = obj.transform.GetPositionX() - 8;
        
        fsm.FsmVariables.FindFsmFloat("Floor Y").Value = obj.transform.GetPositionY() - 5;
    }

    public class BounceFlea : MonoBehaviour
    {
        public bool isRight;
        public float distance = 10;

        public float topYOffset = 2;
        public float botYOffset = -2;

        public bool flyAway = true;

        private float _startY;
        private FsmFloat _entryY;
        private FsmFloat _speed;
        private bool _quick;

        private PlayMakerFSM _fsm;

        private void Start()
        {
            _startY = transform.GetPositionY();
            
            var fsm = gameObject.LocateMyFSM("Control");
            fsm.GetState("Enter High").DisableAction(0);
            fsm.GetState("Enter Wave").DisableAction(0);

            var fp = fsm.GetState("Fly Past");
            ((CheckXPosition)fp.actions[2]).compareToOffset = -0.2f;
            ((CheckXPosition)fp.actions[3]).compareToOffset = 0.2f;

            var bc2d = GetComponentInChildren<BoxCollider2D>(true);
            
            fsm.GetState("Choose Entry Side").AddAction(() =>
            {
                fsm.SendEvent(isRight ? "R" : "L");
                bc2d.enabled = true;
            }, 0);
        
            _entryY = fsm.FsmVariables.FindFsmFloat("Entry Y");
            _speed = fsm.FsmVariables.FindFsmFloat("Fly Speed");

            fsm.FsmVariables.FindFsmFloat("Arena Edge L").Value = transform.GetPositionX() + (isRight ? -distance : 0);
            fsm.FsmVariables.FindFsmFloat("Arena Edge R").Value = transform.GetPositionX() + (isRight ? 0 : distance);

            var fo = fsm.GetState("Fly Out");
            fo.AddAction(() => bc2d.enabled = false, 0);
            var end = fsm.GetState("Tink").transitions.First(e => e.EventName == "END");
            end.toState = flyAway ? "Fly Out" : "Fly Past";
            end.toFsmState = flyAway ? fo : fsm.GetState("Fly Past");

            var waveFsm = gameObject.LocateMyFSM("Wave Control");
            var botY = waveFsm.FsmVariables.FindFsmFloat("Bot Y");
            var topY = waveFsm.FsmVariables.FindFsmFloat("Top Y");
            waveFsm.GetState("Start").AddAction(() =>
            {
                botY.Value = _entryY.Value + botYOffset;
                topY.Value = _entryY.Value + topYOffset;
            }, 2);

            fsm.GetState("Enter").DisableAction(2);
            
            fsm.GetState("Tink").AddAction(() =>
            {
                gameObject.BroadcastEvent("OnHit");
                if (!flyAway) fsm.SendEvent("END");
            }, 0);
            
            fsm.GetState("Quickening Effects").AddAction(() => fsm.SendEvent(_quick ? "BUBBLES" : "FINISHED"), 0);
            
            _fsm = fsm;
        }

        public void Fly(ScriptBlock block, string eName)
        {
            _entryY.Value = block.GetVariable<float>("Fly Y", _startY);
            _speed.Value = block.GetVariable<float>("Speed", 10);
            _quick = block.GetVariable<bool>("Quick");
            _fsm.SendEvent(eName);
        }
    }

    public class DodgeFlea : MonoBehaviour
    {
        private PlayMakerFSM _fsm;

        public int dir;
        public float dist = 50;

        private FsmFloat _speed;
        private bool _quick;
        private Vector3 _startPos;

        private void Start()
        {
            _startPos = transform.position;
            
            var fsm = gameObject.LocateMyFSM("Control");
            
            fsm.GetState("Set Speed").AddAction(() => fsm.SendEvent("FINISHED"), 0);
            
            _speed = fsm.FsmVariables.FindFsmFloat("Charge Speed");
            
            var rf1 = (RandomFloat)fsm.GetState("Down").actions[0];
            rf1.min = rf1.max = transform.GetPositionY();

            var diag = fsm.GetState("Diag");
            var rf2 = (RandomFloat)diag.actions[0];
            rf2.min = rf2.max = transform.GetPositionY();
            diag.AddAction(() => fsm.SendEvent(dir == 2 ? "L" : "R"), 5);

            var rf3 = (RandomFloat)fsm.GetState("Charge L").actions[0];
            rf3.min = rf3.max = transform.GetPositionX();

            var chargeR = fsm.GetState("Charge R");
            var rf4 = (RandomFloat)chargeR.actions[0];
            rf4.min = rf4.max = transform.GetPositionX();
            chargeR.DisableAction(7);
            
            var quickened = fsm.FsmVariables.FindFsmBool("Quickened");
            fsm.GetState("Quickening Effects").AddAction(() =>
            {
                quickened.Value = _quick;
            }, 0);

            fsm.FsmVariables.FindFsmFloat("Arena Bound L").Value = transform.GetPositionX() - dist - 5; 
            fsm.FsmVariables.FindFsmFloat("Arena Bound R").Value = transform.GetPositionX() + dist + 5;
            fsm.FsmVariables.FindFsmFloat("Arena Centre").Value = transform.GetPositionX() + dir switch
            {
                0 => -dist / 2,
                1 => dist / 2,
                _ => 0
            };
            fsm.FsmVariables.FindFsmFloat("Side Y Top").Value = transform.GetPositionY();
            fsm.FsmVariables.FindFsmFloat("Side Y Top Low").Value = transform.GetPositionY();
            fsm.FsmVariables.FindFsmFloat("Side Y Bot").Value = transform.GetPositionY() - dist;
            
            fsm.GetState("Tink React").AddAction(() =>
            {
                gameObject.BroadcastEvent("OnHit");
            }, 0);
            
            fsm.GetState("Charge").DisableAction(5);

            _fsm = fsm;
        }

        public void Fly(ScriptBlock block)
        {
            transform.position = _startPos;
            _speed.Value = block.GetVariable<float>("Speed", 20);
            _quick = block.GetVariable<bool>("Quick");
            _fsm.SendEvent(dir switch
            {
                0 => "CHARGE L",
                1 => "CHARGE R",
                2 => "DIAG",
                3 => "DIAG",
                _ => "DOWN"
            });
        }
    }

    public static void AddComponent<T>(GameObject obj) where T : MonoBehaviour
    {
        obj.AddComponent<T>();
    }

    public class MushroomTablet : Npc
    {
        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("Inspection");
            var idle = fsm.GetState("Idle");
            idle.DisableAction(0);
            idle.DisableAction(1);
            fsm.GetState("Hornet Dialogue").AddAction(() => fsm.SendEvent("CONVO_END"), 0);
            fsm.GetState("Begin Quest?").AddAction(() => fsm.SendEvent("NO"), 0);

            var dlg = (RunDialogue)fsm.GetState("Weaver Dialogue").actions[0];
            dlg.Sheet = "ArchitectMod";
            dlg.Key = text;
            
            fsm.GetState("Dialogue End No").AddAction(() => gameObject.BroadcastEvent("OnFinish"), 0);
        }
    }

    public static void FixTrobbiwork(GameObject obj)
    {
        obj.GetComponent<Animator>().enabled = false;
        obj.RemoveComponent<DeactivateAfterDelay>();
        obj.transform.GetChild(2).gameObject.SetActive(false);
        obj.transform.GetChild(3).gameObject.SetActive(false);
        obj.transform.GetChild(4).gameObject.SetActive(false);
    }

    public class AllyWispRange : MonoBehaviour
    {
        public GameObject source;
        private readonly List<GameObject> _targets = [];
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.GetComponent<HealthManager>()) return;
            _targets.Add(other.gameObject);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            _targets.Remove(other.gameObject);
        }

        private void Update()
        {
            if (!source) return;
            transform.position = source.transform.position;
        }

        public GameObject GetObject()
        {
            _targets.RemoveAll(t => !t);
            return _targets.OrderBy(t => (t.transform.position - transform.position).magnitude)
                .FirstOrDefault();
        }
    }

    public class AllyWisp : MonoBehaviour
    {
        public AllyWispRange range;
    }

    public static void FixAllyWisp(GameObject obj)
    {
        var range = new GameObject($"{obj.name} Range");
        
        var cc2d = range.AddComponent<CircleCollider2D>();
        cc2d.isTrigger = true;
        cc2d.radius = 10;
        var aw = range.AddComponent<AllyWispRange>();
        aw.source = obj;

        obj.AddComponent<AllyWisp>().range = aw;

        var fsm = obj.LocateMyFSM("Control");
        var nt = fsm.GetState("New Target");
        var rt = fsm.GetState("Retry Target");
        nt.DisableAction(0);
        rt.DisableAction(0);
        var target = fsm.FsmVariables.FindFsmGameObject("Target");
        nt.AddAction(() => target.Value = aw.GetObject(), 0);
        rt.AddAction(() => target.Value = aw.GetObject(), 0);
    }

    public class KeepInactive : MonoBehaviour
    {
        private void Update()
        {
            gameObject.SetActive(false);
        }
    }

    public class PreviewState : MonoBehaviour;

    public static void DisableLift(GameObject obj)
    {
        obj.GetComponent<PlayMakerFSM>().enabled = false;
        obj.RemoveComponentsInChildren<HeroPlatformStick>();
    }

    public class MemoryZone : MonoBehaviour
    {
        public string sceneId = string.Empty;
        public string doorId = string.Empty;

        private void Start()
        {
            var fsm = gameObject.LocateMyFSM("FSM");
            var send = fsm.GetState("Send Event");
            send.DisableAction(1);
            send.AddAction(() =>
            {
                GameManager.instance.BeginSceneTransition(new GameManager.SceneLoadInfo
                {
                    SceneName = sceneId,
                    EntryGateName = doorId,
                    EntryDelay = 0,
                    Visualization = GameManager.SceneLoadVisualizations.Default,
                    PreventCameraFadeOut = true,
                    WaitForSceneTransitionCameraFade = false
                });
                GameManager.instance.OnFinishedSceneTransition += HudReturn;

                return;

                void HudReturn()
                {
                    GameManager.instance.OnFinishedSceneTransition -= HudReturn;
                    GameCameras.instance.HUDIn();
                }
            });
        }
    }

    public static void FlipBasicNpc(GameObject obj, bool flip)
    {
        if (flip) {
            obj.transform.SetScaleX(-obj.transform.GetScaleX());
            var npcBase = obj.GetComponentInChildren<NPCControlBase>();
            if (npcBase) npcBase.talkPosition = npcBase.talkPosition switch
            {
                NPCControlBase.TalkPositions.Left => NPCControlBase.TalkPositions.Right,
                NPCControlBase.TalkPositions.Right => NPCControlBase.TalkPositions.Left,
                _ => npcBase.talkPosition
            };
        }
    }
}
