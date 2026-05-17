using Raylib_cs;
using System.Numerics;
using TCEngine.SceneManagement;

namespace TCEngine.UIold
{
    /// <summary>
    /// A <see cref="UIObject"/> intended to be clicked by the user to perform an action, <br/>
    /// while displaying a texture icon on the button.
    /// </summary>
    public class IconButton : Button
    {
        /// <summary>
        /// The texture icon to display on the <see cref="IconButton"/>.
        /// </summary>
        public Texture2D Icon { get; set; }

        /// <summary>
        /// Creates an instance of the <see cref="IconButton"/> class with the given parameters.
        /// </summary>
        /// <param name="scene">The <see cref="Scene"/> the <see cref="IconButton"/> is to exist in.</param>
        /// <param name="position">The position on the screen to display the text. Aligned to the top left.</param>
        /// <param name="size">The size of the interactable area on screen.</param>
        /// <param name="icon">The icon to be rendered on the <see cref="IconButton"/></param>
        /// <param name="color">The color of the button part behind the text.</param>
        /// <param name="rounded">Whether to draw the <see cref="IconButton"/> with rounded corners.</param>
        /// <param name="highlightOnClick">Highlight the <see cref="IconButton"/> when it is clicked by the user.</param>
        /// <param name="highlightOnScroll">Highlight the <see cref="IconButton"/> when the user scrolls on it.</param>
        public IconButton(Scene scene, Vector2 position, Vector2 size, Texture2D icon, Color color, bool rounded, bool highlightOnClick, bool highlightOnScroll)
            : base(scene, position, size, color, rounded, highlightOnClick, highlightOnScroll)
        {
            Icon = icon;
            drawRect = true;
        }
        /// <summary>
        /// Draws the <see cref="IconButton"/> to the screen.<br/>
        /// <see cref="Icon"/> is rendered in the center of the button.
        /// </summary>
        public override void OnDraw()
        {
            Vector2 rectCenter = new(
                rect.X + rect.Width / 2,
                rect.Y + rect.Height / 2
            );
            Vector2 iconCorner = new(
                rectCenter.X - Icon.Width / 2,
                rectCenter.Y - Icon.Height / 2
            );
            Raylib.DrawTextureEx(Icon, iconCorner, 0.0f, 1.0f, Color.White);
        }
    }
}