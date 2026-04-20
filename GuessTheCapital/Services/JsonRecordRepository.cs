using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using GuessTheCapital.Interfaces;
using GuessTheCapital.Models;

namespace GuessTheCapital.Services
{
    public class JsonRecordRepository : IRecordRepository
    {
        private readonly string _filePath;

        public JsonRecordRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<RecordEntry> LoadRecords()
        {
            if (!File.Exists(_filePath))
            {
                return new List<RecordEntry>();
            }

            string json = File.ReadAllText(_filePath);

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter());

            List<RecordEntry> records = JsonSerializer.Deserialize<List<RecordEntry>>(json, options);

            if (records == null)
            {
                return new List<RecordEntry>();
            }

            return records;
        }

        public void SaveRecords(List<RecordEntry> records)
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Converters.Add(new JsonStringEnumConverter());

            string json = JsonSerializer.Serialize(records, options);
            File.WriteAllText(_filePath, json);
        }
    }
}