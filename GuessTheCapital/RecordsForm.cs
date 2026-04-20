using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GuessTheCapital.Enums;
using GuessTheCapital.Models;
using GuessTheCapital.Services;

namespace GuessTheCapital
{
    public partial class RecordsForm : Form
    {
        public RecordsForm()
        {
            InitializeComponent();
            LoadRealRecords();
        }

        private void LoadRealRecords()
        {
            pnlRecordsContainer.Controls.Clear();

            string recordsPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Data", "Records.json");
            JsonRecordRepository recordRepository = new JsonRecordRepository(recordsPath);
            RecordService recordService = new RecordService(recordRepository);

            List<RecordEntry> records = recordService.GetAllRecords();

            if (records.Count == 0)
            {
                Label emptyLabel = new Label();
                emptyLabel.Text = "Рекордов пока нет.";
                emptyLabel.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                emptyLabel.AutoSize = true;
                emptyLabel.Location = new Point(20, 20);

                pnlRecordsContainer.Controls.Add(emptyLabel);
                return;
            }

            int top = 0;

            for (int i = 0; i < records.Count; i++)
            {
                Panel recordPanel = CreateRecordPanel(records[i], top);
                pnlRecordsContainer.Controls.Add(recordPanel);
                top = top + 120;
            }
        }

        private Panel CreateRecordPanel(RecordEntry record, int top)
        {
            Panel panel = new Panel();
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Location = new Point(0, top);
            panel.Size = new Size(895, 120);

            Label lblRegion = new Label();
            lblRegion.Text = "Регион: " + GetRegionText(record.Region);
            lblRegion.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblRegion.AutoSize = true;
            lblRegion.Location = new Point(15, 15);

            Label lblMode = new Label();
            lblMode.Text = "Режим игры: " + GetQuestionModeText(record.QuestionMode);
            lblMode.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblMode.AutoSize = true;
            lblMode.Location = new Point(240, 15);

            Label lblGameType = new Label();
            lblGameType.Text = "Тип игры: " + GetGameTypeText(record.GameType);
            lblGameType.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblGameType.AutoSize = true;
            lblGameType.Location = new Point(600, 15);

            Label lblRecord = new Label();
            lblRecord.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblRecord.AutoSize = true;
            lblRecord.Location = new Point(15, 55);
            lblRecord.MaximumSize = new Size(470, 0);

            if (record.GameType == GameType.Lives)
            {
                lblRecord.Text = "Рекорд: " +
                                 record.BestCorrectAnswers + " правильных, " +
                                 record.BestAccuracy.ToString("0.00") + "%";
            }
            else
            {
                lblRecord.Text = "Рекорд: " +
                                 record.BestCorrectAnswers + " правильных, " +
                                 record.BestTimeSpentSeconds + " сек., " +
                                 record.BestAccuracy.ToString("0.00") + "%";
            }

            Label lblDate = new Label();
            lblDate.Text = "Дата: " + record.RecordDate;
            lblDate.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblDate.AutoSize = true;
            lblDate.Location = new Point(600, 55);

            panel.Controls.Add(lblRegion);
            panel.Controls.Add(lblMode);
            panel.Controls.Add(lblGameType);
            panel.Controls.Add(lblRecord);
            panel.Controls.Add(lblDate);

            return panel;
        }

        private string GetRegionText(RegionType region)
        {
            if (region == RegionType.Europe)
                return "Европа";

            if (region == RegionType.Asia)
                return "Азия";

            if (region == RegionType.Africa)
                return "Африка";

            if (region == RegionType.America)
                return "Америка";

            if (region == RegionType.World)
                return "Весь мир";

            return "";
        }

        private string GetQuestionModeText(QuestionMode mode)
        {
            if (mode == QuestionMode.Classic)
                return "Классический";

            if (mode == QuestionMode.Flags)
                return "По флагу";

            if (mode == QuestionMode.Contours)
                return "По границам";

            if (mode == QuestionMode.Landmarks)
                return "По достопримечательности";

            return "";
        }

        private string GetGameTypeText(GameType gameType)
        {
            if (gameType == GameType.Lives)
                return "На жизни";

            if (gameType == GameType.Time)
                return "На время";

            return "";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}