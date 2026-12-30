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
    /// UI Feature that draws text to the screen. Can be used for labels, buttons, etc.
    /// </summary>
    public class UIText
    {
        private int visibleCharacters = int.MaxValue;
        /// <summary>
        /// The position of the text relative to the bounds of the UIObject. (0, 0) is the top left corner of the UIObject.
        /// </summary>
        public Vector2 Position { get; set; } = Vector2.Zero;
        /// <summary>
        /// The text to be drawn.
        /// </summary>
        public string Text { get; set; } = string.Empty;
        /// <summary>
        /// The font size of the text.
        /// </summary>
        public int FontSize { get; set; } = 20;
        /// <summary>
        /// The colour of the text.
        /// </summary>
        public Color Color { get; set; } = Color.DarkGray;
        /// <summary>
        /// The font to be used for the text. Defaults to the default font provided by Raylib.
        /// </summary>
        public Font Font { get; set; } = Raylib.GetFontDefault();
        /// <summary>
        /// Whether to draw a shadow behind the text. If true, the shadow will be drawn behind the text using <see cref="ShadowOffset"/> and <see cref="ShadowColor"/>.
        /// </summary>
        public bool TextShadow { get; set; } = false;
        /// <summary>
        /// The space in pixels between each character in the text. This is only used when drawing the text with <see cref="Draw(Rectangle)"/>.
        /// </summary>
        public int Spacing { get; set; } = 10;
        /// <summary>
        /// The offset in pixels of the shadow behind the text. This is only used when <see cref="TextShadow"/> is true.
        /// </summary>
        public int ShadowOffset { get; set; } = 2;
        /// <summary>
        /// The colour of the shadow behind the text. This is only used when <see cref="TextShadow"/> is true.
        /// </summary>
        public Color ShadowColor { get; set; } = Color.Black;
        /// <summary>
        /// Whether to center the text within the bounds of the UIObject.
        /// </summary>
        public bool CenterText { get; set; } = false;
        /// <summary>
        /// The character to be used for password fields. If set to '\0', the text will be displayed normally.<br/>
        /// If set to any other character, the text will be replaced with that character when drawn.<br/>
        /// For example, if set to '*', the text "password" will be displayed as "********".
        /// </summary>
        public char PasswordChar { get; set; } = '\0';
        /// <summary>
        /// The number of characters to display from the text.<br/>
        /// If set to a value less than the length of the text, only that many characters will be displayed.<br/>
        /// If set to a value greater than the length of the text, all characters will be displayed.<br/>
        /// Defaults to <see cref="int.MaxValue"/>, which means all characters will be displayed.<br/>
        /// This can be used to create a "typing" effect, where the text is revealed one character at a time.
        /// </summary>
        public int VisibleCharacters
        {
            get { return visibleCharacters; }
            set { visibleCharacters = Math.Clamp(value, 0, int.MaxValue); }
        }
        /// <summary>
        /// Draws the text to the screen within the specified bounds.<br/>
        /// The text will be drawn at <see cref="Position"/> relative to the bounds, unless <see cref="CenterText"/> is true, in which case the text will be centered within the bounds.
        /// </summary>
        /// <param name="bounds"></param>
        public void Draw(Rectangle bounds)
        {
            string text = GetVisibleText(Text);
            text = GetPasswordText(text, PasswordChar);
            if (CenterText)
                Position = CentredTextPosition(bounds, text);
            Vector2 textPosition = bounds.Position + Position;
            if (TextShadow)
                Raylib.DrawTextPro(Font, text, textPosition + new Vector2(ShadowOffset), Vector2.Zero, 0.0f, FontSize, Spacing, ShadowColor);
            Raylib.DrawTextPro(Font, text, textPosition, Vector2.Zero, 0.0f, FontSize, Spacing, Color);
        }
        private string GetVisibleText(string text)
        {
            if (VisibleCharacters >= text.Length)
                return text;
            return text[..VisibleCharacters];
        }
        private static string GetPasswordText(string text, char passwordChar)
        {
            if (passwordChar == '\0')
                return text;
            return new string(passwordChar, text.Length);
        }
        private Vector2 CentredTextPosition(Rectangle bounds, string text)
        {
            if (text == "")
                text = "A";
            Vector2 boundsRelativeCenter = new(
                    bounds.Width / 2,
                    bounds.Height / 2
                );
            Vector2 textSize = Raylib.MeasureTextEx(Font, text, FontSize, Spacing);
            return new(
                boundsRelativeCenter.X - textSize.X / 2,
                boundsRelativeCenter.Y - textSize.Y / 2
            );
        }
    }
}
