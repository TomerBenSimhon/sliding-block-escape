using System;
using System.IO;
using Newtonsoft.Json;
using SlidingBlock.Core;

namespace SlidingBlock.Services
{
    // Saves PlayerProgress as JSON in one file. Writes go to a temp file first, so a crash never leaves a half file.
    public sealed class FileProgressStore
    {
        private readonly string _filePath;
        private readonly string _tempFilePath;
        private readonly string _brokenFilePath;

        public FileProgressStore(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Path cannot be null or empty.", nameof(filePath));

            _filePath = filePath;
            _tempFilePath = filePath + ".tmp";
            _brokenFilePath = filePath + ".broken";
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

        // Always returns a usable progress: the saved one, or a new player when there is no file,
        // a broken file, or a file from a newer version. A bad file is moved to .broken, never deleted.
        public PlayerProgress LoadOrStartNew(out ProgressLoadStatus status)
        {
            try
            {
                if (TryLoad(out PlayerProgress progress))
                {
                    status = ProgressLoadStatus.Loaded;
                    return progress;
                }

                status = ProgressLoadStatus.NoFile;
                return new PlayerProgress();
            }
            catch (JsonException)
            {
                MoveAside();
                status = ProgressLoadStatus.BrokenFile;
                return new PlayerProgress();
            }
            catch (NotSupportedException)
            {
                MoveAside();
                status = ProgressLoadStatus.NewerVersion;
                return new PlayerProgress();
            }
        }

        // Keeps a bad file for later instead of deleting it. Only one backup: an older one is replaced.
        private void MoveAside()
        {
            if (File.Exists(_brokenFilePath)) File.Delete(_brokenFilePath);
            File.Move(_filePath, _brokenFilePath);
        }
    }
}
