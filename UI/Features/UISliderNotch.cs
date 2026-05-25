using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Threading.Channels;
using TCEngine.Resources;

namespace TCEngine.UI.Features
{
    public class UISliderNotch
    {
        private Vector2 targetPosition = Vector2.Zero; // for discrete jumps
        private int discreteValues = 2;
        public Vector2 Position { get; set; } = Vector2.Zero; // relative to object bounds
        public Color Color { get; set; } = Color.White;
        public float Scale { get; set; } = 1f;
        public bool Discrete { get; set; } = false;
        public int DiscreteValues
        {
            get { return discreteValues; }
            set
            {
                if (value < 2)
                {
                    discreteValues = 2;
                    Debug.LogWarning("Slider Notch discrete values must be at least 2");
                }
                else
                    discreteValues = value;
            }
        }
        public bool Horizontal { get; set; } = true;
        public float Value { get; private set; }

        public void Draw(Rectangle bounds)
        {
            Raylib.DrawCircleV(bounds.Position + Position, Scale, Color);
        }
        public void Update(Rectangle bounds, bool? pressed)
        {
            if (pressed ==  null)
            {
                Debug.LogWarning("UISliderNotch requires UIClickable");
                return;
            }
            CenterOnMinorAxis(bounds);
            if ((bool)pressed)
            {
                Vector2 mousePosition = Raylib.GetMousePosition();
                Vector2 relativeMousePosition = mousePosition - bounds.Position;
                FollowMouse(bounds, relativeMousePosition);
            }
            Position = targetPosition;
            // if discrete, position jumps to target if it passes threshold
            if (Discrete)
            {
                SnapToDiscreteValues(bounds);
            }
            if (Horizontal)
                Value = Position.X / bounds.Width;
            else 
                Value = Position.Y / bounds.Height;
        }
        private void SnapToDiscreteValues(Rectangle bounds)
        {
            if (Horizontal)
            {
                float n = bounds.Width / (DiscreteValues - 1);
                Position = new Vector2(MathF.Round(Position.X / n, 0) * n, Position.Y);
            }
            else
            {
                float n = bounds.Height / (DiscreteValues - 1);
                Position = new Vector2(Position.X, MathF.Round(Position.Y / n, 0) * n);
            }
        }
        private void CenterOnMinorAxis(Rectangle bounds)
        {
            if (Horizontal)
            {
                Position = new Vector2(Position.X, bounds.Height / 2);
                targetPosition = new Vector2(targetPosition.X, bounds.Height / 2);
            }
            else
            {
                Position = new Vector2(bounds.Width / 2, Position.Y);
                targetPosition = new Vector2(bounds.Width / 2, targetPosition.Y);
            }
        }
        private void FollowMouse(Rectangle bounds, Vector2 relativeMousePosition)
        {
            if (Horizontal)
            {
                targetPosition.X = relativeMousePosition.X;
                targetPosition.X = Math.Clamp(targetPosition.X, 0f, bounds.Width);
            }
            else
            {
                targetPosition.Y = relativeMousePosition.Y;
                targetPosition.Y = Math.Clamp(targetPosition.Y, 0f, bounds.Height);
            }
        }
    }
}
