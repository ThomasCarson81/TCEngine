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
    public class UIText
    {
        private int visibleCharacters = int.MaxValue;
        public Vector2 Position { get; set; } = Vector2.Zero; // relative to the UIObject bounds
        public string Text { get; set; } = string.Empty;
        public int FontSize { get; set; } = 20;
        public Color Color { get; set; } = Color.DarkGray;
        public Font Font { get; set; } = Raylib.GetFontDefault();
        public bool TextShadow { get; set; } = false;
        public int Spacing { get; set; } = 10;
        public int ShadowOffset { get; set; } = 2;
        public Color ShadowColor { get; set; } = Color.Black;
        public bool CenterText { get; set; } = false;
        public char PasswordChar { get; set; } = '\0';
        public int VisibleCharacters
        {
            get { return visibleCharacters; }
            set { visibleCharacters = Math.Clamp(value, 0, int.MaxValue); }
        }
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
