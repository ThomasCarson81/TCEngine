using TCEngine.GameObjects.Components;
using TCEngine.SceneManagement;

namespace TCEngine.GameObjects.Presets
{
    /// <summary>
    /// Object for displaying debug information on the screen.
    /// </summary>
    public class Debugger : GameObject
    {
        /// <summary>
        /// The component used to render debug info to the screen.
        /// </summary>
        public DebugRenderer debugRenderer;
        
        /// <summary>
        /// Constructor for the <see cref="Debugger"/> object.
        /// </summary>
        /// <param name="scene">The scene to be instantiated in</param>
        /// <param name="enabled">Whether to immediately begin rendering debug info</param>
        public Debugger(Scene scene, bool enabled) : base(scene, enabled, true, true) 
        {
            debugRenderer = new(this);
        }
    }
}
