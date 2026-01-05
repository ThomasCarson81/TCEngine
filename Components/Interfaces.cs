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
        void Update();
    }
    /// <summary>
    /// Represents a component that can be drawn
    /// </summary>
    public interface IDrawableComponent
    {
        void Draw();
    }
    /// <summary>
    /// Represents a component that can have debug information drawn
    /// </summary>
    public interface IDebugDrawableComponent
    {
        void DrawDebug();
    }
}
