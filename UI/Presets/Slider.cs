using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;
using TCEngine.UI.Features;
using System.Net.Http.Headers;

namespace TCEngine.UI.Presets
{
    /// <summary>
    /// UIObject preset that represents a slider control.<br/>
    /// </summary>
    public class Slider : UIObject
    {
        /// <summary>
        /// Background feature for the slider. Draws a rectangular background behind the slider notch.<br/>
        /// </summary>
        public Color BackgroundColor
        {
            get
            {
                Background ??= new UIBackground()
                    {
                        Color = Color.White,
                        CornerRadius = 1
                    };    
                return Background.Color;
            }
            set
            {
                Background ??= new UIBackground()
                {
                    Color = value,
                    CornerRadius = 1
                };
                Background.Color = value;
            }
        }
        /// <summary>
        /// Colour of the slider notch. The notch is the draggable part of the slider that indicates the current value.<br/>
        /// </summary>
        public Color NotchColor
        {
            get
            {
                SliderNotch ??= new UISliderNotch()
                {
                    Color = Color.White,
                    Scale = 15
                };
                return SliderNotch.Color;
            }
            set
            {
                SliderNotch ??= new UISliderNotch()
                {
                    Color = value,
                    Scale = 15
                };
                SliderNotch.Color = value;
            }
        }
        /// <summary>
        /// If true, the slider will snap to discrete values instead of allowing continuous values.<br/>
        /// </summary>
        public bool Discrete
        {
            get => SliderNotch?.Discrete ?? false;
            set => SliderNotch?.Discrete = value;
        }
        /// <summary>
        /// The number of discrete values the slider can have. Only used if Discrete is true.<br/>
        /// Default is 2, meaning the slider can only be at the minimum or maximum value.<br/>
        /// </summary>
        public int DiscreteValues
        {
            get => SliderNotch?.DiscreteValues ?? 2;
            set => SliderNotch?.DiscreteValues = value;
        }
        /// <summary>
        /// If true, the slider is horizontal. If false, the slider is vertical.<br/>
        /// </summary>
        public bool Horizontal
        {
            get => SliderNotch?.Horizontal ?? false;
            set => SliderNotch?.Horizontal = value;
        }

        /// <summary>
        /// Constructor for the Slider class. Initialises the size, clickable feature, background, and slider notch.<br/>
        /// These can be modified after construction to change the appearance and behaviour of the slider.<br/>
        /// </summary>
        public Slider()
        {
            Size = new Vector2(150, 15);
            Clickable = new UIClickable();
            Background = new UIBackground()
            {
                Color = Color.White,
                CornerRadius = 1
            };
            SliderNotch = new UISliderNotch()
            {
                Color = Color.LightGray,
                Scale = 15
            };
        }
    }
}
