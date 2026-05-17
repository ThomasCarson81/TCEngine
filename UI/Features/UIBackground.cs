using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Features
{
    public class UIBackground
    {
        public Color Color { get; set; } = Color.LightGray;
        public float CornerRadius { get; set; } = 0f;

        private const int CORNER_SEGMENTS = 8;

        public void Draw(Rectangle bounds)
        {
            if (CornerRadius <= 0)
            {
                Raylib.DrawRectangleRec(bounds, Color);
            }
            else
            {
                Raylib.DrawRectangleRounded(bounds, CornerRadius, CORNER_SEGMENTS, Color);
            }
        }
    }
}
