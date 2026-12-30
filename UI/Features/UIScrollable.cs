using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.Timing;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// Feature that allows a <see cref="UIObject"/> to be scrollable with the mouse wheel.<br/>
    /// </summary>
    public class UIScrollable
    {
        /// <summary>
        /// The delay in seconds between instances of scroll events invoking when the user scrolls on the <see cref="UIObject"/>.<br/>
        /// Set to 0 to invoke on every frame.
        /// </summary>
        private const float scrollCooldown = 0.01f;
        /// <summary>
        /// The last time the user scrolled on this <see cref="UIObject"/>.<br/>
        /// Used to calculate time since scrolling to check for new scrolls after <see cref="scrollCooldown"/>.
        /// </summary>
        private float lastScrollTime = -1000;

        /// <summary>
        /// Whether the scroll cooldown is unaffected by <see cref="Time.TimeScale"/>.<br/>
        /// </summary>
        public bool UseUnscaledTime { get; set; } = true;

        #region Event Handlers
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and the mouse wheel is scrolled up.
        /// </summary>
        public event UIScrollEventHandler? OnScrollUp;
        /// <summary>
        /// Invoked when the mouse cursor is on this <see cref="UIObject"/> and the mouse wheel is scrolled down.
        /// </summary>
        public event UIScrollEventHandler? OnScrollDown;

        /// <summary>
        /// An event handler for when a user scrolls on <see cref="UIObject"/> using the mouse.
        /// </summary>
        /// <param name="sender">The origin of the Scroll Event.</param>
        /// <param name="e">The direction and magnitude of the scroll.</param>
        public delegate void UIScrollEventHandler(object sender, UIScrollEventArgs e);
        #endregion

        /// <summary>
        /// Checks if the mouse scrolls over this <see cref="UIObject"/> and invokes the appropriate scroll events if it does.<br/>
        /// </summary>
        /// <param name="bounds">The bounds of the <see cref="UIObject"/> to check for scrolling.</param>
        public void Update(Rectangle bounds)
        {
            Vector2 mousePos = Raylib.GetMousePosition();

            if (!Raylib.CheckCollisionPointRec(mousePos, bounds))
                return; // return if UIObject is not hovered

            if (Raylib.GetMouseWheelMoveV() != Vector2.Zero) // if the mouse wheel moved on this object
            {
                float currentTime = UseUnscaledTime ? Time.ElapsedTimeUnscaled : Time.ElapsedTime;
                if (currentTime > lastScrollTime + scrollCooldown) // if scroll cooldown is over
                {
                    int scrollDirection = (int)Raylib.GetMouseWheelMoveV().Y;
                    if (scrollDirection > 0) // up
                    {
                        OnScrollUp?.Invoke(this, new UIScrollEventArgs(scrollDirection));
                    }
                    else if (scrollDirection < 0) // down
                    {
                        OnScrollDown?.Invoke(this, new UIScrollEventArgs(scrollDirection));
                    }
                    lastScrollTime = currentTime;
                }
            }
        }
    }
}
