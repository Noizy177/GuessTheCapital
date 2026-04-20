using System.Collections.Generic;
using GuessTheCapital.Models;

namespace GuessTheCapital.Interfaces
{
    public interface IRecordRepository
    {
        List<RecordEntry> LoadRecords();
        void SaveRecords(List<RecordEntry> records);
    }
}