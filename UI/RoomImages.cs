using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace UI
{
    public static class RoomImages
    {
        private static readonly Dictionary<string, Image> _cache = new Dictionary<string, Image>(StringComparer.OrdinalIgnoreCase);

        public static Image? GetImageForRoom(string roomType, string bedType)
        {
            string normalizedBeds = string.IsNullOrWhiteSpace(bedType) ? "1 Bed" : bedType.Trim();

            if (_cache.TryGetValue(normalizedBeds, out Image? cached))
                return cached;

            string fileName = normalizedBeds switch
            {
                "3 Beds" => "3 beds.jpg",
                "2 Beds" => "2 Beds.jpg",
                _ => "1 Bed.jpg"
            };

            // Look in bin\...\Images\ first, then fall back to solution-level ..\..\..\..\Images\
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidatePaths =
            {
                Path.Combine(baseDir, "Images", fileName),
                Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "Images", fileName))
            };

            foreach (string path in candidatePaths)
            {
                if (File.Exists(path))
                {
                    // Load into memory without locking the .jpg file on disk
                    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                    using var temp = Image.FromStream(stream);
                    Bitmap copy = new Bitmap(temp);
                    _cache[normalizedBeds] = copy;
                    return copy;
                }
            }

            return null;
        }
    }
}