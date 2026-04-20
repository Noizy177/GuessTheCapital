using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using GuessTheCapital.Enums;
using GuessTheCapital.Models;
using GuessTheCapital.Services;

namespace GuessTheCapital
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            FillComboBoxes();
        }

        private void FillComboBoxes()
        {
            cmbRegion.Items.Clear();
            cmbRegion.Items.Add("Европа");
            cmbRegion.Items.Add("Азия");
            cmbRegion.Items.Add("Африка");
            cmbRegion.Items.Add("Америка");
            cmbRegion.Items.Add("Весь мир");

            cmbQuestionMode.Items.Clear();
            cmbQuestionMode.Items.Add("Классический");
            cmbQuestionMode.Items.Add("По флагу");
            cmbQuestionMode.Items.Add("По границам");
            cmbQuestionMode.Items.Add("По достопримечательности");

            cmbGameType.Items.Clear();
            cmbGameType.Items.Add("На жизни");
            cmbGameType.Items.Add("На время");

            cmbRegion.SelectedIndex = 0;
            cmbQuestionMode.SelectedIndex = 0;
            cmbGameType.SelectedIndex = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            string countriesPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Data", "Countries.json");
            CountryRepository countryRepository = new CountryRepository(countriesPath);

            List<CountryInfo> countries = countryRepository.LoadCountries();

            if (countries.Count == 0)
            {
                MessageBox.Show(
                    "Файл Countries.json не найден или не содержит данных.",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            GameSettings settings = new GameSettings();
            settings.Region = ParseRegion(cmbRegion.SelectedItem?.ToString());
            settings.QuestionMode = ParseQuestionMode(cmbQuestionMode.SelectedItem?.ToString());
            settings.GameType = ParseGameType(cmbGameType.SelectedItem?.ToString());
            settings.QuestionCount = 10;

            try
            {
                QuestionFactory questionFactory = new QuestionFactory();
                List<Question> questions = questionFactory.CreateQuestions(countries, settings);

                GameForm gameForm = new GameForm(settings, questions);
                gameForm.FormClosed += GameForm_FormClosed;
                gameForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private RegionType ParseRegion(string regionText)
        {
            if (regionText == "Европа")
                return RegionType.Europe;

            if (regionText == "Азия")
                return RegionType.Asia;

            if (regionText == "Африка")
                return RegionType.Africa;

            if (regionText == "Америка")
                return RegionType.America;

            if (regionText == "Весь мир")
                return RegionType.World;

            return RegionType.Europe;
        }

        private QuestionMode ParseQuestionMode(string modeText)
        {
            if (modeText == "Классический")
                return QuestionMode.Classic;

            if (modeText == "По флагу")
                return QuestionMode.Flags;

            if (modeText == "По границам")
                return QuestionMode.Contours;

            if (modeText == "По достопримечательности")
                return QuestionMode.Landmarks;

            return QuestionMode.Classic;
        }

        private GameType ParseGameType(string gameTypeText)
        {
            if (gameTypeText == "На жизни")
                return GameType.Lives;

            if (gameTypeText == "На время")
                return GameType.Time;

            return GameType.Lives;
        }

        private void GameForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }
    }
}
