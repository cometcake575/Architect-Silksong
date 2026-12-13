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
    private static readonly int Desaturation = Shader.PropertyToID("_Desaturation");
    private static readonly int Brightness = Shader.PropertyToID("_Brightness");
    private static readonly int Contrast = Shader.PropertyToID("_Contrast");
    private static readonly int CanHueShift = Shader.PropertyToID("_CanHueShift");
    private static readonly int CanContrast = Shader.PropertyToID("_CanContrast");
    public string targetId;
    public bool startApplied = true;
    public bool recursive = true;
    
    public float setHue;
    public float setSat;
    public float setBri;
    public float setCon;

    private bool _setup;
    
    public GameObject target;
    
    public void Apply(float fadeTime)
    {
        Apply(fadeTime, setHue, setSat, setBri, setCon);
    }
    
    public void Apply(float fadeTime, float hue, float saturation, float brightness, float contrast)
    {
        if (!target) return;

        // Actually uses desaturation
        saturation = 1 - saturation;

        if (recursive)
        {
            foreach (var sprite in target.GetComponentsInChildren<tk2dSprite>())
            {
                if (fadeTime == 0) DoApply(sprite, hue, saturation, brightness, contrast);
                else StartCoroutine(ApplyRoutine(sprite, fadeTime, hue, saturation, brightness, contrast));
            }
        }
        else
        {
            var sprite = GetComponent<tk2dSprite>();
            if (!sprite) return;
            if (fadeTime == 0) DoApply(sprite, hue, saturation, brightness, contrast);
            else StartCoroutine(ApplyRoutine(sprite, fadeTime, hue, saturation, brightness, contrast));
        }
    }

    private static IEnumerator ApplyRoutine(tk2dSprite sprite, float fadeTime, float hue, float saturation, float brightness, float contrast)
    {
        if (!sprite.renderer) yield break;
        sprite.EnableKeyword("CAN_HUESHIFT");
        sprite.EnableKeyword("CAN_CONTRAST");
        sprite.EnableKeyword("CAN_DESATURATE");
        
        var block = new MaterialPropertyBlock();
        sprite.renderer.GetPropertyBlock(block);
        block.SetFloat(CanHueShift, 1);
        block.SetFloat(CanContrast, 1);

        var startHue = block.GetFloat(HueShift);
        var startDesat = block.GetFloat(Desaturation);
        var startBrightness = block.GetFloat(Brightness);
        var startContrast = block.GetFloat(Contrast);

        var time = 0f;
        while (time < fadeTime)
        {
            var t = Mathf.Clamp01(time / fadeTime);
            block.SetFloat(HueShift, Mathf.Lerp(startHue, hue, t));
            block.SetFloat(Desaturation, Mathf.Lerp(startDesat, saturation, t));
            block.SetFloat(Brightness, Mathf.Lerp(startBrightness, brightness, t));
            block.SetFloat(Contrast, Mathf.Lerp(startContrast, contrast, t));
            sprite.renderer.SetPropertyBlock(block);
            time += Time.deltaTime;
            yield return null;
        }
        
        block.SetFloat(HueShift, hue);
        block.SetFloat(Desaturation, saturation);
        block.SetFloat(Brightness, brightness);
        block.SetFloat(Contrast, contrast);
        sprite.renderer.SetPropertyBlock(block);
    }

    private static void DoApply(tk2dSprite sprite, float hue, float saturation, float brightness, float contrast)
    {
        if (!sprite.renderer) return;
        
        sprite.EnableKeyword("CAN_HUESHIFT");
        sprite.EnableKeyword("CAN_CONTRAST");
        sprite.EnableKeyword("CAN_DESATURATE");
        
        var block = new MaterialPropertyBlock();
        sprite.renderer.GetPropertyBlock(block);
        
        block.SetFloat(CanHueShift, 1);
        block.SetFloat(CanContrast, 1);
        
        block.SetFloat(HueShift, hue);
        block.SetFloat(Desaturation, saturation);
        block.SetFloat(Brightness, brightness);
        block.SetFloat(Contrast, contrast);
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