namespace TCEngine.Input
{
    /// <summary>
    /// Represents an <see cref="InputElement"/> or series of <see cref="InputElement"/>s used to trigger an <see cref="InputBind"/>
    /// </summary>
    public class InputChord
    {
        /// <summary>
        /// The <see cref="InputElement"/>s used to trigger the <see cref="InputChord"/>
        /// </summary>
        public List<InputElement> Elements = new();

        /// <summary>
        /// Instantiates a new <see cref="InputChord"/> using the given <see cref="InputElement"/>s
        /// </summary>
        /// <param name="elements">The <see cref="InputElement"/>s used to trigger the <see cref="InputChord"/></param>
        public InputChord(params InputElement[] elements)
        {
            Elements.AddRange(elements);
        }
        
        /// <summary>
        /// Checks if any of the <see cref="InputElement"/>s in the <see cref="InputChord"/> are currently down.
        /// </summary>
        /// <returns>True if any <see cref="InputElement"/> is down, otherwise false.</returns>
        public bool IsDown()
        {
            return Elements.All(Input.IsDown);
        }

        /// <summary>
        /// Checks if any of the <see cref="InputElement"/>s in the <see cref="InputChord"/> were pressed on the last frame.
        /// </summary>
        /// <returns>True if any <see cref="InputElement"/> were pressed, otherwise false.</returns>
        public bool IsPressed()
        {
            return Elements.All(Input.IsDown) && // all inputs down
                   Elements.Any(Input.IsPressed); // and at least one triggered this frame
        }
    }
}
