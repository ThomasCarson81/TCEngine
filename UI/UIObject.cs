using System;
using Raylib_cs;
using System.Collections.Generic;
using System.Text;
using TCEngine.UI.Features;
using System.Numerics;
using TCEngine.SceneManagement;

namespace TCEngine.UI
{
    public class UIObject
    {
        private static int nextID = 0;
        private Scene owningScene;
        public bool Enabled { get; set; } = true;
        public int ID { get; }
        public Scene OwningScene
        {
            get { return owningScene; }
            set
            {
                owningScene = value;
                owningScene.AddUIObject(this);
            }
        }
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
        public UIFocusable? Focusable;
        public UIImage? Image;
        public UISliderNotch? SliderNotch;

        public UIObject()
        {
            ID = nextID++;
        }

        public virtual void Draw()
        {
            if (!Enabled)
                return;
            Background?.Draw(Bounds, GetBackgroundColor(Background.Color));
            Outline?.Draw(Bounds);
            Image?.Draw(Bounds);
            Text?.Draw(Bounds);
            SliderNotch?.Draw(Bounds);
        }
        public virtual void Update()
        {
            Clickable?.Update(Bounds);
            Scrollable?.Update(Bounds);
            Hoverable?.Update(Bounds);
            SliderNotch?.Update(Bounds, Clickable?.IsPressed);
        }
        private Color GetBackgroundColor(Color baseColor)
        {
            if (Clickable != null && Clickable.IsPressed)
                return ColorLerp(baseColor, Color.White, 0.1f);
            if (Hoverable != null && Hoverable.IsHovered)
                return ColorLerp(baseColor, Color.White, 0.05f);
            else
                return baseColor;
        }
        private static Color ColorLerp(Color baseColor, Color target, float t)
        {
            byte r = (byte)(baseColor.R + (target.R - baseColor.R) * t);
            byte g = (byte)(baseColor.G + (target.G - baseColor.G) * t);
            byte b = (byte)(baseColor.B + (target.B - baseColor.B) * t);
            byte a = (byte)(baseColor.A + (target.A - baseColor.A) * t);
            return new Color(r, g, b, a);
        }

    }
}
