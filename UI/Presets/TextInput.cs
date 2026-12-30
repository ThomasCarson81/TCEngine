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
        private readonly Timer cursorBlinker = new(0.5f, true);
        private bool showCursor = false;
        public string Value
        {
            get => Text?.Text ?? "";
            set => Text?.Text = value;
        }
        private int cursorPosition = 0;
        public int CursorPosition { 
            get { return cursorPosition; } 
            set
            {
                cursorPosition = Math.Clamp(value, 0, Value.Length);
                showCursor = true; // Show the cursor when it moves
                cursorBlinker.Reset(); // Reset the cursor blink timer when the cursor moves
            }
        }
        public int MaxLength { get; set; } = 100;
        public List<char> AllowedCharacters { get; set; } = []; // Empty list means all characters are allowed, does not account for capitals
        public bool MultiLine { get; set; } = false;
        public int MaxLines { get; set; } = 5;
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
                HandleInput(keyCode);
                keyCode = Raylib.GetKeyPressed();
            }
        }
        private void HandleInput(int keyCode)
        {
            KeyboardKey key = (KeyboardKey)keyCode;
            if (key == KeyboardKey.Backspace && CursorPosition > 0)
            {
                HandleBackspace();
            }
            else if (key == KeyboardKey.Delete && CursorPosition < Value.Length)
            {
                HandleDelete();
            }
            else if (key == KeyboardKey.Left && CursorPosition > 0)
            {
                if (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl))
                {
                    // Move cursor to the beginning of the previous word
                    int prevSpaceIndex = Value.LastIndexOf(' ', CursorPosition - 1);
                    if (prevSpaceIndex == -1)
                    {
                        CursorPosition = 0; // No space found, move to the beginning
                    }
                    else
                    {
                        CursorPosition = prevSpaceIndex; // Move to the position of the previous space
                    }
                }
                else
                {
                    CursorPosition--;
                }
            }
            else if (key == KeyboardKey.Right && CursorPosition < Value.Length)
            {
                if (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl))
                {
                    // Move cursor to the beginning of the next word
                    int nextSpaceIndex = Value.IndexOf(' ', CursorPosition);
                    if (nextSpaceIndex == -1)
                    {
                        CursorPosition = Value.Length; // No space found, move to the end
                    }
                    else
                    {
                        CursorPosition = nextSpaceIndex + 1; // Move to the position after the next space
                    }
                }
                else
                {
                    CursorPosition++;
                }
            }
            else if (key == KeyboardKey.Enter && MultiLine)
            {
                if (Value.Count((c) => c == '\n') < MaxLines)
                {
                    Value = Value.Insert(CursorPosition, "\n");
                    CursorPosition++;
                }
            }
            else if (Value.Length < MaxLength && keyCode >= 32 && keyCode <= 126) // printable chars
            {
                keyCode = Raylib.GetCharPressed();
                char character = (char)keyCode;
                if (IsCharAllowed(character))
                {
                    Value = Value.Insert(CursorPosition, character.ToString());
                    CursorPosition++;
                }
            }
        }
        private void HandleBackspace()
        {
            if (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl))
            {
                if (Value[CursorPosition - 1] == ' ')
                {
                    // propagate the cursor position to the first non-space character before the cursor
                    for (int i = CursorPosition - 1; i >= 0 && Value[i] == ' '; i--)
                    {
                        Value = Value.Remove(i, 1);
                        CursorPosition--;
                    }
                }
                if (CursorPosition > 0 && Value.Length > 0)
                {
                    // propagate the cursor position to the first space character before the cursor
                    for (int i = CursorPosition - 1; i >= 0 && Value[i] != ' '; i--)
                    {
                        Value = Value.Remove(i, 1);
                        CursorPosition--;
                    }
                }
            }
            else
            {
                // Delete a single character before the cursor
                Value = Value.Remove(CursorPosition - 1, 1);
                CursorPosition--;
            }
        }
        private void HandleDelete()
        {
            if (Raylib.IsKeyDown(KeyboardKey.LeftControl) || Raylib.IsKeyDown(KeyboardKey.RightControl))
            {
                // Delete the word after the cursor
                int nextSpaceIndex = Value.IndexOf(' ', CursorPosition + 1);
                if (nextSpaceIndex == -1)
                {
                    // No space found, delete everything after the cursor
                    Value = Value[..CursorPosition];
                }
                else
                {
                    // Delete from the cursor position to the next space
                    Value = Value.Remove(CursorPosition, nextSpaceIndex - CursorPosition);
                }
            }
            else
            {
                // Delete a single character after the cursor
                Value = Value.Remove(CursorPosition, 1);
            }
        }
        private void DrawCursor()
        {
            if (Text == null || !showCursor)
                return;
            Vector2 pos = GetCursorPosition();
            Vector2 size = new(2, GetFontHeight());
            Rectangle cursorRect = new(pos.X, pos.Y, size.X, size.Y);
            Raylib.DrawRectangleRec(cursorRect, Color.Black);
        }
        private Vector2 GetCursorPosition()
        {
            if (Text == null)
                return Vector2.Zero;
            string text = Text.Text;
            string lastLine = Text.Text[..CursorPosition].Split('\n')[^1];
            int padding = 0; // Add a small padding to prevent the cursor from overlapping with the text
            if (Text.PasswordChar != '\0')
                text = new string(Text.PasswordChar, text.Length);
            Vector2 preCursorTextSize = Raylib.MeasureTextEx(Text.Font, lastLine, Text.FontSize, Text.Spacing);
            Vector2 relativePos = new(Text.Position.X + preCursorTextSize.X + padding, Text.Position.Y);
            int lines = Text.Text[..CursorPosition].Count((c) => c == '\n');
            relativePos.Y += (Text.FontSize + 1) * lines;
            return relativePos + Bounds.Position;
        }
        private float GetFontHeight()
        {
            if (Text == null)
                return 0;
            return Raylib.MeasureTextEx(Text.Font, "A", Text.FontSize, Text.Spacing).Y;
        }
        protected virtual bool IsCharAllowed(char c)
        {
            return AllowedCharacters.Count == 0 || AllowedCharacters.Contains(c);
        }
        public override void Draw()
        {
            base.Draw();
            DrawCursor();
        }
    }
}
