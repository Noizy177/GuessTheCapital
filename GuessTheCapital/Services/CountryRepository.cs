using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using GuessTheCapital.Models;

namespace GuessTheCapital.Services
{
    public class CountryRepository
    {
        private readonly string _filePath;

        public CountryRepository(string filePath)
        {
            _filePath = filePath;
        }

        public List<CountryInfo> LoadCountries()
        {
            if (!File.Exists(_filePath))
            {
                return new List<CountryInfo>();
            }

            string json = File.ReadAllText(_filePath);

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.Converters.Add(new JsonStringEnumConverter());

            List<CountryInfo>? countries = JsonSerializer.Deserialize<List<CountryInfo>>(json, options);

            return countries ?? new List<CountryInfo>();
        }
    }
}