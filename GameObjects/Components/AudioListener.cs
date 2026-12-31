using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.GameObjects.Components
{
    /// <summary>
    /// A class that represents an audio listener in the game.
    /// </summary>
    public class AudioListener : Component, IUpdatableComponent
    {

        /// <summary>
        /// The currently active <see cref="AudioListener"/> in the scene.<br/>
        /// </summary>
        public static AudioListener? ActiveListener;

        /// <summary>
        /// The <see cref="Transform"/> component of the <see cref="AudioListener"/>.
        /// </summary>
        internal Transform? ownerTransform;

        /// <summary>
        /// Whether the audio should be directional.<br/>
        /// Note that audio can only pan left and right, not up and down.
        /// </summary>
        public bool DirectionalAudio { get; set; } = false;

        /// <summary>
        /// Whether the audio volume should fade with distance from the listener.
        /// </summary>
        public bool FadeWithDistance { get; set; } = false;

        /// <summary>
        /// Constructs a new instance of the <see cref="AudioListener"/> class.
        /// </summary>
        /// <param name="owner">The game object that owns this component.</param>
        /// <param name="directionalAudio">Whether the audio should be directional.</param>
        /// <param name="fadeWithDistance">Whether the audio volume should fade with distance.</param>
        public AudioListener(GameObject owner, bool directionalAudio = false, bool fadeWithDistance = false) : base(owner)
        {
            DirectionalAudio = directionalAudio;
            FadeWithDistance = fadeWithDistance;
        }

        private void CheckOwnerTransform()
        {
            if (ownerTransform == null)
            {
                ownerTransform = Owner?.GetComponent<Transform>(false);
                if (ownerTransform == null)
                {
                    if (DirectionalAudio)
                    {
                        Debug.LogError($"({Owner?.GetType().Name}) AudioListener requires Transform for directional audio. Disabling directional audio.");
                        DirectionalAudio = false;
                    }
                    else if (FadeWithDistance)
                    {
                        Debug.LogError($"({Owner?.GetType().Name}) AudioListener requires Transform for fading with distance. Disabling fade with distance.");
                        FadeWithDistance = false;
                    }
                }
            }
        }

        /// <summary>
        /// Called when the <see cref="AudioListener"/> is attached to a <see cref="GameObject"/><br/>
        /// </summary>
        protected override void OnAttach()
        {
            CheckOwnerTransform();
        }

        /// <summary>
        /// Updates the <see cref="AudioListener"/> by checking if the owner has a <see cref="Transform"/> component.<br/>
        /// Only checks if <see cref="DirectionalAudio"/> or <see cref="FadeWithDistance"/> is enabled.<br/>
        /// </summary>
        public void Update()
        {
            if (DirectionalAudio || FadeWithDistance)
            {
                CheckOwnerTransform();
            }
        }

        /// <summary>
        /// Checks if the <see cref="AudioListener"/> is the active listener in the scene, and removes it if it is.<br/>
        /// </summary>
        protected override void OnDetach()
        {
            if (ActiveListener == this)
            {
                ActiveListener = null;
            }
        }
    }
}
