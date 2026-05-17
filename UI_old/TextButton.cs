using Raylib_cs;
using System.Numerics;
using TCEngine.SceneManagement;

namespace TCEngine.UIold
{
    /// <summary>
    /// A <see cref="UIObject"/> intended to be clicked by the user to perform an action, <br/>
    /// while displaying text on the button.
    /// </summary>
    public class TextButton : Button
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
        public Color TextColor { get; set; }

        /// <summary>
        /// Creates an instance of the <see cref="TextButton"/> class with the given parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> the <see cref="TextButton"/> is to exist in.</param>
        /// <param name="text">The text for the <see cref="TextButton"/> to display.</param>
        /// <param name="position">The position on the screen to display the text. Aligned to the top left.</param>
        /// <param name="size">The size of the interactable area on screen.</param>
        /// <param name="textColor">The colour that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="fontSize">The font size that <paramref name="text"/> is to be rendered in.</param>
        /// <param name="textShadow">Whether to use text shadows.</param>
        /// <param name="spacing">The spacing in pixels between each character of <paramref name="text"/></param>
        /// <param name="bgColor">The color of the button part behind the text.</param>
        /// <param name="rounded">Whether to draw the <see cref="TextButton"/> with rounded corners.</param>
        /// <param name="highlightOnClick">Highlight the <see cref="TextButton"/> when it is clicked by the user.</param>
        /// <param name="highlightOnScroll">Highlight the <see cref="TextButton"/> when the user scrolls on it.</param>
        public TextButton(Scene scene, string text, Vector2 position, Vector2 size, Color textColor, int fontSize, int spacing, bool textShadow, Color bgColor, bool rounded, bool highlightOnClick, bool highlightOnScroll) 
            : base(scene, position, size, bgColor, rounded, highlightOnClick, highlightOnScroll)
        {
            Text = text;
            TextColor = textColor;
            Spacing = spacing;
            TextShadow = textShadow;
            FontSize = fontSize;
            drawRect = true;
        }
        /// <summary>
        /// Draws the <see cref="TextButton"/> to the screen.
        /// </summary>
        public override void OnDraw()
        {
            Vector2 rectCenter = new(
                rect.X + rect.Width / 2,
                rect.Y + rect.Height / 2
            );
            Vector2 textSize = Raylib.MeasureTextEx(TextFont, Text, FontSize, Spacing);
            Vector2 textPos = new(
                rectCenter.X - textSize.X / 2,
                rectCenter.Y - textSize.Y / 2
            );
            if (TextShadow)
                Raylib.DrawTextPro(TextFont, Text, textPos + new Vector2(shadowOffset), Vector2.Zero, 0.0f, FontSize, Spacing, Color.Black);
            Raylib.DrawTextPro(TextFont, Text, textPos, Vector2.Zero, 0.0f, FontSize, Spacing, TextColor);
        }
    }
}