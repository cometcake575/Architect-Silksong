using GlobalEnums;
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Architect.Config;
using Architect.Config.Types;
using Architect.Content.Preloads;
using Architect.Events.Blocks.Outputs;
using Architect.Multiplayer;
using Architect.Objects;
using Architect.Objects.Categories;
using Architect.Objects.Groups;
using Architect.Objects.Placeable;
using Architect.Objects.Tools;
using Architect.Placements;
using Architect.Prefabs;
using Architect.Storage;
using Architect.Utils;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Architect.Editor;

public static class EditManager
{
    public const int ACTIVE_OBJECT_INDEX = 9; 
    
    public static bool IsEditing;
    public static bool ReloadRequired;
    public static bool IgnoreControlRelinquished;
    
    public static int Layer
    {
        get;
        set
        {
            field = value;
            EditorUI.LayerName.text = $"Layer\n{value}";
            EditorUI.LayerToggle.text = FlippedLayers.Contains(value) != ShowLayersByDefault ? "X" : "";
            foreach (var o in SelectedObjects) o.SetLayer(value);
            foreach (var obj in PlacementManager.GetLevelData().Placements) obj.RefreshColour();
        }
    }
    
    // Config open when not paused
    private static bool _configOpen;
    public static bool ConfigOpen => _configOpen || EditingObject != null;
    // Mouse is in config editing zone
    private static bool EditingConfig =>
        ConfigOpen &&
        (Input.mousePosition.x < Screen.width * 0.35f || Input.mousePosition.x > Screen.width * 0.85f);
    
    public static bool ShowLayersByDefault = true;
    public static readonly List<int> FlippedLayers = [];

    public static readonly List<Func<bool>> ToggleChecks = [];
    
    private static float _lastEditToggle;

    private static int _hotbarIndex;
    private static int _loadedHotbar = -1; 

    public static int HotbarIndex
    {
        get => EditingObject != null ? ACTIVE_OBJECT_INDEX : _hotbarIndex;
        private set
        {
            _hotbarIndex = value;
            UpdateUIWithHotbar();
        }
    }

    public static void UpdateUIWithHotbar()
    {
        EditorUI.RefreshAttributeControls(false);
        EditorUI.RefreshItem();

        EditorUI.RotationText.text = CurrentRotation.ToString(CultureInfo.InvariantCulture);
        EditorUI.ZText.text = CurrentZ.ToString(CultureInfo.InvariantCulture);
        EditorUI.ScaleText.text = CurrentScale.ToString(CultureInfo.InvariantCulture);
        
        CursorManager.NeedsRefresh = true;
        CursorManager.ObjectChanged = true;
    }

    private static void ClearEditingObject()
    {
        if (EditingObject == null) return;
        EditingObject.ClearHoverColour();
        
        EditingObject = null;
        EditorUI.PositionOptions.SetActive(false);
        EditorUI.ObjectIdLabel.textComponent.text = string.Empty;
        
        UpdateUIWithHotbar();
    }

    public static readonly SelectableObject[] HotbarCurrentObject =
        [CursorObject.Instance, BlankObject.Instance, BlankObject.Instance,
        BlankObject.Instance, BlankObject.Instance, BlankObject.Instance,
        BlankObject.Instance, BlankObject.Instance, BlankObject.Instance,
        BlankObject.Instance];
    
