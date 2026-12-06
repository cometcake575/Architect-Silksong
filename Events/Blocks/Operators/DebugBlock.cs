using System.Collections.Generic;
using Architect.Utils;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Architect.Events.Blocks.Operators;

public class DebugBlock : ScriptBlock
{
    protected override IEnumerable<(string, string)> InputVars => [("Data", "Any")];

    public string DebugName = string.Empty;
    
    protected override string Name => "Debug";

    private static GameObject _canvasObj;

    public static void Init()
    {
        _canvasObj = new GameObject("[Architect] Debug Canvas");
        Object.DontDestroyOnLoad(_canvasObj);
        _canvasObj.SetActive(false);

        _canvasObj.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = _canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        var vlg = _canvasObj.AddComponent<VerticalLayoutGroup>();
        vlg.childAlignment = TextAnchor.UpperRight;
        vlg.childForceExpandHeight = false;
        vlg.childForceExpandWidth = false;
        vlg.padding = new RectOffset(0, 10, 35, 0);
        
        _canvasObj.AddComponent<GraphicRaycaster>();
    }

    public static void Toggle() => _canvasObj.SetActive(!_canvasObj.activeSelf);
    
    public override GameObject SetupReference()
    {
        var label = UIUtils.MakeLabel($"Debug {BlockId}", _canvasObj, Vector2.zero,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f));
        var dd = label.gameObject.AddComponent<DebugDisplay>();
        dd.text = label.textComponent;
        dd.Block = this;
        
        var obj = new GameObject($"[Architect] Debug Tether {BlockId}");
        obj.AddComponent<Tether>().target = label.gameObject;
        return obj;
    }

    private class Tether : MonoBehaviour
    {
        public GameObject target;
        
        private void OnDestroy() => Destroy(target);
    }

    private class DebugDisplay : MonoBehaviour
    {
        public Text text;
        public DebugBlock Block;

        private void Update()
        {
            if (!text || Block == null) return;
            text.text = $"{Block.DebugName}: {Block.GetVariable<object>("Data")?.ToString() ?? "Null"}";
        }
    }
}