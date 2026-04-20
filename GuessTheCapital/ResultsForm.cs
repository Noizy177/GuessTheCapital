using System;
using System.Windows.Forms;
using GuessTheCapital.Enums;
using GuessTheCapital.Models;

namespace GuessTheCapital
{
    public partial class ResultsForm : Form
    {
        private readonly GameResult _result;
        private readonly RecordEntry _record;

        public ResultsForm(GameResult result, RecordEntry record)
        {
            InitializeComponent();
            _result = result;
            _record = record;

            FillResults();
        }

        private void FillResults()
        {
            if (_result.GameType == GameType.Lives)
            {
                lblExtraInfo.Text = "Оставшиеся жизни: " + _result.RemainingLives;
            }
            else
            {
                lblExtraInfo.Text = "Затраченное время: " + _result.TimeSpentSeconds + " сек.";
            }

            lblCorrectAnswers.Text = "Правильных ответов: " + _result.CorrectAnswers;
            lblWrongAnswers.Text = "Неправильных ответов: " + _result.WrongAnswers;
            lblAccuracy.Text = "Точность правильных ответов: " + _result.Accuracy.ToString("0.00") + "%";

            if (_record.GameType == GameType.Lives)
            {
                lblRecord.Text = "Ваш рекорд: " +
                                 _record.BestCorrectAnswers + " правильных, " +
                                 _record.BestAccuracy.ToString("0.00") + "%";
            }
            else
            {
                lblRecord.Text = "Ваш рекорд: " +
                                 _record.BestCorrectAnswers + " правильных, " +
                                 _record.BestTimeSpentSeconds + " сек., " +
                                 _record.BestAccuracy.ToString("0.00") + "%";
            }

            if (_result.IsNewRecord)
            {
                lblRecord.Text = lblRecord.Text + " (новый!)";
                lblRecord.ForeColor = System.Drawing.Color.DarkGreen;
            }
            else
            {
                lblRecord.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}