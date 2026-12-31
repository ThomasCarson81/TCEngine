using Raylib_cs;
using System.Numerics;
using TCEngine.GameObjects;
using TCEngine.GameObjects.Components;
using TCEngine.Graphics;
using TCEngine.UI;
using TCEngine.UI.Features;

namespace TCEngine.SceneManagement
{
    /// <summary>
    /// The context in which a game section runs.<br/>
    /// This is usually an in-game area, level, or menu.
    /// </summary>
    public abstract class Scene
    {
        /// <summary>
        /// The name of the <see cref="Scene"/>
        /// </summary>
        public virtual string Name => GetType().Name;
        /// <summary>
        /// The list of <see cref="GameObject"/>s in and managed by this <see cref="Scene"/>.
        /// </summary>
        public List<GameObject> GameObjects { get; private set; } = [];
        /// <summary>
        /// All <see cref="UIObject"/>s in and managed by this <see cref="Scene"/>.
        /// </summary>
        public Dictionary<int, UIObject> UIObjects { get; private set; } = [];
        /// <summary>
        /// The ID of the currently focused <see cref="UIObject"/>, or null if no object is focused.
        /// </summary>
        public int? FocusedUIObjectID
        {
            get;
            set
            {
                if (field == value) // avoid redundant sets
                {
                    return;
                }
                if (value == null) // unfocus currently focused
                {
                    if (field != null)
                        UIObjects[(int)field].Focusable?.Focused = false;
                    field = null;
                    return;
                }
                if (!UIObjects.TryGetValue((int)value, out UIObject? uiObj)) // target not found
                {
                    Debug.LogError("UIObject not found. Unfocusing all.");
                    field = null;
                    return;
                }
                if (uiObj == null) // target found but somehow is null
                {
                    Debug.LogError("UIObject is null. Unfocusing all");
                    field = null;
                    return;
                }
                if (!uiObj.Enabled || uiObj.Focusable == null) // target isn't focusable or is disabled
                {
                    Debug.LogError("UIObject cannot be focused. Unfocusing all.");
                    field = null;
                    return;
                }
                uiObj.Focusable?.Focused = true;
                if (field != null)
                    UIObjects[(int)field].Focusable?.Focused = false;
                field = value;
            }
        }
        /// <summary>
        /// The main <see cref="Camera"/> for the <see cref="Scene"/>.<br/>
        /// Used to draw in world space.
        /// </summary>
        public Camera MainCamera = new(); // not get set to be able to access camera properties 

