using Raylib_cs;
using System.Numerics;
using TCEngine.SceneManagement;

namespace TCEngine.UIold
{
    /// <summary>
    /// A <see cref="UIObject"/> entirely for rendering text to the screen.
    /// </summary>
    public class Label : UIObject
    {
        /// <summary>
        /// The text to be displayed in the <see cref="Label"/>.
        /// </summary>
        public string Text { get; set; }
        /// <summary>
        /// The font size used for <see cref="Text"/>.
        /// </summary>
        public int FontSize { get; set; }
        /// <summary>
        /// Whether to display <see cref="Text"/> with a black shadow to the bottom right.
        /// </summary>
        public bool TextShadow { get; set; }
        /// <summary>
        /// The space in pixels between each character of <see cref="Text"/>.
        /// </summary>
        public int Spacing { get; set; }
        
        /// <summary>
        /// The colour that <see cref="Text"/> is to be rendered in.
        /// </summary>
        public Color Colour
        {
            get
            {
                return color;
            }
            set
            {
                color = value;
            }
        }

        /// <summary>
        /// Creates a <see cref="Label"/> with the specified parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> the <see cref="Label"/> is to exist in.</param>
        /// <param name="text">The text for the <see cref="Label"/> to display.</param>
        /// <param name="position">The position on the screen to display the text. Aligned to the top left.</param>
        /// <param name="size">The size of the interactable area on screen.</param>
        /// <param name="color">The colour that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="fontSize">The font size that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="textShadow">Whether to use text shadows.</param>
        /// <param name="spacing">The spacing in pixels between each character of <paramref name="text"/></param>
        public Label(Scene scene, string text, Vector2 position, Vector2 size, Color color, int fontSize, bool textShadow, int spacing)
            : base(scene, position, size, color, false)
        {
            Text = text;
            FontSize = fontSize;
            TextShadow = textShadow;
            Spacing = spacing;
            drawRect = false; // Labels have no background rectangle
        }
        /// <summary>
        /// Draws the <see cref="Label"/> to the screen.
        /// </summary>
        public override void OnDraw()
        {
            if (TextShadow)
                Raylib.DrawTextPro(TextFont, Text, rect.Position + new Vector2(shadowOffset), Vector2.Zero, 0.0f, FontSize, Spacing, Color.Black);
            Raylib.DrawTextPro(TextFont, Text, rect.Position, Vector2.Zero, 0.0f, FontSize, Spacing, color);
        }
    }
}