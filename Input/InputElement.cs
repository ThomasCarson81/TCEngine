using Raylib_cs;

namespace TCEngine.Input
{
    /// <summary>
    /// Represents any input such as a key, a mouse button, or scroll direction
    /// </summary>
    public struct InputElement
    {
        /// <summary>
        /// The type of input element, such as keyboard key, mouse button, or scroll direction
        /// </summary>
        public InputType Type;
        /// <summary>
        /// The code corresponding to the exact input of the given <see cref="Type"/>
        /// </summary>
        public int Code;

        /// <summary>
        /// Instantiates an <see cref="InputElement"/> of the given <see cref="InputType"/> and code.
        /// </summary>
        /// <param name="type">The <see cref="InputType"/> of the element.</param>
        /// <param name="code">The code corresponding to the exact input of the given <paramref name="type"/></param>
        public InputElement(InputType type, int code)
        {
            Type = type;
            Code = code;
        }
        /// <summary>
        /// Shortcut constructor for a keyboard key
        /// </summary>
        /// <param name="key">The key code of the key</param>
        public static InputElement Key(KeyboardKey key)
            => new(InputType.Key, (int)key);
        /// <summary>
        /// Shortcut constructor for a mouse button
        /// </summary>
        /// <param name="button">The mouse button</param>
        public static InputElement Mouse(MouseButton button)
            => new(InputType.MouseButton, (int)button);
        /// <summary>
        /// Shortcut constructor for scrolling up
        /// </summary>
        public static InputElement ScrollUp()
            => new(InputType.MouseScroll, +1);
        /// <summary>
        /// Shortcut constructor for scrolling down
        /// </summary>
        public static InputElement ScrollDown()
            => new(InputType.MouseScroll, -1);
    }
    
    /// <summary>
    /// Types of supported input devices<br/>
    /// Other device types may be supported in the future
    /// </summary>
    public enum InputType
    {
        /// <summary>
        /// A keyboard key
        /// </summary>
        Key,
        /// <summary>
        /// A mouse button (main, or side buttons)
        /// </summary>
        MouseButton,
        /// <summary>
        /// A mouse scroll direction (up or down) 
        /// </summary>
        MouseScroll
    }
}