        /// <summary>
        /// Called to create the <see cref="Scene"/>
        /// </summary>
        internal void Create()
        {
            OnCreate();
        }
        /// <summary>
        /// Called once when the scene is created
        /// </summary>
        public virtual void OnCreate() { }
        internal void Enter()
        {
            Camera.Active = MainCamera;
            OnEnter();
        }
        /// <summary>
        /// Called every time the scene is activated
        /// </summary>
        public virtual void OnEnter() { }
        internal void Exit()
        {
            OnExit();
        }
        /// <summary>
        /// Called every time the scene is deactivated
        /// </summary>
        public virtual void OnExit() { }
        internal void Destroy()
        {
            OnDestroy();
        }
        /// <summary>
        /// Called once when the scene is removed permanently
        /// </summary>
        public virtual void OnDestroy() { }
        /// <summary>
        /// The main update loop for the scene, called every frame
        /// </summary>
        internal void Update()
        {
            foreach (GameObject obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    obj.Update();
                    obj.UpdateComponents();
                }
            }
            MainCamera.Update();
            OnUpdate();
        }
        /// <summary>
        /// Called every frame after the <see cref="Scene"/> updates its <see cref="GameObject"/>s.
        /// </summary>
        public virtual void OnUpdate() { }
        /// <summary>
        /// Called every frame to update <see cref="UIObject"/>s.
        /// </summary>
        internal void UpdateUI()
        {
            CheckForUIFocusChange();
            foreach (UIObject uiObj in UIObjects.Values)
            {
                if (uiObj.Enabled)
                {
                    uiObj.Update();
                }
            }
            OnUpdateUI();
        }
        /// <summary>
        /// Called every frame after <see cref="UpdateUI"/> updates <see cref="UIObject"/>s.
        /// </summary>
        public virtual void OnUpdateUI() { }
        private void CheckForUIFocusChange()
        {
            if (Raylib.IsMouseButtonPressed(MouseButton.Left))
            {
                // if not colliding with any clickable & focusable UIObject, set focusedID to null
                Vector2 mousePosition = Raylib.GetMousePosition();
                bool collision = false;
                foreach (UIObject uiObj in UIObjects.Values)
                {
                    if (CanBeClickFocused(uiObj) && Collides(uiObj, mousePosition))
                    {
                        collision = true;
                        FocusedUIObjectID = uiObj.ID;
                    }
                }
                if (!collision)
                {
                    FocusedUIObjectID = null;
                }
            }
        }
        /// <summary>
        /// Checks if a <see cref="UIObject"/> can be focused by clicking on it.<br/>
        /// <see cref="UIObject"/>s can be focused if they are enabled and have the <see cref="UIFocusable"/> and <see cref="UIClickable"/> features.
        /// </summary>
        /// <param name="uiObject">The <see cref="UIObject"/> to check.</param>
        /// <returns>True if <paramref name="uiObject"/> can be focused by clicking, false otherwise.</returns>
        private static bool CanBeClickFocused(UIObject uiObject)
        {
            return uiObject.Enabled && uiObject.Focusable != null && uiObject.Clickable != null;
        }
        /// <summary>
        /// Checks if a point collides with a <see cref="UIObject"/>.
        /// </summary>
        /// <param name="uiObject">The <see cref="UIObject"/> to check.</param>
        /// <param name="position">The point to check.</param>
        /// <returns>True if they overlap, false otherwise.</returns>
        private static bool Collides(UIObject uiObject, Vector2 position)
        {
            return Raylib.CheckCollisionPointRec(position, uiObject.Bounds);
        }
        /// <summary>
        /// The main interval update loop for the scene, called between every frame
        /// </summary>
        internal void IntervalUpdate()
        {
            foreach (var obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    obj.IntervalUpdate();
                    obj.IntervalUpdateComponents();
                }
            }
            OnIntervalUpdate();
        }
        /// <summary>
        /// Called between every frame after the <see cref="Scene"/> updates its <see cref="Component"/>s' interval logic.
        /// </summary>
        public virtual void OnIntervalUpdate() { }
        /// <summary>
        /// Used to draw the scene's background. <br/>
        /// Rendered behind all other content
        /// </summary>
        internal void DrawBackground()
        {
            Screen.DrawBackground();
            OnDrawBackground();
        }
        /// <summary>
        /// Called after <see cref="DrawBackground"/> is finished.
        /// </summary>
        public virtual void OnDrawBackground() { }
        /// <summary>
        /// Used to draw the scene's main content, in world space
        /// </summary>
        internal void Draw() 
        {
            MainCamera.BeginMode();
            foreach (GameObject obj in GameObjects)
            {
                if (obj.Visible)
                {
                    obj.Draw();
                    obj.DrawComponents();
                }
            }
            Camera.EndMode();
            OnDraw();
        }
        /// <summary>
        /// Called after <see cref="Draw"/> is finished.
        /// Used to draw the scene's main content, in world space
        /// </summary>
        public virtual void OnDraw() { }
        /// <summary>
        /// Used to draw the scene's UI elements, in screen space.<br/>
        /// Rendered in front of the main content.
        /// </summary>
        internal void DrawUI()
        {
            foreach (UIObject uiObj in UIObjects.Values)
            {
                if (uiObj.Enabled)
                    uiObj.Draw();
            }
            OnDrawUI();
        }
        /// <summary>
        /// Called after <see cref="DrawUI"/> to draw UI elements, in screen space.<br/>
        /// Rendered in front of the main content.
        /// </summary>
        public virtual void OnDrawUI() { }
        /// <summary>
        /// Used to draw debug information for the scene.<br/>
        /// Rendered in front of all other content.<br/>
        /// Drawn in screen space.
        /// </summary>
        internal void DrawDebug()
        {
            if (!Debug.DrawGameObjectDebugInfo)
                return;
            foreach (var obj in GameObjects)
            {
                if (obj.Enabled && obj.DrawDebugInfo)
                {
                    obj.DrawDebug();
                    obj.DrawDebugComponents();
                }
            }
            OnDrawDebug();
        }
        /// <summary>
        /// Called after <see cref="DrawDebug"/> to draw debug information for the scene.<br/>
        /// Rendered in front of all other content.<br/>
        /// Drawn in screen space. For world space, please use <see cref="Camera.WorldToScreenSpace(System.Numerics.Vector2)"/>
        /// </summary>
        public virtual void OnDrawDebug() { }
        /// <summary>
        /// Adds a <see cref="GameObject"/> to the scene.
        /// </summary>
        /// <param name="obj">The <see cref="GameObject"/> to add.</param>
        internal void AddGameObject(GameObject obj)
        {
            GameObjects.Add(obj);
            OnAddGameObject();
        }
        /// <summary>
        /// Called after <see cref="AddGameObject(GameObject)"/> is finished.
        /// </summary>
        public virtual void OnAddGameObject() { }
        /// <summary>
        /// Removes a <see cref="GameObject"/> from the scene.<br/>
        /// If <paramref name="obj"/> is not in the scene, an error is logged.
        /// </summary>
        /// <param name="obj">The object to remove.</param>
        internal void RemoveGameObject(GameObject obj) {
            if (!GameObjects.Remove(obj))
            {
                Debug.LogWarning($"GameObject '{obj}' not found in scene '{Name}'");
            }
            OnRemoveGameObject();
        }
        /// <summary>
        /// Called after <see cref="RemoveGameObject(GameObject)"/> is finished.
        /// </summary>
        public virtual void OnRemoveGameObject() { }
        /// <summary>
        /// Adds a <see cref="UIObject"/> to the scene.
        /// </summary>
        /// <param name="obj">The <see cref="UIObject"/> to add.</param>
        internal void AddUIObject(UIObject obj)
        {
            UIObjects.Add(obj.ID, obj);
            OnAddUIObject();
        }
        /// <summary>
        /// Called after <see cref="AddUIObject(UIObject)"/> is finished.
        /// </summary>
        public virtual void OnAddUIObject() { }
        /// <summary>
        /// Removes a <see cref="UIObject"/> from the scene.<br/>
        /// If <paramref name="obj"/> is not in the scene, an error is logged.
        /// </summary>
        /// <param name="obj">The object to remove.</param>
        internal void RemoveUIObject(UIObject obj)
        {
            if (!UIObjects.Remove(obj.ID))
            {
                Debug.LogWarning($"UIObject '{obj}' not found in scene '{Name}'");
            }
            OnRemoveUIObject();
        }
        /// <summary>
        /// Called after <see cref="RemoveUIObject(UIObject)"/> is finished.
        /// </summary>
        public virtual void OnRemoveUIObject() { }

        internal void UpdateSoundPitches()
        {
            Debug.LogInfo("Scene.UpdateSoundPitches()");
            foreach (var obj in GameObjects)
            {
                if (obj.Enabled)
                {
                    Debug.LogInfo($"Updating sound pitch for GameObject: {obj}");
                    obj.UpdateSoundPitches();
                }
            }
        }
    }
}
