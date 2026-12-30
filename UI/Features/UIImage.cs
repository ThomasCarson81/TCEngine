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
    /// <summary>
    /// A feature to display an image in the UI.<br/>
    /// </summary>
    public class UIImage
    {
        /// <summary>
        /// The position of the top left corner of the image relative to the <see cref="UIObject"/> bounds.<br/>
        /// Note that if <see cref="Rotation"/> is used, the image will rotate around the top left corner, not the center.<br/>
        /// </summary>
        public Vector2 Position { get; set; } = Vector2.Zero; // relative to UIObject bounds
        /// <summary>
        /// The image to display in the UI.<br/>
        /// </summary>
        public Texture2D Image { get; set; }
        /// <summary>
        /// The rotation of the image in degrees.<br/>
        /// Note that rotation pivots around the top left corner of the image, not the center.<br/>
        /// </summary>
        public float Rotation { get; set; } = 0f;
        /// <summary>
        /// The scale of the image. A scale of 1 means the image is drawn at its original size.<br/>
        /// </summary>
        public float Scale { get; set; } = 1f;
        /// <summary>
        /// The colour to tint the image with. A tint of white means the image is drawn with its original colours.<br/>
        /// </summary>
        public Color Tint { get; set; } = Color.White;

        /// <summary>
        /// Draws the image at the specified position, rotation, scale, and tint.<br/>
        /// </summary>
        /// <param name="bounds">The bounds of the UI object.</param>
        public void Draw(Rectangle bounds)
        {
            Raylib.DrawTextureEx(Image, bounds.Position + Position, Rotation, Scale, Tint);
        }

    }
}
