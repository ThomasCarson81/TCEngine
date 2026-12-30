using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// A Component used to render a sprite for a <see cref="GameObject"/><br/>
    /// </summary>
    public sealed class SpriteRenderer : Component, IDrawableComponent
    {
        /// <summary>
        /// The sprite rendered to the screen.
        /// </summary>
        public Texture2D Texture;
        /// <summary>
        /// A <see cref="Rectangle"/> used to determine sprite locations and sizes from a spritesheet.
        /// </summary>
        public Rectangle? SourceRect;
        /// <summary>
        /// The tint colour of the rendered <see cref="Texture"/>.
        /// </summary>
        public Color Tint = Color.White;
        /// <summary>
        /// Defines the pivot point for rotations of <see cref="Texture"/>.<br/>
        /// Rotation is defined using the <see cref="Transform"/> of the owning <see cref="GameObject"/>.
        /// </summary>
        public Vector2 Origin;
        /// <summary>
        /// Whether to draw <see cref="Texture"/> flipped along the X Axis.
        /// </summary>
        public bool FlipX = false;
        /// <summary>
        /// Whether to draw <see cref="Texture"/> flipped along the Y Axis.
        /// </summary>
        public bool FlipY = false;

        private Transform? ownerTransform;
        /// <summary>
        /// The component used to render a sprite for a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to be rendered. Must have a <see cref="Transform"/> component.</param>
        /// <param name="texture">The sprite (or spritesheet) to use.</param>
        /// <param name="sourceRect">If <paramref name="texture"/> is a spritesheet, this determines the sprite location and size.</param>
        public SpriteRenderer(GameObject owner, Texture2D texture, Rectangle? sourceRect = null) : base(owner)
        {
            Texture = texture;
            SourceRect = sourceRect;
        }
        /// <summary>
        /// Called when the SpriteRenderer is attached to a GameObject<br/>
        /// </summary>
        protected override void OnAttach()
        {
            ownerTransform = Owner?.GetComponent<Transform>();
            if (ownerTransform == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteRenderer requires Transform. Disabling SpriteRenderer");
                Enabled = false;
            }
        }
        /// <summary>
        /// Used to change the sprite texture<br/>
        /// May be used to change the spritesheet being used
        /// </summary>
        /// <param name="newTexture"></param>
        public void ChangeSprite(Texture2D newTexture)
        {
            Texture = newTexture;
        }
        /// <summary>
        /// Used to change the location of the sprite within a spritesheet
        /// </summary>
        /// <param name="newSourceRectLocation">The location of the new sprite on the spritesheet</param>
        public void ChangeSpriteLocation(Vector2 newSourceRectLocation)
        {
            if (SourceRect == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteRenderer SourceRect is null. Cannot change sprite location.");
                return;
            }
            SourceRect = new Rectangle(
                newSourceRectLocation.X,
                newSourceRectLocation.Y,
                SourceRect.Value.Width,
                SourceRect.Value.Height
            );
        }
        /// <summary>
        /// Draws the sprite to the screen using the current transform, texture, and rendering settings.
        /// </summary>
        public void Draw()
        {
            if (ownerTransform == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) SpriteRenderer missing Transform. Cannot draw.");
                return;
            }
            float width = (SourceRect?.Width ?? Texture.Width) * ownerTransform.Scale.X;
            float height = (SourceRect?.Height ?? Texture.Height) * ownerTransform.Scale.Y;
            Rectangle renderSourceRect = SourceRect ?? new Rectangle(0, 0, Texture.Width, Texture.Height); // Full texture if SourceRect is null
            if (FlipX)
            {
                renderSourceRect.Width *= -1;
            }
            if (FlipY)
            {
                renderSourceRect.Height *= -1;
            }
            Raylib.DrawTexturePro(
                Texture,
                renderSourceRect,
                new Rectangle(
                    ownerTransform.Position.X,
                    ownerTransform.Position.Y,
                    width,
                    height),
                Origin,
                ownerTransform.Rotation,
                Tint
            );
        }
    }
}
