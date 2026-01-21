using System.Collections.Generic;

namespace InfoBoardStudio.Models
{
    // Валери Стоянов F116382
    /// Represents the data shown on a single card in the application.
    public sealed class CardModel
    {
        // Card title (plain text).
        public string Title { get; set; } = "Welcome to InfoBoard Studio";

        // Rich text content stored as RTF (so we can keep formatting).
        public string BodyRtf { get; set; } =
            @"{\rtf1\ansi This is \b rich\b0  text.\par You can style it later.}";

        // List of image paths used for slideshow.
        public List<string> ImagePaths { get; set; } = new();

        // Animation settings for this card.
        public AnimationSettings Animation { get; set; } = new();

        // Theme identifier: "Light" or "Dark".
        public string Theme { get; set; } = "Dark";

        public string ImagesFolder { get; set; } = "";

        public string Language { get; set; } = "en";
    }
}
