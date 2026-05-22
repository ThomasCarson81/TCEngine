using System;
using Raylib_cs;
using System.Collections.Generic;
using System.Text;
using TCEngine.UI.Features;
using System.Numerics;

namespace TCEngine.UI
{
    public class UIObject
    {
        public Rectangle Bounds;

        public Vector2 Position
        {
            get => Bounds.Position;
            set => Bounds.Position = value;
        }

        public Vector2 Size
        {
            get => Bounds.Size;
            set => Bounds.Size = value;
        }

        public Vector2 Center
        {
            get => Bounds.Center;
            set
            {
                Bounds.X = value.X - Bounds.Width / 2;
                Bounds.Y = value.Y - Bounds.Height / 2;
            }
        }

        public UIBackground? Background;
        public UIText? Text;
        public UIOutline? Outline;
        public UIClickable? Clickable;
        public UIScrollable? Scrollable;
        public UIHoverable? Hoverable;

        public void Draw()
        {
            Background?.Draw(Bounds);
            Outline?.Draw(Bounds);
            Text?.Draw(Bounds);
        }
        public void Update()
        {
            Clickable?.Update(Bounds);
            Scrollable?.Update(Bounds);
            Hoverable?.Update(Bounds);
        }
    }
}
