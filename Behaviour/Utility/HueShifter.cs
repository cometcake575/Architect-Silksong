using System.Collections;
using Architect.Events.Blocks.Objects;
using Architect.Placements;
using Architect.Prefabs;
using Architect.Utils;
using UnityEngine;

namespace Architect.Behaviour.Utility;

public class HueShifter : PreviewableBehaviour
{
    private static readonly int HueShift = Shader.PropertyToID("_HueShift");
    private static readonly int CanHueShift = Shader.PropertyToID("_CanHueShift");
    public string targetId;
    public bool startApplied = true;
    public bool recursive = true;
    public float setHue;

    private bool _setup;
    
    public GameObject target;
    
    public void Apply(float fadeTime)
    {
        Apply(fadeTime, setHue);
    }
    
    public void Apply(float fadeTime, float hue)
    {
        if (!target) return;

        if (recursive)
        {
            foreach (var sprite in target.GetComponentsInChildren<tk2dSprite>())
            {
                StartCoroutine(DoApply(sprite, fadeTime, hue));
            }
        }
        else
        {
            var sprite = GetComponent<tk2dSprite>();
            if (!sprite) return;
            StartCoroutine(DoApply(sprite, fadeTime, hue));
        }
    }

    private static IEnumerator DoApply(tk2dSprite sprite, float fadeTime, float hue)
    {
        if (!sprite.renderer) yield break;
        sprite.EnableKeyword("CAN_HUESHIFT");
        
        var block = new MaterialPropertyBlock();
        sprite.renderer.GetPropertyBlock(block);
        block.SetFloat(CanHueShift, 1);

        var startHue = block.GetFloat(HueShift);

        var t = 0f;
        while (t < fadeTime)
        {
            block.SetFloat(HueShift, Mathf.Lerp(startHue, hue, Mathf.Clamp01(t / fadeTime)));
            sprite.renderer.SetPropertyBlock(block);
            t += Time.deltaTime;
            yield return null;
        }
        
        block.SetFloat(HueShift, hue);
        sprite.renderer.SetPropertyBlock(block);
    }
    
    private void Update()
    {
        if (isAPreview) return;
        
        if (!_setup)
        {
            _setup = true;

            GameObject t;
            if (target) t = target;
            else if (!PlacementManager.TryGetValue(targetId, out t))
            {
                t = ObjectUtils.FindGameObject(targetId);
                if (!t) return;
            }
            
            var prefab = t.GetComponent<Prefab>();
            if (prefab)
            {
                foreach (var spawn in prefab.spawns)
                {
                    var go = Instantiate(gameObject);
                    go.transform.position = transform.position - t.transform.position + spawn.transform.position;
                    go.GetComponent<ObjectColourer>().target = spawn;
                    
                    var obrs = GetComponents<ObjectBlock.ObjectBlockReference>();
                    foreach (var obr in obrs)
                    {
                        obr.Spawns.Add(go);
                        go.AddComponent<ObjectBlock.ObjectBlockReference>().Block = obr.Block;
                    }
                }
                return;
            }

            target = t;
            
            if (startApplied) Apply(0);
        }
    }
}