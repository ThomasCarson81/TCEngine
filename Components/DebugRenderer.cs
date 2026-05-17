using System.Numerics;
using TCEngine.GameObjects;
using Raylib_cs;
using TCEngine.UIold;

namespace TCEngine.Components
{
    /// <summary>
    /// Used to render debug information to the screen.<br/>
    /// There should only be one object with this component in a scene.
    /// </summary>
    public class DebugRenderer : Component, IDebugDrawableComponent
    {
        private bool drawFPS = true;
        private bool drawAnimationCount = true;
        
        /// <summary>
        /// Whether to render the current FPS to the screen.
        /// </summary>
        public bool DrawFPS
        {
            get => drawFPS;
            set
            {
                drawFPS = value;
                lblFPS.Enabled = drawFPS;
            }
        }

        /// <summary>
        /// Whether to render the current number of animations to the screen. 
        /// </summary>
        public bool DrawAnimationCount
        {
            get => drawAnimationCount;
            set
            {
                drawAnimationCount = value;
                lblAnimations.Enabled = drawAnimationCount;
            }
        }

        private readonly Label lblFPS;
        private readonly Label lblAnimations;
    
        /// <summary>
        /// Used to render debug information to the screen.<br/>
        /// There should only be one object with this component in a scene.
        /// <param name="owner">The <see cref="GameObject"/> to attach to</param>
        /// </summary>
        public DebugRenderer(GameObject owner) : base(owner)
        {
            if (owner.OwningScene == null)
            {
                throw new ArgumentNullException(nameof(owner.OwningScene));
            }
            lblFPS = new Label(
                owner.OwningScene, $"FPS: {Raylib.GetFPS()}", 
                new Vector2(Screen.Width - 220,0), new Vector2(5, 1000), 
                Color.White, 20, true, 10
            );
            lblAnimations = new Label(
                owner.OwningScene, "Animations: 0",
                new Vector2(0, 0), new Vector2(5, 100),
                Color.White, 20, true, 10
            );
        }

        /// <summary>
        /// Draws debug information to the screen.
        /// </summary>
        public void DrawDebug()
        {
            if (DrawFPS)
            {
                int fps = Raylib.GetFPS();
                lblFPS.Colour = DebugTextColor(fps, Screen.TargetFPS);
                lblFPS.Text = $"FPS: {fps}";
            }
            if (DrawAnimationCount)
            {
                lblAnimations.Text = $"Animations: {Animator.ActiveAnimations}";
            }
        }
        
        /// <summary>
        /// Calculates a text color for debug values such as FPS
        /// </summary>
        /// <param name="value">The current value</param>
        /// <param name="targetValue">The target value</param>
        /// <returns>The <see cref="Color"/> for the debug text</returns>
        private static Color DebugTextColor(int value, int targetValue)
        {
            Color color;
            if (value > 1.1 * targetValue)
            {
                color = Color.Pink; // too high
            }
            else if (value > 0.9 * targetValue)
            {
                color = Color.Green; // about right
            }
            else if (value > 0.3 * targetValue)
            {
                color = Color.Yellow; // a little too low
            }
            else
            {
                color = Color.Red; // concerningly low
            }
            return color;
        }
    }
}