using System;
using System.IO;
using InfoBoardStudio.Models;
using Newtonsoft.Json;

namespace InfoBoardStudio.Services
{
    // Валери Стоянов F116382
    // Saves and loads CardModel data to/from JSON files.
    public sealed class CardStorageService
    {
        // Saves a card model into a JSON file.
        public void Save(string filePath, CardModel card)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Invalid file path.");

            if (card == null)
                throw new ArgumentNullException(nameof(card));

            var json = JsonConvert.SerializeObject(card, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        // Loads a card model from a JSON file.
        public CardModel Load(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found.");

            var json = File.ReadAllText(filePath);

            var card = JsonConvert.DeserializeObject<CardModel>(json);

            if (card == null)
                throw new InvalidOperationException("Failed to deserialize card.");

            return card;
        } 
    }
}
