using Raylib_cs;
using System.Numerics;
using TCEngine.SceneManagement;

namespace TCEngine.UIold
{
    /// <summary>
    /// A <see cref="UIObject"/> intended to be clicked by the user to perform an action.
    /// </summary>
    public class Button : UIObject
    {
        private bool highlighted = false;
        /// <summary>
        /// Highlight the <see cref="Button"/> when it is clicked by the user.
        /// </summary>
        public bool HighlightOnClick { get; set; }
        /// <summary>
        /// Highlight the <see cref="Button"/> when the user scrolls the mouse wheel on it.
        /// </summary>
        public bool HighlightOnScroll { get; set; }
        
        /// <summary>
        /// The colour the <see cref="Button"/> should return to when it stops being highlighted
        /// </summary>
        protected Color DefaultColor { get; set; }
        /// <summary>
        /// The colour the <see cref="Button"/> should turn when it becomes highlighted. 
        /// </summary>
        public Color HighlightedColor { get; set; }
        /// <summary>
        /// Creates an instance of the <see cref="Button"/> class with the given parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> in which this <see cref="Button"/> exists</param>
        /// <param name="position">The position on the screen this <see cref="Button"/> should be rendered.</param>
        /// <param name="size">The size of the <see cref="Button"/>'s interactable area on the screen.</param>
        /// <param name="color">The colour the <see cref="Button"/> should be rendered in</param>
        /// <param name="rounded">Whether to draw the <see cref="Button"/> with rounded corners.</param>
        /// <param name="highlightOnClick">Highlight the <see cref="Button"/> when it is clicked by the user.</param>
        /// <param name="highlightOnScroll">Highlight the <see cref="Button"/> when the user scrolls on it.</param>
        public Button(Scene scene, Vector2 position, Vector2 size, Color color, bool rounded, bool highlightOnClick, bool highlightOnScroll)
            : base(scene, position, size, color, rounded)
        {
            drawRect = true;
            DefaultColor = color;
            HighlightedColor = new Color(Math.Clamp(color.R + 20, 0, 255), Math.Clamp(color.G + 20, 0, 255), Math.Clamp(color.B + 20, 0, 255));
            OnMouseDown += MouseDown;
            OnMouseUp += MouseUp;
            OnScrollUp += Scroll;
            OnScrollDown += Scroll;
            HighlightOnClick = highlightOnClick;
            HighlightOnScroll = highlightOnScroll;
        }
        private void MouseDown(object? sender, UIEventArgs e)
        {
            if (HighlightOnClick)
                Highlight(sender, e);
        }
        private void MouseUp(object? sender, UIEventArgs e)
        {
            if (HighlightOnClick)
                UnHighlight(sender, e);
        }
        private void Highlight(object? sender, UIEventArgs e)
        {
            color = HighlightedColor;
        }
        private void UnHighlight(object? sender, UIEventArgs e)
        {
            color = DefaultColor;
        }
        private void Scroll(object? sender, UIEventArgs e)
        {
            if (HighlightOnScroll)
            {
                Highlight(sender, e);
                highlighted = true;
            }
        }
        /// <summary>
        /// Updates the button, adjusting colour based on highlighting status.
        /// </summary>
        public override void OnUpdate()
        {
            if (Raylib.GetTime() > lastScrollTime + 5 * scrollCooldown && highlighted)
            {
                highlighted = false;
                UnHighlight(this, new(MouseButton.Middle));
            }
        }
    }
}