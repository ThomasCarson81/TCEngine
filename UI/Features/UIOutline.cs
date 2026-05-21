using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;

namespace TCEngine.UI.Features
{
    public class UIOutline
    {
        public float Thickness { get; set; } = 2f;
        public Color Color { get; set; } = Color.White;
        public void Draw(Rectangle bounds)
        {
            Raylib.DrawRectangleLinesEx(bounds, Thickness, Color);
        }
    }
}