    public static readonly bool[] HotbarCurrentlyFlipped = [false, false, false, false, false, false, false, false, false, false];
    public static readonly float[] HotbarCurrentRotation = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0];
    public static readonly float[] HotbarCurrentScale = [1, 1, 1, 1, 1, 1, 1, 1, 1, 1];
    public static readonly float[] HotbarCurrentZ = [0, 0, 0, 0, 0, 0, 0, 0, 0, 0];

    public static readonly List<(string, string, int)>[] HotbarReceivers = [[], [], [], [], [], [], [], [], [], []];
    public static readonly List<(string, string)>[] HotbarBroadcasters = [[], [], [], [], [], [], [], [], [], []];
    public static readonly Dictionary<string, ConfigValue>[] HotbarConfig = [[], [], [], [], [], [], [], [], [], []];
    
    public static SelectableObject CurrentObject
    {
        get => HotbarCurrentObject[HotbarIndex];
        set => HotbarCurrentObject[HotbarIndex] = value;
    }

    public static bool CurrentlyFlipped
    {
        get => HotbarCurrentlyFlipped[HotbarIndex];
        set => HotbarCurrentlyFlipped[HotbarIndex] = value;
    }

    public static float CurrentRotation
    {
        get => HotbarCurrentRotation[HotbarIndex];
        set => HotbarCurrentRotation[HotbarIndex] = value;
    }
    
    public static float CurrentScale
    {
        get => HotbarCurrentScale[HotbarIndex];
        set => HotbarCurrentScale[HotbarIndex] = value;
    }
    
    public static float CurrentZ
    {
        get => HotbarCurrentZ[HotbarIndex];
        set => HotbarCurrentZ[HotbarIndex] = value;
    }

    public static List<(string, string, int)> Receivers => HotbarReceivers[HotbarIndex];
    public static List<(string, string)> Broadcasters => HotbarBroadcasters[HotbarIndex];
    public static Dictionary<string, ConfigValue> Config => HotbarConfig[HotbarIndex]; 
    
    public static bool LoadPos;
    private static Vector3 _posToLoad;

    public static Vector3 NoclipPos;
    
    private static float _lastX;
    private static float _lastY;
    
    private static string _validLastPosScene;
    
    private static bool HasValidLastPos
    {
        get => _validLastPosScene == GameManager.instance.sceneName;
        set => _validLastPosScene = value ? GameManager.instance.sceneName : "";
    }

    public static ObjectPlacement HoveredObject;
    public static ObjectPlacement EditingObject;

    public static void Init()
    {
        typeof(GameManager).Hook("EnterHero", OnSceneLoad);
        
        typeof(InputHandler).Hook("SetCursorVisible", EnableCursor);
        
        typeof(QuitToMenu).Hook("Start", (Func<QuitToMenu, IEnumerator> orig, QuitToMenu self) =>
            {
                IsEditing = false;
                _configOpen = false;
                ClearEditingObject();
                return orig(self); 
            });
        
        typeof(HeroController).Hook(nameof(HeroController.CanTakeDamage), BlockActionOrInvul);
        
        typeof(HeroController).Hook(nameof(HeroController.CanTakeDamageIgnoreInvul), BlockActionOrInvul);

        typeof(HeroController).Hook(nameof(HeroController.CanOpenInventory), 
            (Func<HeroController, bool> orig, HeroController self) => 
                (!Settings.BlockInventoryInEditMode.Value || !IsEditing) && orig(self));

        typeof(HeroController).Hook(nameof(HeroController.CanDash), BlockAction);
        
        typeof(HeroController).Hook(nameof(HeroController.CanHarpoonDash), BlockAction);

        typeof(PersistentBoolItem).Hook("Awake", (Action<PersistentBoolItem> orig, PersistentBoolItem self) =>
        {
            if (Settings.TestMode.Value && self.gameObject.name.StartsWith("[Architect] "))
            {
                self.OnGetSaveState += (out value) => value = self.DefaultValue;
                self.enabled = false;
            }
            orig(self);
        });

        typeof(PersistentIntItem).Hook("Awake", (Action<PersistentIntItem> orig, PersistentIntItem self) =>
        {
            if (Settings.TestMode.Value && self.gameObject.name.StartsWith("[Architect] "))
            {
                self.OnGetSaveState += (out value) => value = self.DefaultValue;
                self.enabled = false;
            }
            orig(self);
        });
        
        SetupGroupSelectionBox();
    }

    private static bool BlockAction(Func<HeroController, bool> orig, HeroController self) => !IsEditing && orig(self);
    
    private static bool BlockActionOrInvul(Func<HeroController, bool> orig, HeroController self) => !InvulBlock.Invulnerable && !IsEditing && orig(self);

    public static void TryFindEmptySlot()
    {
        if (!Input.GetKey(KeyCode.LeftAlt)) return;
        
        if (CurrentObject == BlankObject.Instance) return;
        
        for (var i = _hotbarIndex; i < 9; i++)
        {
            if (HotbarCurrentObject[i] == BlankObject.Instance)
            {
                HotbarIndex = i;
                return;
            }
        }
        
        for (var i = 0; i < _hotbarIndex; i++)
        {
            if (HotbarCurrentObject[i] == BlankObject.Instance)
            {
                HotbarIndex = i;
                return;
            }
        }
    }

    public static void SetRotation(float rotation)
    {
        CurrentRotation = rotation;
        EditorUI.RotationText.text = (rotation % 360).ToString(CultureInfo.InvariantCulture);
        CursorManager.NeedsRefresh = true;
    }

    public static void SetScale(float scale)
    {
        CurrentScale = scale;
        EditorUI.ScaleText.text = scale.ToString(CultureInfo.InvariantCulture);
        CursorManager.NeedsRefresh = true;
    }

    public static void SetZ(float offset)
    {
        CurrentZ = offset;
        EditorUI.ZText.text = offset.ToString(CultureInfo.InvariantCulture);
        CursorManager.NeedsRefresh = true;
    }

    public static void Update()
    {
        // Update UI
        var paused = GameManager.instance.isPaused;
        var actions = InputHandler.Instance.inputActions;

        if (!EditingConfig && !paused && (!HeroController.instance.controlReqlinquished || IgnoreControlRelinquished) &&
            !LoadPos && !HeroController.instance.cState.dead &&
            HeroController.instance.transitionState == HeroTransitionState.WAITING_TO_TRANSITION
            && !HeroController.instance.transform.parent)
        {
            if (Settings.ToggleEditor.WasPressed && ToggleChecks.All(f => f())) ToggleEditor(!IsEditing);
            else if (ReloadRequired) ReloadScene();
        }

        EditorUI.RefreshVisibility(IsEditing, paused);

        // Noclip
        if (IsEditing || LoadPos) DoNoclip(actions, paused);

        if (!IsEditing) return;

        if (Settings.OpenConfig.WasPressed && !EditingConfig && !paused)
        {
            _configOpen = !_configOpen;
        }

        if (paused)
        {
            var left = actions.Left.WasPressed;
            var right = actions.Right.WasPressed;
            if (left != right) EditorUI.Shift(right ? 1 : -1);
        }

        PlayerData.instance.isInvincible = true;

        HeroController.instance.ResetHardLandingTimer();

        if (EditingConfig) return;

        if (!paused && !ConfigOpen)
        {
            var hotbarIndex = -1;
            if (Input.GetKeyDown(KeyCode.Alpha1)) hotbarIndex = 0;
            else if (Input.GetKeyDown(KeyCode.Alpha2)) hotbarIndex = 1;
            else if (Input.GetKeyDown(KeyCode.Alpha3)) hotbarIndex = 2;
            else if (Input.GetKeyDown(KeyCode.Alpha4)) hotbarIndex = 3;
            else if (Input.GetKeyDown(KeyCode.Alpha5)) hotbarIndex = 4;
            else if (Input.GetKeyDown(KeyCode.Alpha6)) hotbarIndex = 5;
            else if (Input.GetKeyDown(KeyCode.Alpha7)) hotbarIndex = 6;
            else if (Input.GetKeyDown(KeyCode.Alpha8)) hotbarIndex = 7;
            else if (Input.GetKeyDown(KeyCode.Alpha9)) hotbarIndex = 8;

            if (hotbarIndex != -1)
            {
                if (Settings.LoadHotbar.IsPressed)
                {
                    ArchitectPlugin.Instance.StartCoroutine(StorageManager.LoadHotbar(hotbarIndex));
                    EditorUI.DisplayHotbarText($"Loaded hotbar {hotbarIndex + 1}");
                }
                else if (Settings.SaveHotbar.IsPressed)
                {
                    StorageManager.SaveHotbar(hotbarIndex);
                    EditorUI.DisplayHotbarText($"Saved hotbar {hotbarIndex + 1}");
                }
                else HotbarIndex = hotbarIndex;
            }
            else if (Settings.NextHotbar.WasPressed)
            {
                if (Input.GetKey(KeyCode.LeftShift)) _loadedHotbar--;
                else _loadedHotbar++;
                if (_loadedHotbar >= 9) _loadedHotbar = 0;
                if (_loadedHotbar < 0) _loadedHotbar = 8;
                ArchitectPlugin.Instance.StartCoroutine(StorageManager.LoadHotbar(_loadedHotbar));
                EditorUI.DisplayHotbarText($"Loaded hotbar {_loadedHotbar + 1}");
            }

            foreach (var (keybind, index) in ToolObject.Keybinds)
            {
                if (keybind.WasPressed) EditorUI.SetItem(index);
            }
        }

        var hover = false;
        if (CurrentObject is PlaceableObject placeable)
        {
            if (!paused) ApplyEditChanges(placeable);

            if (Settings.SaveObject.WasPressed && placeable is not PrefabObject)
            {
                SavedCategory.AddPrefab(
                    new SavedObject(placeable.PreparePlacement(new Vector3(0, 0, CurrentZ), null, out _)));
                if (EditorUI.CurrentCategory == SavedCategory.Instance) EditorUI.DoRefreshCurrentPage();
            }

            if (Settings.Overwrite.IsPressed || Settings.GrabId.IsPressed) hover = true;
        }

        if (!paused && (hover || CurrentObject is ToolObject { Highlight: true }))
        {
            var newObj = PlacementManager.FindObject(Input.mousePosition);
            if (HoveredObject != newObj)
            {
                HoveredObject?.ClearHoverColour();

                newObj?.SetHoverColour();
                HoveredObject = newObj;
            }
        }
        else if (HoveredObject != null)
        {
            HoveredObject.ClearHoverColour();
            HoveredObject = null;
        }

        // Checks left click input
        var b1 = Input.GetMouseButtonDown(0);
        var c1 = Input.GetMouseButtonDown(1);
        var b2 = Input.GetMouseButton(0);

        // Refresh the group selection box if group selection is active
        if (_groupSelecting) RefreshGroupSelection(!b2 || paused || Settings.Preview.IsPressed);

        // Checks if the object is the drag tool
        var dragObj = CurrentObject is DragObject;
        // If objects are selected
        if (SelectedObjects.Count > 0)
        {
            // If the selection should not persist, release it
            if (Settings.Preview.IsPressed || (CurrentObject is not EraserObject && !dragObj))
                StopIfDragging(true);

            // Only runs if actively dragging objects
            else if (_dragging)
            {
                // If left click was released, stop dragging, let go of objects if multi select not pressed
                if (!b2) StopIfDragging(!Settings.MultiSelect.IsPressed);
                // Stop dragging if the game is paused, and release objects
                else if (paused) StopIfDragging(true);
                // If the dragging should continue, update it
                else UpdateDragging();
            }
        }

        // Only runs if selecting the drag object and not currently dragging objects
        if (dragObj && !_dragging)
        {
            // Copy
            if (Settings.Copy.WasPressed) CopySelection();
            // Paste
            if (Settings.Paste.WasPressed) PasteToSelection();
        }

        // Reset room code
        if (!b2 || paused) ResetObject.RestartDelay();

        if (paused) ClearEditingObject();
        else if (EditingObject == null)
        {
            // Click/release code based on input
            if (b1 || b2) CurrentObject.Click(Input.mousePosition, b1);
            else if (Input.GetMouseButtonUp(0)) CurrentObject.Release();
            if (c1) CurrentObject.RightClick(Input.mousePosition);
        }
        else if (b1) ClearEditingObject();

        if (EditingObject != null) return;

        // Undo/Redo code
        var undo = Settings.Undo.WasPressed;
        var redo = Settings.Redo.WasPressed;
        if (!undo && !redo) return;

        if (UIUtils.BlockActions) return;
        
        if (undo) ActionManager.UndoLast();
        if (redo) ActionManager.RedoLast();
    }

    // Placement is copied object, Vector3 is offset from cursor when copied
    private static readonly List<(ObjectPlacement, Vector3)> CopiedObjects = [];

    private static void CopySelection()
    {
        CopiedObjects.Clear();
        var worldPos = GetWorldPos(Input.mousePosition);
        foreach (var obj in SelectedObjects)
        {
            CopiedObjects.Add((obj, worldPos - obj.GetPos()));
        }
    }

    private static void PasteToSelection()
    {
        StopIfDragging(true);
        
        var wp = GetWorldPos(Input.mousePosition);

        var converts = new Dictionary<string, string>();
        foreach (var (obj, _) in CopiedObjects)
        {
            converts[obj.GetId()] = Guid.NewGuid().ToString()[..8];
        }

        List<ObjectPlacement> newPlacements = [];
        
        foreach (var (obj, offset) in CopiedObjects)
        {
            var updatedConfig = new List<ConfigValue>();

            foreach (var conf in obj.Config)
                switch (conf)
                {
                    case StringConfigValue value:
                    {
                        var val = value.GetValue();
                        updatedConfig.Add(converts.TryGetValue(val, out var convert)
                            ? ConfigurationManager.DeserializeConfigValue(conf.GetTypeId(), convert)
                            : conf);
                        break;
                    }
                    case IdConfigValue value:
                    {
                        var val = value.GetValue();
                        updatedConfig.Add(converts.TryGetValue(val, out var convert)
                            ? ConfigurationManager.DeserializeConfigValue(conf.GetTypeId(), convert)
                            : conf);
                        break;
                    }
                    default:
                        updatedConfig.Add(conf);
                        break;
                }

            newPlacements.Add(new ObjectPlacement(
                obj.GetPlacementType(),
                wp - offset,
                converts[obj.GetId()],
                obj.IsFlipped(),
                obj.GetRotation(),
                obj.GetScale(),
                false,
                Layer,
                obj.Broadcasters,
                obj.Receivers,
                updatedConfig.ToArray()
            ));
        }

        ActionManager.SceneActionManager.PerformAction(new PlaceObjects(newPlacements));
        foreach (var obj in newPlacements)
        {
            ToggleSelectedObject(obj, false);
        }
    }

    private static void EnableCursor(Action<InputHandler, bool> orig, InputHandler self, bool value)
    {
        if (IsEditing)
        {
            if (!GameManager.instance.isPaused && CurrentObject is PlaceableObject && !ConfigOpen)
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.None;
            }
            else orig(self, true);
            return;
        }
        
        orig(self, value);
    }

    private static void ApplyEditChanges(PlaceableObject placeable)
    {
        if (CurrentObject?.DisableTransformations ?? true) return;
        if (Settings.Flip.WasPressed)
        {
            CurrentlyFlipped = !CurrentlyFlipped;
            CursorManager.NeedsRefresh = true;
        }

        if (Settings.ScaleUp.IsPressed) SetScale(CurrentScale + Time.deltaTime);
        if (Settings.ScaleDown.IsPressed) SetScale(CurrentScale - Time.deltaTime);

        if (Settings.ZForward.IsPressed) SetZ(CurrentZ - Time.deltaTime * 10);
        if (Settings.ZBackward.IsPressed) SetZ(CurrentZ + Time.deltaTime * 10);

        var group = placeable.GetRotationGroup();
        if (Settings.UnsafeRotation.IsPressed) group = RotationGroup.All;

        float i;
        if (group == RotationGroup.All && Settings.Rotate.IsPressed) i = Time.deltaTime * 60;
        else if (Settings.Rotate.WasPressed)
            i = group switch
            {
                RotationGroup.Vertical => 180,
                RotationGroup.Three => 90,
                RotationGroup.Four => 90,
                RotationGroup.Eight => 45,
                _ => 0
            };
        else return;
        if (Settings.InvertRotate.IsPressed) i = -i;

        var rot = CurrentRotation + i;
        if (group == RotationGroup.Three && Mathf.Approximately(rot, 180)) rot = 270;
        SetRotation(rot);
    }

    public static void ToggleEditor(bool target)
    {
        if (IsEditing == target) return;
        if (!PreloadManager.HasPreloaded) return;
        if (PrefabManager.InPrefabScene) return;
        if (GameManager.instance.sceneName.EndsWith("_Title")) return;
        if (Time.time - _lastEditToggle < 1) return;

        IgnoreControlRelinquished = false;
        
        NoclipPos = HeroController.instance.transform.position;
        
        if (IsEditing && _dragging) StopIfDragging(true);
        if (IsEditing && Input.GetMouseButton(0)) CurrentObject.Release();

        _lastEditToggle = Time.time;
        foreach (var o in SceneManager.GetActiveScene().GetRootGameObjects()
                     .SelectMany(o => o.GetComponentsInChildren<TransitionPoint>())) 
            o.gameObject.SetActive(false);
        IsEditing = !IsEditing;
        _configOpen = false;
        ClearEditingObject();

        InvulBlock.Invulnerable = false;

        EditorUI.DoRefreshCurrentPage();
        
        GlobalArchitectData.Instance.CurrentMapId = ""; 
        HeroController.instance.ExitUpdraft();
        
        if (!IsEditing) PlayerData.instance.isInvincible = false;
        else
        {
            var roarS = GameManager.instance.gameCams.gameObject.transform.Find("Roar Wave Emitter Small");
            if (roarS) roarS.transform.position = new Vector3(-99999, -99999);
            var roar = GameManager.instance.gameCams.gameObject.transform.Find("Roar Wave Emitter");
            if (roar) roar.transform.position = new Vector3(-99999, -99999);
            
            ScreenFaderUtils.SetColour(Color.clear);
            GameCameras.instance.HUDIn();
        }
        
        ReloadScene();
        
        StorageManager.SaveScene(GameManager.instance.sceneName, PlacementManager.GetLevelData());
        StorageManager.SaveScene(StorageManager.GLOBAL, PlacementManager.GetGlobalData());
        StorageManager.SaveWorkshopData();
    }
    
    #region Scene Reloading
    private static void OnSceneLoad(Action<GameManager> orig, GameManager self)
    {
        if (self.sceneName == "Temp") return;
        if (LoadPos)
        {
            self.entryGateName = null;
            HeroController.instance.transform.position = _posToLoad;
            LoadPos = false;
            NoclipPos = _posToLoad;
            ArchitectPlugin.Instance.StartCoroutine(StayAtPosToLoad());
            GameCameras.instance.cameraController.SetMode(CameraController.CameraMode.FOLLOWING);

            if (CoopManager.Instance.IsActive()) CoopManager.Instance.RefreshRoom();
            
            GameManager.instance.cameraCtrl.StopFreeze();
            var lockArea = SceneManager.GetActiveScene().GetRootGameObjects()
                .SelectMany(o => o.GetComponentsInChildren<CameraLockArea>())
                .FirstOrDefault(o => o.InsideCount > 0);
            if (lockArea) lockArea.OnInsideStateChanged(true);

            ArchitectPlugin.Instance.StartCoroutine(SendEnteredSceneEvent());
        }

        if (HoveredObject != null)
        {
            HoveredObject.ClearHoverColour();
            HoveredObject = null;
        }
        
        SelectedObjects.Clear();
        _groupSelecting = false;
        _groupSelectionBox.gameObject.SetActive(false);

        orig(self);
    }

    private static IEnumerator StayAtPosToLoad()
    {
        var t = 0f;
        while (t < 0.5f)
        {
            if (!HeroController.instance) yield break;
            HeroController.instance.transform.position = _posToLoad;
            t += Time.deltaTime;
            yield return null;
        }
    }

    private static IEnumerator SendEnteredSceneEvent()
    {
        yield return new WaitForSeconds(0.1f);
        EventRegister.SendEvent("HERO ENTERED SCENE");
    }

    // Reloads the current scene, in order to refresh objects or update edit mode
    // Stores the player's current position in _posToLoad in order to keep them in the same place
    public static void ReloadScene()
    {
        if (HeroController.instance.transform.parent)
        {
            ReloadRequired = true;
            return;
        }
        
        ReloadRequired = false;
        IgnoreControlRelinquished = false;
        
        LoadPos = true;
        _posToLoad = HeroController.instance.transform.position;
        
        GameManager.instance.ChangeToScene(GameManager.instance.sceneName, "", 0);
    }
    #endregion
    
    private static void DoNoclip(HeroActions actions, bool paused)
    {
        if (!LoadPos && !EditingConfig)
        {
            var up = actions.Up.IsPressed;
            var down = actions.Down.IsPressed;
            var left = actions.Left.IsPressed;
            var right = actions.Right.IsPressed;

            var speed = actions.Dash.IsPressed ? 35 : 20;
            
            if (!paused && up != down) NoclipPos += (up ? Vector3.up : Vector3.down) * (Time.deltaTime * speed);
            if (!paused && left != right) NoclipPos += (left ? Vector3.left : Vector3.right) * (Time.deltaTime * speed);
        }

        if (HeroController.instance.transitionState == HeroTransitionState.WAITING_TO_TRANSITION)
            HeroController.instance.transform.position = NoclipPos;
        else NoclipPos = HeroController.instance.transform.position;
    }

    public static void RegisterLastPos(Vector2 pos)
    {
        _lastX = pos.x;
        _lastY = pos.y;
        HasValidLastPos = true;
    }

    public static Vector3 GetWorldPos(Vector3 mousePosition, bool lockAxisApplies = false, float offset = 0)
    {
        var cam = GameCameras.instance.cameraController.cam;
        mousePosition.z = -cam.transform.position.z + offset;
        var pos = cam.ScreenToWorldPoint(mousePosition);
        
        if (lockAxisApplies && Settings.LockAxis.IsPressed && HasValidLastPos)
        {
            if (Math.Abs(_lastX - pos.x) > Math.Abs(_lastY - pos.y)) pos.y = _lastY;
            else pos.x = _lastX;
        }

        return pos;
    }

    public static void ClearAttributes()
    {
        Broadcasters.Clear();
        Receivers.Clear();
        Config.Clear();
    }

    public static readonly List<ObjectPlacement> SelectedObjects = [];

    public static void ToggleSelectedObject(ObjectPlacement placement, bool startDragging)
    {
        if (Settings.Preview.IsPressed) return;
        
        if (SelectedObjects.Contains(placement))
        {
            SelectedObjects.Remove(placement);
            placement.ClearDraggedColour();
            return;
        }
        
        SelectedObjects.Add(placement);
        placement.SetDraggedColour();
        
        if (startDragging) BeginDragging();
    }
    
    private static bool _dragging;
    
    private static bool _groupSelecting;
    private static Vector3 _groupSelectionCorner;
    private static GroupSelectionBox _groupSelectionBox;

    private static readonly int Color1 = Shader.PropertyToID("_Color");

    public static void StartGroupSelect()
    {
        _groupSelectionCorner = GetWorldPos(Input.mousePosition);
        _groupSelecting = true;

        _groupSelectionBox.gameObject.SetActive(true);
        _groupSelectionBox.transform.position = _groupSelectionCorner;
        _groupSelectionBox.width = 0;
        _groupSelectionBox.height = 0;
        _groupSelectionBox.UpdateOutline();
    }

    private static void StopGroupSelect(Vector3 worldPos)
    {
        _groupSelectionBox.gameObject.SetActive(false);

        foreach (var obj in PlacementManager.GetLevelData().Placements
                     .Where(obj => obj.IsWithinZone(_groupSelectionCorner, worldPos)))
            ToggleSelectedObject(obj, false);

        _groupSelecting = false;
    }
    
    private static void RefreshGroupSelection(bool release)
    {
        var wp = GetWorldPos(Input.mousePosition);
        if (release)
        {
            StopGroupSelect(wp);
            return;
        }

        _groupSelectionBox.width = wp.x - _groupSelectionCorner.x;
        _groupSelectionBox.height = wp.y - _groupSelectionCorner.y;
        _groupSelectionBox.UpdateOutline();
    }

    public static void BeginDragging()
    {
        _dragging = true;

        var worldPos = GetWorldPos(Input.mousePosition);
        foreach (var obj in SelectedObjects)
        {
            obj.StartMove(worldPos);
        }
    }

    private static void UpdateDragging()
    {
        var worldPos = GetWorldPos(Input.mousePosition);
        foreach (var obj in SelectedObjects) obj.Move(worldPos);
    }

    public static void StopIfDragging(bool release)
    {
        // Placement, new pos, old pos
        List<(ObjectPlacement, Vector3, Vector3)> movements = [];

        foreach (var obj in SelectedObjects)
        {
            movements.Add((obj, obj.GetPos(), obj.FinishMove()));
            if (release) obj.ClearDraggedColour();
        }

        if (_dragging)
        {
            ActionManager.SceneActionManager.PerformAction(new MoveObjects(movements));
            _dragging = false;
        }

        if (release) SelectedObjects.Clear();
    }

    private static void SetupGroupSelectionBox()
    {
        var box = new GameObject("[Architect] Group Selection Box");
        Object.DontDestroyOnLoad(box);
        box.SetActive(false);

        var particleMaterial = new Material(Shader.Find("Sprites/Default"));
        particleMaterial.SetColor(Color1, new Color(0, 1, 0, 0.3f));
        box.AddComponent<LineRenderer>().material = particleMaterial;

        _groupSelectionBox = box.AddComponent<GroupSelectionBox>();
    }
}