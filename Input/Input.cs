using Raylib_cs;

namespace TCEngine.Input
{
    
    /// <summary>
    /// Contains common functions for interacting with input devices.<br/>
    /// Used for checking states such as keys pressed.
    /// </summary>
    public static class Input
    {
        /// <summary>
        /// Checks if an <see cref="InputElement"/> is currently held down
        /// </summary>
        /// <param name="e">The input element to check</param>
        /// <returns>True if <paramref name="e"/> is down, otherwise false.</returns>
        public static bool IsDown(InputElement e)
        {
            return e.Type switch
            {
                InputType.Key => Raylib.IsKeyDown((KeyboardKey)e.Code),
                InputType.MouseButton => Raylib.IsMouseButtonDown((MouseButton)e.Code),
                InputType.MouseScroll => GetScroll(e.Code),
                _ => false
            };
        }

        /// <summary>
        /// Checks if an <see cref="InputElement"/> was pressed on the last frame
        /// </summary>
        /// <param name="e">The input element to check</param>
        /// <returns>True if <paramref name="e"/> was pressed, otherwise false.</returns>
        public static bool IsPressed(InputElement e)
        {
            return e.Type switch
            {
                InputType.Key => Raylib.IsKeyPressed((KeyboardKey)e.Code),
                InputType.MouseButton => Raylib.IsMouseButtonPressed((MouseButton)e.Code),
                InputType.MouseScroll => GetScrollPressed(e.Code),
                _ => false
            };
        }

        /// <summary>
        /// Checks the state of the mouse scroll wheel
        /// </summary>
        /// <param name="dir">The direction to check for.<br/>1 - scroll up <br/>-1 - scroll down</param>
        /// <returns>True if the mouse is scrolling in the given direction, otherwise false.</returns>
        private static bool GetScroll(int dir)
        {
            float delta = Raylib.GetMouseWheelMove();
            return dir > 0 ? delta > 0 : delta < 0;
        }

        /// <summary>
        /// Checks the state of the mouse scroll wheel<br/>
        /// Functionally identical to <see cref="GetScroll"/>, as scrolling is always considered pressed.
        /// </summary>
        /// <param name="dir">The direction to check for.<br/>1 - scroll up <br/>-1 - scroll down</param>
        /// <returns>True if the mouse is scrolling in the given direction, otherwise false.</returns>
        private static bool GetScrollPressed(int dir)
        {
            return GetScroll(dir);
        }
    }
}
