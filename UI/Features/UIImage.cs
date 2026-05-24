using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Numerics;
using System.Text;
using Color = Raylib_cs.Color;
using Rectangle = Raylib_cs.Rectangle;

namespace TCEngine.UI.Features
{
    public class UIImage
    {
        public Vector2 Position { get; set; } = Vector2.Zero; // relative to UIObject bounds
        public Texture2D Image { get; set; }
        public float Rotation { get; set; } = 0f;
        public float Scale { get; set; } = 1f;
        public Color Tint { get; set; } = Color.White;

        public void Draw(Rectangle bounds)
        {
            Raylib.DrawTextureEx(Image, bounds.Position + Position, Rotation, Scale, Tint);
        }

    }
}
