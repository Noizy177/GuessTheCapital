using System.Collections.Generic;

namespace GuessTheCapital.Models
{
    public class Question
    {
        public string QuestionText { get; set; } = string.Empty;
        public string? ImagePath { get; set; }

        public List<string> AnswerOptions { get; set; } = new();
        public string CorrectAnswer { get; set; } = string.Empty;

        public CountryInfo SourceCountry { get; set; } = new CountryInfo();
    }
}