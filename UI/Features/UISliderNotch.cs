using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Threading.Channels;
using TCEngine.Resources;
using TCEngine.UI.Presets;

namespace TCEngine.UI.Features
{
    /// <summary>
    /// Represents a circular notch on a <see cref="Slider"/>.<br/>
    /// </summary>
    public class UISliderNotch
    {
        private Vector2 targetPosition = Vector2.Zero; // for discrete jumps
        private int discreteValues = 2;
        /// <summary>
        /// The position of the center of the <see cref="UISliderNotch"/> relative to the bounds of the <see cref="Slider"/>.<br/>
        /// </summary>
        public Vector2 Position { get; set; } = Vector2.Zero;
        /// <summary>
        /// The color of the <see cref="UISliderNotch"/>.
        /// </summary>
        public Color Color { get; set; } = Color.White;
        /// <summary>
        /// The radius in pixels of the <see cref="UISliderNotch"/>.<br/>
        /// </summary>
        public float Scale { get; set; } = 1f;
        /// <summary>
        /// If true, the slider will snap to discrete values instead of allowing continuous values.<br/>
        /// </summary>
        public bool Discrete { get; set; } = false;
        /// <summary>
        /// The number of discrete values the slider can have. Only used if Discrete is true.<br/>
        /// Default is 2, meaning the slider can only be at the minimum or maximum value.<br/>
        /// </summary>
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
        /// <summary>
        /// If true, the slider is horizontal. If false, the slider is vertical.<br/>
        /// </summary>
        public bool Horizontal { get; set; } = true;
        /// <summary>
        /// The current value of the slider notch, ranging from 0 to 1.<br/>
        /// At the minimum position of the slider (left or top), the value is 0.<br/>
        /// At the maximum position of the slider (right or bottom), the value is 1.<br/>
        /// </summary>
        public float Value { get; private set; }

        /// <summary>
        /// Draws a circle representing the <see cref="UISliderNotch"/> at its current position within the bounds of the <see cref="Slider"/>.<br/>
        /// </summary>
        /// <param name="bounds"></param>
        public void Draw(Rectangle bounds)
        {
            Raylib.DrawCircleV(bounds.Position + Position, Scale, Color);
        }
        /// <summary>
        /// Checks if the <see cref="UISliderNotch"/> is being interacted with, and updates its position and value accordingly.<br/>
        /// </summary>
        /// <param name="bounds">The bounds of the <see cref="UIObject"/> to stay within</param>
        /// <param name="pressed">Whether the slider is being pressed.<br/>
        /// Null means the <see cref="UIObject"/> is missing the <see cref="UIClickable"/> component, so a warning will be logged.</param>
        public void Update(Rectangle bounds, bool? pressed)
        {
            if (pressed == null)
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
