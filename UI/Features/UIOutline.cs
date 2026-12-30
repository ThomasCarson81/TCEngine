using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// A feature to draw an outline around a <see cref="UIObject"/>.<br/>
    /// </summary>
    public class UIOutline
    {
        /// <summary>
        /// The thickness of the outline in pixels.<br/>
        /// Defaults to 2 pixels.<br/>
        /// </summary>
        public float Thickness { get; set; } = 2f;
        /// <summary>
        /// The colour of the outline.<br/>
        /// Defaults to <see cref="Color.White"/>.<br/>
        /// </summary>
        public Color Color { get; set; } = Color.White;
        /// <summary>
        /// Draws the outline around the <see cref="UIObject"/>.<br/>
        /// </summary>
        /// <param name="bounds">The bounds of the UI object.</param>
        public void Draw(Rectangle bounds)
        {
            Raylib.DrawRectangleLinesEx(bounds, Thickness, Color);
        }
    }
}
