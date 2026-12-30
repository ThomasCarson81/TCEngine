using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Presets
{
    /// <summary>
    /// Input field for entering numbers only.<br/>
    /// Allows configuration for allowing negative numbers, decimal numbers, and limiting the number of decimal places.<br/>
    /// </summary>
    public class NumberInput : TextInput
    {
        /// <summary>
        /// Whether to allow negative numbers to be entered. If true, the '-' character is allowed at the beginning of the input.<br/>
        /// </summary>
        public bool AllowNegative
        {
            get
            {
                return AllowedCharacters.Contains('-');
            }
            set
            {
                if (value)
                {
                    if (!AllowNegative)
                        AllowedCharacters.Add('-');
                }
                else
                {
                    AllowedCharacters.Remove('-');
                }
            }
        }
        /// <summary>
        /// Whether to allow decimal numbers to be entered. If true, the '.' character is allowed in the input.<br/>
        /// </summary>
        public bool AllowDecimal
        {
            get
            {
                return AllowedCharacters.Contains('.');
            }
            set
            {
                if (value)
                {
                    if (!AllowDecimal)
                        AllowedCharacters.Add('.');
                }
                else
                {
                    AllowedCharacters.Remove('.');
                }
            }
        }
        /// <summary>
        /// The number of decimal places allowed in the input. If null, there is no limit on decimal places.<br/>
        /// </summary>
        public int? AllowedDecimalPlaces { get; set; }
        /// <summary>
        /// Constructor for the NumberInput class. Initialises the allowed characters to digits only.
        /// </summary>
        public NumberInput() : base()
        {
            AllowedCharacters = [.."0123456789".ToCharArray()];
        }
        /// <summary>
        /// Overrides the base method to check if a character is allowed in the input. Checks for negative and decimal characters based on the configuration.
        /// </summary>
        /// <param name="c">Character to check</param>
        /// <returns>True if the character is allowed, false otherwise</returns>
        protected override bool IsCharAllowed(char c)
        {
            if (!base.IsCharAllowed(c))
                return false;
            if (c == '-' && CursorPosition != 0 && !Value.Contains('-'))
                return false; // Only allow one '-' at the beginning
            if (c == '.')
            {
                if (Value.Contains('.'))
                    return false; // Only allow one '.'
                int decimals = Value.Length - CursorPosition - 1;
                if (AllowedDecimalPlaces.HasValue && decimals >= AllowedDecimalPlaces.Value)
                    return false; // Don't allow more decimal places than allowed
            }
            if (AllowedDecimalPlaces.HasValue && Value.Contains('.'))
            {
                int decimalIndex = Value.IndexOf('.');
                int decimals = Value.Length - decimalIndex - 1;
                if (CursorPosition > decimalIndex && decimals >= AllowedDecimalPlaces.Value)
                    return false; // Don't allow more decimal places than allowed
            }
            return true;
        }
    }
}
