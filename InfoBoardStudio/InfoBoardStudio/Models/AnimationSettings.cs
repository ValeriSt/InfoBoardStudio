using System;

namespace InfoBoardStudio.Models
{
    // Валери Стоянов F116382
    // Holds animation-related settings for the card preview.
    public sealed class AnimationSettings
    {
        // Enables or disables the slideshow animation.
        public bool Enabled { get; set; } = true;

        // Interval in milliseconds between image changes.
        public int IntervalMs { get; set; } = 2000;

        // When true, the image will slightly "pan" to create a dynamic feel.
        public bool PanEffectEnabled { get; set; } = true;
    }
}
