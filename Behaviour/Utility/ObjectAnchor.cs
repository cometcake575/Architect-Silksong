using System;
using System.Collections.Generic;
using System.Linq;
using Architect.Content.Custom;
using Architect.Events.Blocks.Objects;
using Architect.Placements;
using Architect.Prefabs;
using Architect.Storage;
using Architect.Utils;
using GlobalEnums;
using JetBrains.Annotations;
using TeamCherry.Splines;
using UnityEngine;
using UnityEngine.Animations;

namespace Architect.Behaviour.Utility;

[DefaultExecutionOrder(0)]
public class ObjectAnchor : PreviewableBehaviour
{
    private static readonly Material TrailMaterial = new(Shader.Find("Sprites/Default"));
    
    public string targetId = "";
    public GameObject overrideTarget;
    public string parentId = "";
    
    public float trackDistance;
    public float startOffset;
    public float speed;
    public float rotationSpeed;
    public float smoothing;
    public float startRotation;
    public float pauseTime;

    public bool customParent;
    
    public bool moving = true;
    
    public bool stickPlayer = true;
    
    public float rotation;
    
    private float _currentRotationSpeed;
    private float _currentSpeed;
    private bool _startFlipped;
    private bool _flipped;
    private float _offset;
    private float _pauseRemaining;

    private bool _setup;
    private bool _checkSetup;

    private Vector3 _startPos;
    private PositionConstraint _constraint;
    private ConstraintSource _constraintSource;
    private AnchorReference _anchorRef;
    private RigidbodyConstraints2D _rigidbodyConstraints;
    [CanBeNull] private Rigidbody2D _rb2d;

    private MonoBehaviour _disableWhenMoving;
    
    // Used for preview
    private Vector3 _previewPos;
    private bool _previewInMotion;
    private TrailRenderer _previewTrail;

    private void Start()
    {
        if (isAPreview) return;
        var anchorParent = new GameObject("[Architect] Anchor Parent").transform;
        anchorParent.SetPosition2D(transform.position);
        transform.SetParent(anchorParent, true);
    }

    private void Setup()
    {
        _setup = true;

        GameObject target;
        if (overrideTarget) target = overrideTarget;
        else if (!PlacementManager.TryGetValue(targetId, out target))
        {
            if (_checkSetup) return;
            target = ObjectUtils.FindGameObject(targetId);
            if (!target)
            {
                _checkSetup = true;
                if (isAPreview) _setup = false;
                return;
            }
        }

        if (!isAPreview)
        {
            var prefab = target.GetComponent<Prefab>();
            if (prefab)
            {
                gameObject.SetActive(false);
                foreach (var spawn in prefab.spawns)
                {
                    var go = Instantiate(gameObject);
                    go.RemoveComponentsInChildren<ObjectBlock.ObjectBlockReference>();
                    go.transform.position = (transform.position - target.transform.position + spawn.transform.position)
                        .Where(z: 0);
                    go.GetComponent<ObjectAnchor>().overrideTarget = spawn;
                    
                    var obrs = GetComponents<ObjectBlock.ObjectBlockReference>();
                    foreach (var obr in obrs)
                    {
                        obr.Spawns.Add(go);
                        var nObr = go.AddComponent<ObjectBlock.ObjectBlockReference>();
                        nObr.canEvent = false;
                        nObr.Block = obr.Block;
                    }
                    go.SetActive(true);
                }
                gameObject.SetActive(true);
            }
            
            if (!PlacementManager.TryGetValue(parentId, out var parent)) parent = ObjectUtils.FindGameObject(targetId);
            if (parent)
            {
                customParent = true;
                var sp = parent.GetComponent<SplineObjects.SplinePoint>();
                if (sp && sp.spline) SetupSpline(sp);
                else
                {
                    var eh = parent.GetComponent<EnemyHook>();
                    transform.parent.SetParent(eh ? eh.hm.transform : parent.transform, true);
                }
            }
        }

        Reset();

        if (speed < 0)
        {
            _startFlipped = true;
            _flipped = true;
        }

        // Moving platform fix so the player sticks to the platform
        // Uses a Motion Parent object as the parent and not the anchor itself as the anchor can be disabled
        if (!isAPreview)
        {
            var b = target.layer == 8 && target.GetComponent<Collider2D>();
            var stickTarget = target;
            foreach (var col in target.GetComponentsInChildren<Collider2D>())
            {
                if (b) break;
                stickTarget = col.gameObject;
                b = stickTarget.layer == 8;
            }

            if (b && stickPlayer)
            {
                if (!target.transform.parent)
                {
                    var motionParent = new GameObject("[Architect] Motion Parent").transform;
                    target.transform.position = Vector3.zero;
                    target.transform.SetParent(motionParent);
                }

                stickTarget.AddComponent<StickPlayer>().target = target.transform.parent;
                target = target.transform.parent.gameObject;
            }
        }

        foreach (var spl in target.GetComponentsInChildren<SplineBase>())
        {
            spl.preventCulling = true;
        }

        if (target.GetComponent<ObjectAnchor>())
        {
            target = target.transform.parent.gameObject;
        }
        
        _startPos = transform.localPosition;
        _startPos.z = target.transform.position.z;
        
        // Rope physics fix to target the pinned joint instead
        var comp = target.GetComponentInChildren<HingeJoint2D>();
        if (comp)
        {
            _startPos += comp.transform.position - target.transform.position;
            target = comp.gameObject;
            
            transform.localPosition = _startPos;
        }
        
        _constraint = target.GetOrAddComponent<PositionConstraint>();
        _anchorRef = target.GetOrAddComponent<AnchorReference>();
        
        // Gets AmbientSway if present to disable it
        _disableWhenMoving = target.GetComponent<AmbientSway>();
        
        _rb2d = target.GetComponentInChildren<Rigidbody2D>();

        _constraintSource = new ConstraintSource
        {
            sourceTransform = transform,
            weight = 1
        };
        _constraint.AddSource(_constraintSource);

        transform.localPosition = _startPos;
        
        if (isAPreview)
        {
            _previewTrail = target.GetOrAddComponent<TrailRenderer>();
            _previewTrail.Clear();
            _previewTrail.material = TrailMaterial;
            _previewTrail.startWidth = 0.1f;
            _previewTrail.time = 60;
            _previewTrail.enabled = false;
            _previewInMotion = false;
        }
        else
        {
            _constraint.constraintActive = true;
            _anchorRef.activeAnchors++;
            if (_disableWhenMoving) _disableWhenMoving.enabled = false;
            if (_rb2d)
            {
                _rigidbodyConstraints = _rb2d.constraints;
                _rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
            }
        }
    }
    
