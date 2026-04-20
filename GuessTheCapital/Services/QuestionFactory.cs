using System;
using System.Collections.Generic;
using System.Linq;
using GuessTheCapital.Enums;
using GuessTheCapital.Models;

namespace GuessTheCapital.Services
{
    public class QuestionFactory
    {
        private readonly Random _random = new Random();

        public List<Question> CreateQuestions(List<CountryInfo> allCountries, GameSettings settings)
        {
            List<CountryInfo> filteredCountries = FilterCountries(allCountries, settings);

            if (filteredCountries.Count < 4)
            {
                throw new InvalidOperationException("Недостаточно данных для формирования вопросов.");
            }

            if (settings.QuestionCount > filteredCountries.Count)
            {
                throw new InvalidOperationException("Количество вопросов превышает количество доступных стран.");
            }

            List<CountryInfo> selectedCountries = filteredCountries
                .OrderBy(x => _random.Next())
                .Take(settings.QuestionCount)
                .ToList();

            List<Question> questions = new List<Question>();

            foreach (CountryInfo country in selectedCountries)
            {
                List<string> wrongAnswers = filteredCountries
                    .Where(x => x.CountryName != country.CountryName)
                    .Select(x => x.CapitalName)
                    .Distinct()
                    .OrderBy(x => _random.Next())
                    .Take(3)
                    .ToList();

                List<string> answerOptions = new List<string>();
                answerOptions.Add(country.CapitalName);
                answerOptions.AddRange(wrongAnswers);

                answerOptions = answerOptions.OrderBy(x => _random.Next()).ToList();

                Question question = new Question();
                question.QuestionText = BuildQuestionText(country, settings.QuestionMode);
                question.ImagePath = BuildImagePath(country, settings.QuestionMode);
                question.CorrectAnswer = country.CapitalName;
                question.AnswerOptions = answerOptions;
                question.SourceCountry = country;

                questions.Add(question);
            }

            return questions;
        }

        private List<CountryInfo> FilterCountries(List<CountryInfo> allCountries, GameSettings settings)
        {
            IEnumerable<CountryInfo> result = allCountries;

            if (settings.Region != RegionType.World)
            {
                result = result.Where(x => x.Region == settings.Region);
            }

            if (settings.QuestionMode == QuestionMode.Flags)
            {
                result = result.Where(x => !string.IsNullOrWhiteSpace(x.FlagPath));
            }
            else if (settings.QuestionMode == QuestionMode.Contours)
            {
                result = result.Where(x => !string.IsNullOrWhiteSpace(x.ContourPath));
            }
            else if (settings.QuestionMode == QuestionMode.Landmarks)
            {
                result = result.Where(x => !string.IsNullOrWhiteSpace(x.LandmarkPath));
            }

            return result.ToList();
        }

        private string BuildQuestionText(CountryInfo country, QuestionMode mode)
        {
            if (mode == QuestionMode.Classic)
            {
                return "Выберите столицу страны " + country.CountryName;
            }

            return "Выберите столицу";
        }

        private string BuildImagePath(CountryInfo country, QuestionMode mode)
        {
            if (mode == QuestionMode.Flags)
            {
                return country.FlagPath;
            }

            if (mode == QuestionMode.Contours)
            {
                return country.ContourPath;
            }

            if (mode == QuestionMode.Landmarks)
            {
                return country.LandmarkPath;
            }

            return null;
        }
    }
}