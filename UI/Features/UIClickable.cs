using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// Feature to make a <see cref="UIObject"/> clickable.<br/>
    /// Adds events for mouse button presses and releases, as well as a click event when the mouse button is pressed and released while hovering over the <see cref="UIObject"/>.
    /// </summary>
    public class UIClickable
    {
        /// <summary>
        /// Whether or not the <see cref="UIObject"/> is being pressed by the user.
        /// </summary>
        internal bool IsPressed { get; private set; }

        #region Event Handlers
        /// <summary>
        /// Invoked when a mouse button is released after having clicked on this <see cref="UIObject"/>.
        /// </summary>
        public event UIClickEventHandler? OnMouseUp;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and a mouse button is pressed.
        /// </summary>
        public event UIClickEventHandler? OnMouseDown;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and a mouse button is pressed and released.
        /// </summary>
        public event UIClickEventHandler? OnClick;

        /// <summary>
        /// An event handler for when a user clicks a <see cref="UIObject"/> using the mouse.
        /// </summary>
        /// <param name="sender">The origin of the Click Event.</param>
        /// <param name="e">The pressed button.</param>
        public delegate void UIClickEventHandler(object sender, UIClickEventArgs e);
        #endregion

        /// <summary>
        /// Updates the Clickable feature.
        /// </summary>
        /// <param name="bounds">The bounds to check for clicking in.</param>
        public void Update(Rectangle bounds)
        {
            Vector2 mousePos = Raylib.GetMousePosition();
            bool hovered = Raylib.CheckCollisionPointRec(mousePos, bounds);
            // cannot immediately return when not hovered because we need to check for mouse button releases

            // run checks for every mouse button
            for (int btn = 0; btn < 7; btn++)
            {
                MouseButton button = (MouseButton)btn;

                if (Raylib.IsMouseButtonPressed(button))
                {
                    if (hovered)
                    {
                        IsPressed = true;
                        OnMouseDown?.Invoke(this, new UIClickEventArgs(button));
                    }
                }
                if (Raylib.IsMouseButtonReleased(button))
                {
                    if (IsPressed)
                    {
                        OnMouseUp?.Invoke(this, new UIClickEventArgs(button));
                        IsPressed = false;

                        if (hovered)
                        {
                            OnClick?.Invoke(this, new UIClickEventArgs(button));
                        }
                    }
                }
            }
        }
    }
}
