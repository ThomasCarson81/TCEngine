using Raylib_cs;

namespace TCEngine.UIold
{
    /// <summary>
    /// Holds data relating to a UI Event.
    /// </summary>
    /// <param name="button"></param>
    public class UIEventArgs(MouseButton button) : EventArgs
    {
        /// <summary>
        /// The <see cref="MouseButton"/> the user interacted with the <see cref="UIObject"/> with.<br/>
        /// In the case of Scroll events, this is set to NULL. (subject to change)
        /// </summary>
        public MouseButton Button { get; } = button;
    }
}
