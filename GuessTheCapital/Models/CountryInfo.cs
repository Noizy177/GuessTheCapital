using GuessTheCapital.Enums;

namespace GuessTheCapital.Models
{
    public class CountryInfo
    {
        public string CountryName { get; set; } = string.Empty;
        public string CapitalName { get; set; } = string.Empty;
        public RegionType Region { get; set; }

        public string? FlagPath { get; set; }
        public string? ContourPath { get; set; }
        public string? LandmarkPath { get; set; }
    }
}