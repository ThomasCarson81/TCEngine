using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.SceneManagement;

namespace TCEngine.UIold
{
    public class TextInput : Label
    {
        public TextInput(Scene scene, string initialText, Vector2 position, Vector2 size, Color textColor, int fontSize, bool textShadow, int spacing) : base(scene, initialText, position, size, textColor, fontSize, textShadow, spacing)
        {
            drawRect = true;
        }

    }
}
