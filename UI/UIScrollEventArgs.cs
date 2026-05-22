using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI
{
    /// <summary>
    /// Holds data relating to a UI Scroll Event.
    /// </summary>
    /// <param name="scrollAmount"></param>
    public class UIScrollEventArgs(int scrollAmount) : EventArgs
    {
        /// <summary>
        /// The direction and magnitude the user scrolled the mouse wheel.<br/>
        /// Positive values indicate scrolling up, while negative values indicate scrolling down.<br/>
        /// </summary>
        public int ScrollAmount { get; } = scrollAmount;
    }
}
