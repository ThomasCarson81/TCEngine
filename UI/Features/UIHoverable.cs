using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace TCEngine.UI.Features
{
    public class UIHoverable
    {
        public bool IsHovered { get; private set; } = false;

        public event EventHandler? HoverEnter;
        public event EventHandler? HoverExit;

        public void Update(Rectangle bounds)
        {
            Vector2 mousePos = Raylib.GetMousePosition();
            
            bool wasHovered = IsHovered;
            IsHovered = Raylib.CheckCollisionPointRec(mousePos, bounds);

            if (!wasHovered && IsHovered)
                HoverEnter?.Invoke(this, EventArgs.Empty);
            else if (wasHovered && !IsHovered)
                HoverExit?.Invoke(this, EventArgs.Empty);
        }
    }
}
