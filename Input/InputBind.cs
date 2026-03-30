namespace TCEngine.Input
{
    /// <summary>
    /// Represents a binding from any number of input chords to an action.
    /// </summary>
    public class InputBind // = OR between chords
    {
        /// <summary>
        /// The <see cref="InputChord"/>s used to trigger this bind.
        /// </summary>
        public List<InputChord> Chords = new();

        /// <summary>
        /// Instantiates a new <see cref="InputBind"/> using the given <see cref="InputChord"/>s
        /// </summary>
        /// <param name="chords">The <see cref="InputChord"/>s used to trigger the <see cref="InputBind"/></param>
        public InputBind(params InputChord[] chords)
        {
            Chords.AddRange(chords);
        }
        
        /// <summary>
        /// Checks if any of the <see cref="InputChord"/>s from <see cref="Chords"/> are currently down.
        /// </summary>
        /// <returns>True if any <see cref="InputChord"/> is down, otherwise false.</returns>
        public bool IsDown()
        {
            return Chords.Any(c => c.IsDown());
        }
        
        /// <summary>
        /// Checks if any of the <see cref="InputChord"/>s from <see cref="Chords"/> were pressed on the last frame.
        /// </summary>
        /// <returns>True if any <see cref="InputChord"/> were pressed, otherwise false.</returns>
        public bool IsPressed()
        {
            return Chords.Any(c => c.IsPressed());
        }
    }
}
