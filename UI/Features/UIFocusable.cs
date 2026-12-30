using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// Feature to make a <see cref="UIObject"/> focusable.<br/>
    /// Adds events for when the <see cref="UIObject"/> gains or loses focus.
    /// </summary>
    public class UIFocusable
    {
        private bool focused = false;

        /// <summary>
        /// Whether or not the <see cref="UIObject"/> is currently focused.<br/>
        /// </summary>
        public bool Focused
        {
            get { return focused; }
            set
            {
                if (focused != value)
                {
                    focused = value;
                    if (focused)
                        FocusGained?.Invoke(this, EventArgs.Empty);
                    else
                        FocusLost?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        /// <summary>
        /// Event for when the <see cref="UIObject"/> gains focus.
        /// </summary>
        public event EventHandler? FocusGained;
        /// <summary>
        /// Event for when the <see cref="UIObject"/> loses focus.
        /// </summary>
        public event EventHandler? FocusLost;
    }
}
