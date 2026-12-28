#nullable enable
using System;
using System.IO;
using AnimaLife.Application;
using AnimaLife.Domain;
using Newtonsoft.Json;

namespace AnimaLife.Infrastructure
{
    /// <summary>JSON save adapter using a temporary file before replacing the target.</summary>
    public sealed class JsonSaveRepository<TPayload> : ISaveRepository<TPayload>
    {
        private readonly string _directory;
        private readonly JsonSerializerSettings _settings;

        public JsonSaveRepository(string directory)
        {
            if (string.IsNullOrWhiteSpace(directory))
                throw new ArgumentException("Save directory is required.", nameof(directory));

            _directory = Path.GetFullPath(directory);
            _settings = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                TypeNameHandling = TypeNameHandling.None,
                MissingMemberHandling = MissingMemberHandling.Error
            };
        }

        public void Save(string slot, SaveEnvelope<TPayload> envelope)
        {
            if (envelope == null) throw new ArgumentNullException(nameof(envelope));

            Directory.CreateDirectory(_directory);
            string target = GetPath(slot);
            string temporary = target + ".tmp";
            string json = JsonConvert.SerializeObject(envelope, _settings);

            try
            {
                File.WriteAllText(temporary, json);
                if (File.Exists(target))
                    File.Replace(temporary, target, null);
                else
                    File.Move(temporary, target);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }

        public SaveEnvelope<TPayload> Load(string slot)
        {
            string path = GetPath(slot);
            if (!File.Exists(path))
                throw new FileNotFoundException("Save slot was not found.", path);

            string json = File.ReadAllText(path);
            SaveEnvelope<TPayload>? envelope =
                JsonConvert.DeserializeObject<SaveEnvelope<TPayload>>(json, _settings);
            return envelope ?? throw new InvalidDataException("Save file contains no data.");
        }

        public bool Exists(string slot) => File.Exists(GetPath(slot));

        public bool Delete(string slot)
        {
            string path = GetPath(slot);
            if (!File.Exists(path)) return false;
            File.Delete(path);
            return true;
        }

        private string GetPath(string slot)
        {
            if (string.IsNullOrWhiteSpace(slot))
                throw new ArgumentException("Save slot is required.", nameof(slot));

            for (int i = 0; i < slot.Length; i++)
            {
                char character = slot[i];
                bool valid = char.IsLetterOrDigit(character) || character == '-' || character == '_';
                if (!valid)
                    throw new ArgumentException("Save slot may contain only letters, digits, '-' and '_'.", nameof(slot));
            }

            return Path.Combine(_directory, slot + ".json");
        }
    }
}