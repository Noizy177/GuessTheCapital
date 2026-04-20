using System.Collections.Generic;
using GuessTheCapital.Interfaces;
using GuessTheCapital.Models;
using GuessTheCapital.Enums;

namespace GuessTheCapital.Services
{
    public class GameSession
    {
        public List<Question> Questions { get; private set; }
        public GameSettings Settings { get; private set; }
        public IGameMode GameMode { get; private set; }

        public int CurrentQuestionIndex { get; private set; }
        public int CorrectAnswers { get; private set; }
        public int WrongAnswers { get; private set; }
        public int TotalClicks { get; private set; }

        public int RemainingLives { get; set; }
        public int RemainingTimeSeconds { get; set; }
        public int ElapsedTimeSeconds { get; set; }

        public bool IsFinished { get; private set; }

        public GameSession(List<Question> questions, GameSettings settings, IGameMode gameMode)
        {
            Questions = questions;
            Settings = settings;
            GameMode = gameMode;

            CurrentQuestionIndex = 0;
            CorrectAnswers = 0;
            WrongAnswers = 0;
            TotalClicks = 0;
            ElapsedTimeSeconds = 0;
            IsFinished = false;

            GameMode.Initialize(this);
        }

        public Question GetCurrentQuestion()
        {
            return Questions[CurrentQuestionIndex];
        }

        public bool CheckAnswer(string selectedAnswer)
        {
            if (IsFinished)
            {
                return false;
            }

            TotalClicks = TotalClicks + 1;

            Question currentQuestion = GetCurrentQuestion();

            bool isCorrect = selectedAnswer == currentQuestion.CorrectAnswer;

            if (isCorrect)
            {
                CorrectAnswers = CorrectAnswers + 1;

                if (CurrentQuestionIndex < Questions.Count - 1)
                {
                    CurrentQuestionIndex = CurrentQuestionIndex + 1;
                }
                else
                {
                    IsFinished = true;
                }
            }
            else
            {
                WrongAnswers = WrongAnswers + 1;
                GameMode.ApplyWrongAnswer(this);

                if (GameMode.IsGameOver(this))
                {
                    IsFinished = true;
                }
            }

            return isCorrect;
        }

        public string GetProgressText()
        {
            int shownQuestionNumber = CurrentQuestionIndex + 1;

            if (shownQuestionNumber > Questions.Count)
            {
                shownQuestionNumber = Questions.Count;
            }

            return "Вопрос: " + shownQuestionNumber + "/" + Questions.Count;
        }

        public string GetStatusText()
        {
            return GameMode.GetStatusText(this);
        }

        public GameResult BuildResult()
        {
            GameResult result = new GameResult();

            result.Region = Settings.Region;
            result.QuestionMode = Settings.QuestionMode;
            result.GameType = Settings.GameType;

            result.CorrectAnswers = CorrectAnswers;
            result.WrongAnswers = WrongAnswers;
            result.TotalClicks = TotalClicks;

            if (TotalClicks > 0)
            {
                result.Accuracy = (double)CorrectAnswers / TotalClicks * 100.0;
            }
            else
            {
                result.Accuracy = 0;
            }

            result.RemainingLives = RemainingLives;

            if (Settings.GameType == GameType.Time)
            {
                result.TimeSpentSeconds = ElapsedTimeSeconds;
            }
            else
            {
                result.TimeSpentSeconds = 0;
            }

            return result;
        }
    }
}