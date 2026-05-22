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
            Vector2 textPos = bounds.Position;
            if (CenterText)
                textPos = CentredTextPosition(bounds, text);
            if (TextShadow)
                Raylib.DrawTextPro(Font, text, textPos + new Vector2(ShadowOffset), Vector2.Zero, 0.0f, FontSize, Spacing, ShadowColor);
            Raylib.DrawTextPro(Font, text, textPos, Vector2.Zero, 0.0f, FontSize, Spacing, Color);
        }
        private string GetVisibleText(string text)
        {
            if (VisibleCharacters >= text.Length)
                return text;
            return text[..VisibleCharacters];
        }
        private string GetPasswordText(string text, char passwordChar)
        {
            if (passwordChar == '\0')
                return text;
            return new string(passwordChar, text.Length);
        }
        private Vector2 CentredTextPosition(Rectangle bounds, string text)
        {
            Vector2 boundsCenter = new(
                    bounds.X + bounds.Width / 2,
                    bounds.Y + bounds.Height / 2
                );
            Vector2 textSize = Raylib.MeasureTextEx(Font, Text, FontSize, Spacing);
            return new(
                boundsCenter.X - textSize.X / 2,
                boundsCenter.Y - textSize.Y / 2
            );
        }
    }
}
