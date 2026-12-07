using System;
using System.IO;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    // Saves PlayerProgress as JSON in one file. Writes go to a temp file first, so a crash never leaves a half file.
    public sealed class FileProgressStore
    {
        private readonly string _filePath;
        private readonly string _tempFilePath;

        public FileProgressStore(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Path cannot be null or empty.", nameof(filePath));

            _filePath = filePath;
            _tempFilePath = filePath + ".tmp";
        }

        public bool TryLoad(out PlayerProgress progress)
        {
            if (!File.Exists(_filePath))
            {
                progress = null;
                return false;
            }

            string json = File.ReadAllText(_filePath);
            progress = PlayerProgressJson.FromJson(json);
            return true;
        }

        public void Save(PlayerProgress progress)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));

            string json = PlayerProgressJson.ToJson(progress);
            File.WriteAllText(_tempFilePath, json);

            if (File.Exists(_filePath))
                File.Replace(_tempFilePath, _filePath, null);
            else
                File.Move(_tempFilePath, _filePath);
        }
    }
}
