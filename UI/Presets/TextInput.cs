using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.Timing;
using TCEngine.UI.Features;
using Timer = TCEngine.Timing.Timer;

namespace TCEngine.UI.Presets
{
    public class TextInput : UIObject
    {
        private Timer cursorBlinker = new(0.5f, true);
        private bool showCursor = false;
        public string Value
        {
            get => Text?.Text ?? "";
            set => Text?.Text = value;
        }
        public int CursorPosition { get; set; } = 0;
        public int MaxLength { get; set; } = 100;
        public List<char> AllowedCharacters { get; set; } = []; // Empty list means all characters are allowed, does not account for capitals
        public TextInput() : base()
        {
            Background = new UIBackground();
            Text = new UIText();
            Clickable = new UIClickable();
            Focusable = new UIFocusable();
            Focusable.FocusGained += (s, e) => cursorBlinker.Resume();
            Focusable.FocusLost += (s, e) => cursorBlinker.Pause();
            Focusable.FocusLost += (s, e) => showCursor = false; // Hide cursor when focus is lost
            cursorBlinker.OnFinished += () => showCursor = !showCursor;
            cursorBlinker.OnFinished += cursorBlinker.Start;
        }
        public override void Update()
        {
            base.Update();
            if (Focusable == null || Text == null)
            {
                Debug.LogError("TextInput requires Focusable and Text features.");
                return;
            }
            GetInput();
            Text.Text = Value;
        }
        private void GetInput()
        {
            if (Focusable == null)
            {
                Debug.LogError("TextInput requires Focusable feature.");
                return;
            }
            if (!Focusable.Focused)
            {
                return;
            }
            int keyCode = Raylib.GetKeyPressed();
            while (keyCode != 0)
            {
                KeyboardKey key = (KeyboardKey)keyCode;
                if (key == KeyboardKey.Backspace && CursorPosition > 0)
                {
                    Value = Value.Remove(CursorPosition - 1, 1);
                    CursorPosition--;
                }
                else if (key == KeyboardKey.Delete && CursorPosition < Value.Length)
                {
                    Value = Value.Remove(CursorPosition, 1);
                }
                else if (key == KeyboardKey.Left && CursorPosition > 0)
                {
                    CursorPosition--;
                }
                else if (key == KeyboardKey.Right && CursorPosition < Value.Length)
                {
                    CursorPosition++;
                }
                else if (Value.Length < MaxLength && keyCode >= 32 && keyCode <= 126)
                {
                    keyCode = Raylib.GetCharPressed();
                    char character = (char)keyCode;
                    if (AllowedCharacters.Count == 0 || AllowedCharacters.Contains(character))
                    {
                        Value = Value.Insert(CursorPosition, character.ToString());
                        CursorPosition++;
                    }
                }
                keyCode = Raylib.GetKeyPressed();
            }
        }
        private void DrawCursor()
        {
            if (Text == null || !showCursor)
                return;
            string text = Text.Text;
            if (Text.PasswordChar != '\0') 
                text = new string(Text.PasswordChar, text.Length);
            Vector2 fullTextSize = Raylib.MeasureTextEx(Text.Font, text, Text.FontSize, Text.Spacing);
            Vector2 preCursorTextSize = Raylib.MeasureTextEx(Text.Font, text[..CursorPosition], Text.FontSize, Text.Spacing);

            Rectangle bounds = Bounds;
            if (Text.CenterText) // account for centered text
                bounds.X += (Bounds.Width - fullTextSize.X) / 2;
            Rectangle cursorRect = new(bounds.X + preCursorTextSize.X, bounds.Y + 5, 2, bounds.Height - 10);
            cursorRect.X += 1; // Add a small padding to prevent cursor from overlapping text
            Raylib.DrawRectangleRec(cursorRect, Color.Black);
        }
        public override void Draw()
        {
            base.Draw();
            DrawCursor();
        }
    }
}