    private SplineAnchor _splineAnchor;

    public void Reset()
    {
        if (_flipped != _startFlipped)
        {
            _flipped = !_flipped;
            speed = -speed;
            rotationSpeed = -rotationSpeed;
        }
        
        _offset = startOffset;
        rotation = startRotation + transform.rotation.eulerAngles.z;
        _currentSpeed = speed;
        
        if (_splineAnchor) _splineAnchor.Reset();
    }

    private void OnDisable()
    {
        if (!_constraint) return;
        _anchorRef.activeAnchors--;
        
        List<ConstraintSource> sources = [];
        _constraint.GetSources(sources);
        _constraint.SetSources(sources.Where(o => o.sourceTransform != transform).ToList());
        
        if (_anchorRef.activeAnchors > 0) return;
        _constraint.constraintActive = false;
        if (_disableWhenMoving) _disableWhenMoving.enabled = true;
        if (_rb2d && !isAPreview) _rb2d.constraints = _rigidbodyConstraints;
        
        if (isAPreview) ReleasePreview();
    }

    private void OnEnable()
    {
        if (!_constraint) return;
        _anchorRef.activeAnchors++;

        _constraint.AddSource(_constraintSource);
        
        _constraint.constraintActive = true;
        if (_disableWhenMoving) _disableWhenMoving.enabled = false;
        if (_rb2d) _rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
    }

    private void Update()
    {
        if (!_setup || (!_constraint && isAPreview && Settings.Preview.IsPressed)) Setup();
        if (!_constraint) return;

        if (isAPreview)
        {
            var key = Settings.Preview.IsPressed;

            switch (key)
            {
                case true when !_previewInMotion:
                    _previewPos = _constraint.transform.localPosition;
                    _constraint.constraintActive = true;
                    var po = _constraint.GetComponent<ObjectPlacement.PreviewObject>();
                    if (po) _constraint.translationOffset = po.offset;
                    
                    _previewInMotion = true;
                    _offset = startOffset;

                    if (_flipped != _startFlipped)
                    {
                        _flipped = !_flipped;
                        speed = -speed;
                        rotationSpeed = -rotationSpeed;
                    }

                    _currentSpeed = speed;
                    _currentRotationSpeed = rotationSpeed;
                    rotation = startRotation;
                    _pauseRemaining = 0;
                    
                    _previewTrail.Clear();
                    break;
                case false:
                {
                    ReleasePreview();
                    return;
                }
            }
        }

        if (!moving && !isAPreview) return;

        if (_rb2d) _rb2d.linearVelocity = Vector2.zero;
        
        if (_pauseRemaining > 0)
        {
            _pauseRemaining -= Time.deltaTime;
            if (_pauseRemaining < 0)
            {
                _offset += _currentSpeed * -_pauseRemaining;
                _pauseRemaining = 0;
            }
            else return;
        }

        if (_offset >= trackDistance && !_flipped)
        {
            _flipped = true;

            speed = -speed;
            rotationSpeed = -rotationSpeed;
        }
        else if (_offset <= 0 && _flipped)
        {
            _flipped = false;

            speed = -speed;
            rotationSpeed = -rotationSpeed;
        }
        
        var radians = rotation * Mathf.Deg2Rad;

        var newPos = _startPos + new Vector3(Mathf.Cos(radians), Mathf.Sin(radians), 0) * _offset;
        transform.localPosition = newPos;

        var prevSpeed = _currentSpeed;

        _offset += _currentSpeed * Time.deltaTime;
        
        _currentSpeed = Mathf.Lerp(_currentSpeed, speed,
            smoothing <= 0 ? 1 : Mathf.Min(Time.deltaTime / smoothing, 1));

        if ((prevSpeed < 0 && _currentSpeed > 0) || (prevSpeed > 0 && _currentSpeed < 0))
        {
            _pauseRemaining = pauseTime;
            if (!isAPreview) gameObject.BroadcastEvent("OnReverse");
        }

        _currentRotationSpeed = Mathf.Lerp(_currentRotationSpeed, rotationSpeed,
            smoothing <= 0 ? 1 : Mathf.Min(Time.deltaTime / smoothing, 1));
        rotation += _currentRotationSpeed * Time.deltaTime;
        
        if (_previewTrail) _previewTrail.enabled = true;
    }

