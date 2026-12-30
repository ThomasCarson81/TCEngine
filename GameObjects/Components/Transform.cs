using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using TCEngine.GameObjects;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// A Component that describes the position, rotation, and scale of a <see cref="GameObject"/><br/>
    /// </summary>
    public sealed class Transform : Component
    {
        /// <summary>
        /// The current position of this object in the world.
        /// </summary>
        public Vector2 Position { get; set; }
        /// <summary>
        /// The clockwise rotation in degrees of this object.
        /// </summary>
        public float Rotation { get; set; }
        /// <summary>
        /// The scale of this object.
        /// </summary>
        public Vector2 Scale { get; set; }
        /// <summary>
        /// Describes the position, rotation, and scale of a <see cref="GameObject"/><br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> being described</param>
        /// <param name="position">The position in world space of <paramref name="owner"/></param>
        /// <param name="rotation">The rotation in degrees of <paramref name="owner"/></param>
        /// <param name="scale">The scale of <paramref name="owner"/></param>
        public Transform(GameObject owner, Vector2? position = null, float rotation = 0.0f, Vector2? scale = null) : base(owner)
        {
            if (position == null)
            {
                Position = Vector2.Zero;
            }
            else
            {
                Position = position.Value;
            }
            Rotation = rotation;
            if (scale == null)
            {
                Scale = Vector2.One;
            }
            else
            {
                Scale = scale.Value;
            }

        }
    }
}
