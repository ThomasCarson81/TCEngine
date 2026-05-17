using System;
using Raylib_cs;
using System.Collections.Generic;
using System.Text;
using TCEngine.UI.Features;

namespace TCEngine.UI
{
    public class UIObject
    {
        public Rectangle Bounds;

        public UIBackground? Background;
        public UIText? Text;

        public void Draw()
        {
            Background?.Draw(Bounds);
            Text?.Draw(Bounds);
        }
    }
}