    private void ReleasePreview()
    {
        if (!_previewInMotion) return;
        
        _constraint.constraintActive = false;
        _constraint.gameObject.transform.position = _previewPos;
        _previewInMotion = false;
        _previewTrail.enabled = false;
        _previewTrail.Clear();
    }

    public static void Init()
    {
        typeof(HeroController).Hook(nameof(HeroController.TakeDamage),
            (Action<HeroController, GameObject, CollisionSide, int, HazardType, DamagePropertyFlags, bool> orig, 
                HeroController self, 
                GameObject go, 
                CollisionSide damageSide, 
                int damageAmount, 
                HazardType hazardType, 
                DamagePropertyFlags damagePropertyFlags,
                bool playWoundAudio) =>
            {
                orig(self, go, damageSide, damageAmount, hazardType, damagePropertyFlags, playWoundAudio);
                if (hazardType != HazardType.ENEMY && 
                    hazardType != HazardType.NON_HAZARD && 
                    hazardType != HazardType.EXPLOSION) LeavePlayer(HeroController.instance.gameObject);
            });
        
        TrailMaterial.SetColor(Shader.PropertyToID("_Color"), new Color(1, 0, 0, 0.2f));
    }

    private static void LeavePlayer(GameObject obj)
    {
        var component1 = obj.GetComponent<HeroController>();
        if (component1) component1.SetHeroParent(null);
        else obj.transform.SetParent(null);
        var component2 = obj.GetComponent<Rigidbody2D>();
        if (!component2) return;
        component2.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void SetupSpline(SplineObjects.SplinePoint sp)
    {
        var splineAnchor = new GameObject(name + " Spline Anchor")
        {
            transform = { position = sp.transform.position.Where(z: transform.GetPositionZ()) }
        };

        _splineAnchor = splineAnchor.AddComponent<SplineAnchor>();
        _splineAnchor.anchor = gameObject;
        if (sp.spline.splines.Contains(sp))
        {
            _splineAnchor.startTime = (sp.spline.splines.IndexOf(sp)+1) * 25;
            _splineAnchor.Reset();
        }

        _splineAnchor.spline = sp.spline;

        var pc = transform.parent.gameObject.AddComponent<PositionConstraint>();
        
        pc.AddSource(new ConstraintSource
        {
            sourceTransform = splineAnchor.transform,
            weight = 1
        });

        pc.translationOffset = transform.position - sp.transform.position;
        
        pc.constraintActive = true;
    }

    public class SplineAnchor : MonoBehaviour
    {
        public SplineObjects.Spline spline;
        public GameObject anchor;

        public float startTime;
        public float time;

        private bool _started;

        private void LateUpdate()
        {
            if (!_started)
            {
                _started = true;
                return;
            }

            var pc = spline.actualSpline.GetPointCount() - 1;
            if (time > pc)
            {
                time %= pc;
                anchor.BroadcastEvent("OnTrackEnd");
            }
            var index = Mathf.FloorToInt(time) % pc;
            
            var p1 = spline.actualSpline.GetPoint(index).Position;
            var p2 = spline.actualSpline.GetPoint(index + 1).Position;

            transform.SetPosition2D(Vector3.Lerp(p1, p2, time % 1) + spline.transform.position);

            time += Time.deltaTime * spline.speed / Vector3.Distance(p1, p2);
        }

        public void Reset() => time = startTime;
    }

    public class StickPlayer : MonoBehaviour
    {
        public Transform target;
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            var collisionObject = collision.gameObject;
            if (collisionObject.layer != 9) return;
            var component1 = collisionObject.GetComponent<HeroController>();
            if (component1) component1.SetHeroParent(target);
            else collisionObject.transform.SetParent(target);
            var component2 = collisionObject.GetComponent<Rigidbody2D>();
            if (!component2) return;
            component2.interpolation = RigidbodyInterpolation2D.None;
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            var collisionObject = collision.gameObject;
            if (collisionObject.layer != 9) return;
            LeavePlayer(collisionObject);
        }
    }

    public class AnchorReference : MonoBehaviour
    {
        public int activeAnchors;
    }
}