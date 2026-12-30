using System.Numerics;
using TCEngine.GameObjects;
using Raylib_cs;
using TCEngine.UI;
using TCEngine.UI.Features;
using TCEngine.Graphics;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// Used to render debug information to the screen.<br/>
    /// There should only be one object with this component in a scene.
    /// </summary>
    public class DebugRenderer : Component, IDebugDrawableComponent, IUpdatableComponent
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

        private readonly UIObject lblFPS = new()
        {
            Position = new Vector2(Screen.Width - 150, 5),
            Size = new Vector2(150, 50),
            Text = new UIText()
            {
                Text = "FPS: --",
                Color = Color.White,
                FontSize = 20,
                CenterText = false,
                Spacing = 10,
                TextShadow = true
            }
        };
        private readonly UIObject lblAnimations = new()
        {
            Position = new Vector2(5, 5),
            Size = new Vector2(100, 50),
            Text = new UIText()
            {
                Text = "Animations: --",
                Color = Color.White,
                FontSize = 20,
                CenterText = false,
                Spacing = 10,
                TextShadow = true
            }
        };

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
            lblFPS.OwningScene = owner.OwningScene;
            lblAnimations.OwningScene = owner.OwningScene;
        }

        /// <summary>
        /// Draws debug information to the screen.
        /// </summary>
        public void DrawDebug()
        {
            if (DrawFPS)
            {
                int fps = Raylib.GetFPS();
                lblFPS.Text?.Color = DebugTextColor(fps, Screen.TargetFPS);
                lblFPS.Text?.Text = $"FPS: {fps}";
            }
            if (DrawAnimationCount)
            {
                lblAnimations.Text?.Text = $"Animations: {Animator.ActiveAnimations}";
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

        /// <summary>
        /// Updates the enabled state of the animation and FPS labels based on the owner and display settings.
        /// </summary>
        /// <remarks>Disables both labels when the owner is null or disabled. When the owner is enabled,
        /// enables each label according to its corresponding display setting.</remarks>
        public void Update()
        {
            if (Owner == null || !Owner.Enabled)
            {
                lblAnimations.Enabled = false;
                lblFPS.Enabled = false;
            }
            else
            {
                if (DrawAnimationCount)
                    lblAnimations.Enabled = true;
                if (DrawFPS)
                    lblFPS.Enabled = true;
            }
        }
    }
}