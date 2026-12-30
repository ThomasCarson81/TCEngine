using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// Provides configuration for drawing a rectangular UI background on a <see cref="UIObject"/>.<br/>
    /// Supports rounded corners and solid colors. The background is drawn behind the UI object's content.
    /// </summary>
    public class UIBackground
    {
        /// <summary>
        /// The colour for a solid background
        /// </summary>
        public Color Color { get; set; } = Color.LightGray;
        /// <summary>
        /// The corner radius for rounded corners. 0 or less means no rounding
        /// </summary>
        public float CornerRadius { get; set; } = 0f;

        private const int CORNER_SEGMENTS = 8;

        /// <summary>
        /// Draws the background behind the <see cref="UIObject"/>'s content
        /// </summary>
        /// <param name="bounds">The bounds of the background</param>
        /// <param name="color">The colour of the background</param>
        public void Draw(Rectangle bounds, Color color)
        {
            if (CornerRadius <= 0)
            {
                Raylib.DrawRectangleRec(bounds, color);
            }
            else
            {
                Raylib.DrawRectangleRounded(bounds, CornerRadius, CORNER_SEGMENTS, color);
            }
        }
    }
}
