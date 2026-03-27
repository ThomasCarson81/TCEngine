using TCEngine.Components;
using TCEngine.SceneManagement;

namespace TCEngine.GameObjects
{
    public class Debugger : GameObject
    {
        public DebugRenderer debugRenderer;
        
        public Debugger(Scene scene, bool enabled) : base(scene, enabled, true, true) 
        {
            debugRenderer = new(this);
        }
    }
}
