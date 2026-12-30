using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// Represents a <see cref="Component"/> that can be updated.
    /// </summary>
    public interface IUpdatableComponent
    {
        /// <summary>
        /// Called every frame, to update the logic of a <see cref="Component"/>.
        /// </summary>
        void Update();
    }
    /// <summary>
    /// Represents a <see cref="Component"/> that can be updated during the interval between 2 frames.
    /// </summary>
    public interface IFrameIntervalUpdatableComponent
    {
        /// <summary>
        /// Called during the interval between each frame, to update the frame-interval logic of a <see cref="Component"/>.
        /// </summary>
        void IntervalUpdate();
    }
    /// <summary>
    /// Represents a <see cref="Component"/> that can be drawn to the screen.
    /// </summary>
    public interface IDrawableComponent
    {
        /// <summary>
        /// Called every frame, to draw <see cref="Component"/> data to the screen.
        /// </summary>
        void Draw();
    }
    /// <summary>
    /// Represents a <see cref="Component"/> that can have debug information drawn to the screen.
    /// </summary>
    public interface IDebugDrawableComponent
    {
        /// <summary>
        /// Called every frame, to draw <see cref="Component"/> debug information to the screen.
        /// </summary>
        void DrawDebug();
    }
}
