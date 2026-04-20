using System;
using System.Collections.Generic;
using GuessTheCapital.Enums;
using GuessTheCapital.Interfaces;
using GuessTheCapital.Models;

namespace GuessTheCapital.Services
{
    public class RecordService
    {
        private readonly IRecordRepository _recordRepository;

        public RecordService(IRecordRepository recordRepository)
        {
            _recordRepository = recordRepository;
        }

        public RecordEntry ProcessResult(GameResult result)
        {
            List<RecordEntry> records = _recordRepository.LoadRecords();

            RecordEntry foundRecord = null;

            for (int i = 0; i < records.Count; i++)
            {
                if (records[i].Region == result.Region &&
                    records[i].QuestionMode == result.QuestionMode &&
                    records[i].GameType == result.GameType)
                {
                    foundRecord = records[i];
                    break;
                }
            }

            if (foundRecord == null)
            {
                RecordEntry newRecord = new RecordEntry();
                newRecord.Region = result.Region;
                newRecord.QuestionMode = result.QuestionMode;
                newRecord.GameType = result.GameType;
                newRecord.BestCorrectAnswers = result.CorrectAnswers;
                newRecord.BestAccuracy = result.Accuracy;
                newRecord.BestTimeSpentSeconds = result.TimeSpentSeconds;
                newRecord.RecordDate = DateTime.Now.ToString("dd.MM.yyyy");
                records.Add(newRecord);
                _recordRepository.SaveRecords(records);

                result.IsNewRecord = true;
                return newRecord;
            }

            bool isBetter = false;

            if (result.GameType == GameType.Lives)
            {
                if (result.CorrectAnswers > foundRecord.BestCorrectAnswers)
                {
                    isBetter = true;
                }
                else if (result.CorrectAnswers == foundRecord.BestCorrectAnswers)
                {
                    if (result.Accuracy > foundRecord.BestAccuracy)
                    {
                        isBetter = true;
                    }
                }
            }
            else
            {
                if (result.CorrectAnswers > foundRecord.BestCorrectAnswers)
                {
                    isBetter = true;
                }
                else if (result.CorrectAnswers == foundRecord.BestCorrectAnswers)
                {
                    if (result.TimeSpentSeconds < foundRecord.BestTimeSpentSeconds)
                    {
                        isBetter = true;
                    }
                    else if (result.TimeSpentSeconds == foundRecord.BestTimeSpentSeconds)
                    {
                        if (result.Accuracy > foundRecord.BestAccuracy)
                        {
                            isBetter = true;
                        }
                    }
                }
            }

            if (isBetter)
            {
                foundRecord.BestCorrectAnswers = result.CorrectAnswers;
                foundRecord.BestAccuracy = result.Accuracy;
                foundRecord.BestTimeSpentSeconds = result.TimeSpentSeconds;
                foundRecord.RecordDate = DateTime.Now.ToString("dd.MM.yyyy");

                _recordRepository.SaveRecords(records);
                result.IsNewRecord = true;
            }
            else
            {
                result.IsNewRecord = false;
            }

            return foundRecord;
        }

        public List<RecordEntry> GetAllRecords()
        {
            return _recordRepository.LoadRecords();
        }
    }
}