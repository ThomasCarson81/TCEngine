using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Raylib_cs;
using TCEngine.GameObjects;
using TCEngine.Graphics;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// Used for collision detection between <see cref="GameObject"/>s<br/>
    /// </summary>
    public class Collider : Component, IUpdatableComponent, IDebugDrawableComponent
    {
        private Rectangle bounds;
        /// <summary>
        /// Describes the position and size of the bounding box of this <see cref="Collider"/>.
        /// </summary>
        public Rectangle Bounds
        {
            get
            {
                Vector2 pos = ownerTransform?.Position ?? new Vector2(0, 0);
                return new Rectangle(pos.X, pos.Y, bounds.Width, bounds.Height);
            }
            private set { bounds = value; }
        }
        /// <summary>
        /// Defines the layer in which this <see cref="Collider"/> exists.<br/>
        /// Used to ignore collisions between objects that should not interact.
        /// </summary>
        public int Layer;

        private Transform? ownerTransform;

        /// <summary>
        /// Used for collision detection between <see cref="GameObject"/>s<br/>
        /// </summary>
        /// <param name="owner">The <see cref="GameObject"/> to attach to</param>
        /// <param name="bounds">The hitbox of the <see cref="Collider"/></param>
        public Collider(GameObject owner, Rectangle bounds) : base(owner)
        {
            Bounds = bounds;
        }
        /// <summary>
        /// Called when the Collider is attached to a GameObject<br/>
        /// </summary>
        protected override void OnAttach()
        {
            ownerTransform = Owner?.GetComponent<Transform>();
            if (ownerTransform == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) Collider requires Transform. Disabling Collider");
                Enabled = false;
            }
        }
        /// <summary>
        /// Called every frame to update the Collider's position<br/>
        /// Does not check for collisions.
        /// </summary>
        public void Update()
        {
            if (ownerTransform == null)
            {
                Debug.LogError($"({Owner?.GetType().Name}) Collider has no Transform. Disabling Collider");
                Enabled = false;
                return;
            }
            Bounds = new Rectangle(ownerTransform.Position.X, ownerTransform.Position.Y, Bounds.Width, Bounds.Height);
        }
        /// <summary>
        /// Checks if this Collider intersects with another Collider<br/>
        /// </summary>
        /// <param name="other">The other <see cref="Collider"/></param>
        /// <returns>True if the <see cref="Collider"/>s intersect, false otherwise.</returns>
        public bool Intersects(Collider other)
        {
            return Raylib.CheckCollisionRecs(this.Bounds, other.Bounds);
        }
        /// <summary>
        /// Draws the Collider's bounds as a red rectangle for debugging purposes<br/>
        /// </summary>
        public void DrawDebug()
        {
            if (Camera.Active == null)
            {
                Debug.LogWarning("No active camera to draw Collider debug info.");
                return;
            }
            Vector2 screenLocation = Camera.Active.WorldToScreenSpace(new Vector2(Bounds.X, Bounds.Y));
            Rectangle screenRect = new(
                screenLocation.X,
                screenLocation.Y,
                Bounds.Width * Camera.Active.Zoom,
                Bounds.Height * Camera.Active.Zoom);
            Raylib.DrawRectangleLinesEx(screenRect, 2, Color.Red);
        }
    }
}
