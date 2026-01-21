using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace InfoBoardStudio.Services
{
    // Валери Стоянов F116382
    // Provides slideshow navigation over a list of image files.
    public sealed class SlideshowService
    {
        private readonly List<string> _images = new();
        private int _index = -1;

        
        // Returns the currently selected image path or null if none.
        public string? Current => (_index >= 0 && _index < _images.Count) ? _images[_index] : null;

        // Loads all supported images from a folder.
        public void LoadFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
                throw new DirectoryNotFoundException("Folder does not exist.");

            var supported = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };

            _images.Clear();
            _images.AddRange(Directory
                .EnumerateFiles(folderPath)
                .Where(f => supported.Contains(Path.GetExtension(f)))
                .OrderBy(f => f));

            _index = _images.Count > 0 ? 0 : -1;
        }

        // Moves to the next image (wraps around).
        public string? Next()
        {
            if (_images.Count == 0) return null;
            _index = (_index + 1) % _images.Count;
            return Current;
        }
    }
}
