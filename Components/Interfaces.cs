using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.Components
{
    /// <summary>
    /// Represents a component that can be updated
    /// </summary>
    public interface IUpdatableComponent
    {
        /// <summary>
        /// Called every frame, to update the logic of a component
        /// </summary>
        void Update();
    }
    /// <summary>
    /// Represents a component that can be drawn
    /// </summary>
    public interface IDrawableComponent
    {
        /// <summary>
        /// Called every frame, to draw component data to the screen
        /// </summary>
        void Draw();
    }
    /// <summary>
    /// Represents a component that can have debug information drawn
    /// </summary>
    public interface IDebugDrawableComponent
    {
        /// <summary>
        /// Called every frame, to draw component debug information to the screen
        /// </summary>
        void DrawDebug();
    }
}
