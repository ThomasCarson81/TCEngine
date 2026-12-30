using System;
using Raylib_cs;
using System.Collections.Generic;
using System.Text;
using TCEngine.UI.Features;
using System.Numerics;
using TCEngine.SceneManagement;

namespace TCEngine.UI
{
    /// <summary>
    /// Represents an object in the User Interface of a game.<br/>
    /// Automatically managed, updated, and rendered by the engine.
    /// </summary>
    public class UIObject
    {
        private static int nextID = 0;
        private Scene? owningScene;
        /// <summary>
        /// Whether this <see cref="UIObject"/> is to be simulated (updated and drawn) by the game.
        /// </summary>
        public bool Enabled { get; set; } = true;
        /// <summary>
        /// The unique ID of this <see cref="UIObject"/>.
        /// </summary>
        public int ID { get; }
        /// <summary>
        /// The <see cref="Scene"/> that this <see cref="UIObject"/> belongs to.
        /// </summary>
        public Scene? OwningScene
        {
            get { return owningScene; }
            set
            {
                owningScene?.RemoveUIObject(this);
                ArgumentNullException.ThrowIfNull(value);
                owningScene = value;
                owningScene.AddUIObject(this);
            }
        }
        /// <summary>
        /// The position and size of the <see cref="UIObject"/>.
        /// </summary>
        public Rectangle Bounds;
        /// <summary>
        /// The position of the <see cref="UIObject"/>.<br/>
        /// Serves as a shortcut for modifying <see cref="Bounds"/>.
        /// </summary>
        public Vector2 Position
        {
            get => Bounds.Position;
            set => Bounds.Position = value;
        }
        /// <summary>
        /// The size of the <see cref="UIObject"/>.<br/>
        /// Serves as a shortcut for modifying <see cref="Bounds"/>.
        /// </summary>
        public Vector2 Size
        {
            get => Bounds.Size;
            set => Bounds.Size = value;
        }
        /// <summary>
        /// The position of the center of the <see cref="UIObject"/>.<br/>
        /// Serves as a shortcut for modifying <see cref="Bounds"/>.
        /// </summary>
        public Vector2 Center
        {
            get => Bounds.Center;
            set
            {
                Bounds.X = value.X - Bounds.Width / 2;
                Bounds.Y = value.Y - Bounds.Height / 2;
            }
        }

        /// <summary>
        /// An optional background feature
        /// </summary>
        public UIBackground? Background;
        /// <summary>
        /// An optional text feature
        /// </summary>
        public UIText? Text;
        /// <summary>
        /// An optional outline feature
        /// </summary>
        public UIOutline? Outline;
        /// <summary>
        /// An optional clickable feature
        /// </summary>
        public UIClickable? Clickable;
        /// <summary>
        /// An optional scrollable feature
        /// </summary>
        public UIScrollable? Scrollable;
        /// <summary>
        /// An optional hoverable feature
        /// </summary>
        public UIHoverable? Hoverable;
        /// <summary>
        /// An optional focusable feature
        /// </summary>
        public UIFocusable? Focusable;
        /// <summary>
        /// An optional imagefeature
        /// </summary>
        public UIImage? Image;
        /// <summary>
        /// An optional slider feature
        /// </summary>
        public UISliderNotch? SliderNotch;

        /// <summary>
        /// Instantiates a new <see cref="UIObject"/>.
        /// </summary>
        /// <remarks>The <see cref="UIObject"/> will not be updated or drawn unless <see cref="OwningScene"/> is manually set.</remarks>
        public UIObject()
        {
            ID = nextID++;
        }
        /// <summary>
        /// Draws the <see cref="UIObject"/> features to the screen.
        /// </summary>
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
        /// <summary>
        /// Updates the <see cref="UIObject"/> features.
        /// </summary>
        public virtual void Update()
        {
            Clickable?.Update(Bounds);
            Scrollable?.Update(Bounds);
            Hoverable?.Update(Bounds);
            SliderNotch?.Update(Bounds, Clickable?.IsPressed);
        }
        /// <summary>
        /// Calculates a color for the background based on whether the <see cref="UIObject"/> is clicked or hovered.
        /// </summary>
        /// <param name="baseColor">The default color of the <see cref="UIObject"/></param>
        /// <returns>The background color based on the current state.</returns>
        private Color GetBackgroundColor(Color baseColor)
        {
            if (Clickable != null && Clickable.IsPressed)
                return ColorLerp(baseColor, Color.White, 0.1f);
            if (Hoverable != null && Hoverable.IsHovered)
                return ColorLerp(baseColor, Color.White, 0.05f);
            else
                return baseColor;
        }
        /// <summary>
        /// Interpolates between 2 colors
        /// </summary>
        /// <param name="baseColor">Color when <paramref name="t"/>=0</param>
        /// <param name="target">Color when <paramref name="t"/>=1</param>
        /// <param name="t">Interpolation value. Ranges from 0 to 1.</param>
        /// <returns>The interpolated color</returns>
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
