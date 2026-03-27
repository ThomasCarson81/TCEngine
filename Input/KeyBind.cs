using System;
using System.Collections.Generic;
using System.Text;
using Raylib_cs;

namespace TCEngine.Input
{
    /// <summary>
    /// Represents a key binding that can consist of multiple keys and supports different modes for checking key states.
    /// </summary>
    public class KeyBind
    {
        private MultiBindMode mode;
        private List<KeyboardKey> binds;

        /// <summary>
        /// The list of keys associated with this key binding.<br/>
        /// Keys can be bound to many KeyBinds.
        /// </summary>
        public List<KeyboardKey> Binds
        {
            get => binds;
            set => binds = value;
        }
        /// <summary>
        /// The mode that determines how multiple keys are evaluated.<br/>
        /// If set to Any, the KeyBind is considered active if any of the keys are pressed or down.<br/>
        /// If set to All, all keys must be pressed or down for the KeyBind to be active.<br/>
        /// If only one key is bound, the mode has no effect.
        /// </summary>
        public MultiBindMode Mode
        {
            get => mode;
            set => mode = value;
        }
        /// <summary>
        /// Initializes a new instance of the KeyBind class with the specified keys.
        /// </summary>
        /// <param name="keys">The keys used to trigger this KeyBind</param>
        public KeyBind(params KeyboardKey[] keys)
        {
            binds = [.. keys];
        }

        /// <summary>
        /// Checks if the key bind is currently held down based on the specified mode.
        /// </summary>
        /// <returns>True if the key bind is down, false otherwise.</returns>
        public bool IsDown()
        {
            return  (mode == MultiBindMode.Any) ? IsAnyDown() :  IsAllDown();
        }
        /// <summary>
        /// Checks if the key bind has been pressed on this frame based on the specified mode.
        /// </summary>
        /// <returns>True if the key bind was pressed on this frame, false otherwise.</returns>
        public bool IsPressed()
        {
            return (mode == MultiBindMode.Any) ? IsAnyPressed() : IsAllPressed();
        }
        /// <summary>
        /// Checks if every key in <see cref="Binds"/> is currently held down.
        /// </summary>
        /// <returns>True if all keys are down, false otherwise.</returns>
        private bool IsAllDown()
        {
            foreach (var key in binds)
            {
                if (!Raylib.IsKeyDown(key))
                    return false;
            }
            return true;
        }
        /// <summary>
        /// Checks if any key in <see cref="Binds"/> is currently held down.
        /// </summary>
        /// <returns>True if any key is down, false otherwise.</returns>
        private bool IsAnyDown()
        {
            foreach (var key in binds)
            {
                if (Raylib.IsKeyDown(key))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// Checks if every key in <see cref="Binds"/> has been pressed on this frame.
        /// </summary>
        /// <returns>True if all keys were pressed on this frame, false otherwise.</returns>
        private bool IsAllPressed()
        {
            foreach (var key in binds)
            {
                if (!Raylib.IsKeyPressed(key))
                    return false;
            }
            return true;
        }
        /// <summary>
        /// Checks if any key in <see cref="Binds"/> has been pressed on this frame.
        /// </summary>
        /// <returns>True if any key was pressed on this frame, false otherwise.</returns>
        private bool IsAnyPressed()
        {
            foreach (var key in binds)
            {
                if (Raylib.IsKeyPressed(key))
                    return true;
            }
            return false;
        }
    }

}
