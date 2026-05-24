using System;
using System.Collections.Generic;
using System.Text;

namespace TCEngine.UI.Presets
{
    public class NumberInput : TextInput
    {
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
        public int? AllowedDecimalPlaces { get; set; }
        public NumberInput() : base()
        {
            AllowedCharacters = [.."0123456789".ToCharArray()];
        }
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
