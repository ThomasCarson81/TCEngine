using Raylib_cs;

namespace TCEngine.Input
{
    /// <summary>
    /// Represents a mouse binding that can consist of multiple mouse buttons and supports different modes for checking mouse button states.<br/>
    /// Currently does not support scroll wheel.
    /// </summary>
    public class MouseBind
    {
        private MultiBindMode mode;
        private List<MouseButton> binds;

        /// <summary>
        /// The list of buttons associated with this mouse button binding.<br/>
        /// Buttons can be bound to many MouseBinds.
        /// </summary>
        public List<MouseButton> Binds
        {
            get => binds;
            set => binds = value;
        }
        /// <summary>
        /// The mode that determines how multiple buttons are evaluated.<br/>
        /// If set to Any, the MouseBind is considered active if any of the buttons are pressed or down.<br/>
        /// If set to All, all buttons must be pressed or down for the MouseBind to be active.<br/>
        /// If only one button is bound, the mode has no effect.
        /// </summary>
        public MultiBindMode Mode
        {
            get => mode;
            set => mode = value;
        }
        /// <summary>
        /// Initializes a new instance of the MouseBind class with the specified buttons.
        /// </summary>
        /// <param name="buttons">The buttons used to trigger this MouseBind</param>
        public MouseBind(params MouseButton[] buttons)
        {
            binds = [.. buttons];
        }

        /// <summary>
        /// Checks if the button bind is currently held down based on the specified mode.
        /// </summary>
        /// <returns>True if the button bind is down, false otherwise.</returns>
        public bool IsDown()
        {
            return (mode == MultiBindMode.Any) ? IsAnyDown() : IsAllDown();
        }
        /// <summary>
        /// Checks if the button bind has been pressed on this frame based on the specified mode.
        /// </summary>
        /// <returns>True if the button bind was pressed on this frame, false otherwise.</returns>
        public bool IsPressed()
        {
            return (mode == MultiBindMode.Any) ? IsAnyPressed() : IsAllPressed();
        }
        /// <summary>
        /// Checks if every button in <see cref="Binds"/> is currently held down.
        /// </summary>
        /// <returns>True if all buttons are down, false otherwise.</returns>
        private bool IsAllDown()
        {
            foreach (var button in binds)
            {
                if (!Raylib.IsMouseButtonDown(button))
                    return false;
            }
            return true;
        }
        /// <summary>
        /// Checks if any button in <see cref="Binds"/> is currently held down.
        /// </summary>
        /// <returns>True if any button is down, false otherwise.</returns>
        private bool IsAnyDown()
        {
            foreach (var button in binds)
            {
                if (Raylib.IsMouseButtonDown(button))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// Checks if every button in <see cref="Binds"/> has been pressed on this frame.
        /// </summary>
        /// <returns>True if all buttons were pressed on this frame, false otherwise.</returns>
        private bool IsAllPressed()
        {
            foreach (var button in binds)
            {
                if (!Raylib.IsMouseButtonPressed(button))
                    return false;
            }
            return true;
        }
        /// <summary>
        /// Checks if any button in <see cref="Binds"/> has been pressed on this frame.
        /// </summary>
        /// <returns>True if any button was pressed on this frame, false otherwise.</returns>
        private bool IsAnyPressed()
        {
            foreach (var button in binds)
            {
                if (Raylib.IsMouseButtonPressed(button))
                    return true;
            }
            return false;
        }
    }
}