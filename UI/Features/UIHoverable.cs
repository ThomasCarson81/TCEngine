using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// Feature to make a <see cref="UIObject"/> hoverable.<br/>
    /// </summary>
    public class UIHoverable
    {
        /// <summary>
        /// Whether or not the <see cref="UIObject"/> is currently being hovered over by the mouse cursor.<br/>
        /// </summary>
        public bool IsHovered { get; private set; } = false;

        /// <summary>
        /// Event that is invoked when the mouse cursor enters the bounds of the <see cref="UIObject"/>.<br/>
        /// </summary>
        public event EventHandler? HoverEnter;

        /// <summary>
        /// Event that is invoked when the mouse cursor exits the bounds of the <see cref="UIObject"/>.<br/>
        /// </summary>
        public event EventHandler? HoverExit;

        /// <summary>
        /// Checks if the mouse cursor is hovering over the <see cref="UIObject"/> and invokes the appropriate events.<br/>
        /// </summary>
        /// <param name="bounds">The bounds of the <see cref="UIObject"/>.</param>
        public void Update(Rectangle bounds)
        {
            Vector2 mousePos = Raylib.GetMousePosition();
            
            bool wasHovered = IsHovered;
            IsHovered = Raylib.CheckCollisionPointRec(mousePos, bounds);

            if (!wasHovered && IsHovered)
                HoverEnter?.Invoke(this, EventArgs.Empty);
            else if (wasHovered && !IsHovered)
                HoverExit?.Invoke(this, EventArgs.Empty);
        }
    }
}
