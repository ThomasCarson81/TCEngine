using Raylib_cs;

namespace TCEngine.UI
{
    /// <summary>
    /// Holds data relating to a UI Click Event.
    /// </summary>
    /// <param name="button"></param>
    public class UIClickEventArgs(MouseButton button) : EventArgs
    {
        /// <summary>
        /// The <see cref="MouseButton"/> the user interacted with the <see cref="UIObject"/> with.<br/>
        /// </summary>
        public MouseButton Button { get; } = button;
    }
}
