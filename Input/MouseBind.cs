using Raylib_cs;

namespace TCEngine.Input
{
    /// <summary>
    /// Represents a mouse binding that can consist of multiple mouse buttons and supports different modes for checking mouse button states.<br/>
    /// Currently, does not support scroll wheel.
    /// </summary>
    public class MouseBind
    {
        private MultiBindMode mode;
        private List<MouseInput> binds;

        /// <summary>
        /// The list of buttons associated with this mouse button binding.<br/>
        /// Buttons can be bound to many MouseBinds.
        /// </summary>
        public List<MouseInput> Binds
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
        public MouseBind(params MouseInput[] buttons)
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
            foreach (MouseInput button in binds)
            {
                if ((int)button > 6) // scroll buttons
                {
                    float scroll = Raylib.GetMouseWheelMove();
                    switch (scroll)
                    {
                        case <= 0 when button == MouseInput.ScrollUp:
                        case >= 0 when button == MouseInput.ScrollDown:
                            return false;
                    }
                }
                if (!Raylib.IsMouseButtonDown((MouseButton)button))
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
            foreach (MouseInput button in binds)
            {
                if ((int)button > 6) // scroll buttons
                {
                    float scroll = Raylib.GetMouseWheelMove();
                    switch (scroll)
                    {
                        case > 0 when button == MouseInput.ScrollUp:
                        case < 0 when button == MouseInput.ScrollDown:
                            return true;
                    }
                }
                if (Raylib.IsMouseButtonDown((MouseButton)button))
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
            foreach (MouseInput button in binds)
            {
                if ((int)button > 6) // scroll buttons
                {
                    float scroll = Raylib.GetMouseWheelMove();
                    switch (scroll)
                    {
                        case <= 0 when button == MouseInput.ScrollUp:
                        case >= 0 when button == MouseInput.ScrollDown:
                            return false;
                    }
                }
                if (!Raylib.IsMouseButtonPressed((MouseButton)button))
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
            foreach (MouseInput button in binds)
            {
                if ((int)button > 6) // scroll buttons
                {
                    float scroll = Raylib.GetMouseWheelMove();
                    switch (scroll)
                    {
                        case > 0 when button == MouseInput.ScrollUp:
                        case < 0 when button == MouseInput.ScrollDown:
                            return true;
                    }
                }
                if (Raylib.IsMouseButtonPressed((MouseButton)button))
                    return true;
            }
            return false;
        }
    }

    /// <summary>
    /// Enum for referring to mouse buttons or scroll directions when making mouse binds
    /// </summary>
    public enum MouseInput
    {
        /// <summary>
        /// The left mouse button
        /// </summary>
        LeftButton = MouseButton.Left,
        /// <summary>
        /// The right mouse button
        /// </summary>
        RightButton = MouseButton.Right,
        /// <summary>
        /// The middle mouse button (scroll wheel click)
        /// </summary>
        MiddleButton = MouseButton.Middle,
        /// <summary>
        /// Optional side button for some mice
        /// </summary>
        SideButton = MouseButton.Side,
        /// <summary>
        /// Optional side button for some mice
        /// </summary>
        ExtraButton = MouseButton.Extra,
        /// <summary>
        /// Optional side button for some mice
        /// </summary>
        ForwardButton =  MouseButton.Forward,
        /// <summary>
        /// Optional side button for some mice
        /// </summary>
        BackButton =  MouseButton.Back,
        /// <summary>
        /// Bind for moving the scroll wheel upwards
        /// </summary>
        ScrollUp = 7,
        /// <summary>
        /// Bind for moving the scroll wheel downwards
        /// </summary>
        ScrollDown = 8,
    }
}