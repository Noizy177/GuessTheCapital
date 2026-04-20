using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using GuessTheCapital.Enums;
using GuessTheCapital.Interfaces;
using GuessTheCapital.Models;
using GuessTheCapital.Services;

namespace GuessTheCapital
{
    public partial class GameForm : Form
    {
        private readonly GameSettings _settings;
        private readonly List<Question> _questions;
        private readonly GameSession _session;

        private System.Windows.Forms.Timer _gameTimer;
        private bool _isTransitioning;

        public GameForm(GameSettings settings, List<Question> questions)
        {
            InitializeComponent();

            _settings = settings;
            _questions = questions;
            _isTransitioning = false;

            IGameMode gameMode;

            if (_settings.GameType == GameType.Lives)
            {
                gameMode = new LivesGameMode();
            }
            else
            {
                gameMode = new TimedGameMode();
            }

            _session = new GameSession(_questions, _settings, gameMode);

            FillFormFromSettings();
            ShowCurrentQuestion();
            SetupTimer();
        }

        private void FillFormFromSettings()
        {
            lblRegionText.Text = "Регион: " + GetRegionText(_settings.Region);
            lblModeText.Text = "Режим игры: " + GetQuestionModeText(_settings.QuestionMode);
            lblGameTypeText.Text = "Тип игры: " + GetGameTypeText(_settings.GameType);

            if (_settings.GameType == GameType.Lives)
            {
                UpdateLivesText();
            }
            else
            {
                lblStatusText.Text = _session.GetStatusText();
            }

            lblProgressText.Text = _session.GetProgressText();
        }

        private void SetupTimer()
        {
            _gameTimer = new System.Windows.Forms.Timer();
            _gameTimer.Interval = 1000;
            _gameTimer.Tick += GameTimer_Tick;

            if (_settings.GameType == GameType.Time)
            {
                _gameTimer.Start();
            }
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (_session.IsFinished)
            {
                _gameTimer.Stop();
                return;
            }

            _session.ElapsedTimeSeconds = _session.ElapsedTimeSeconds + 1;
            _session.RemainingTimeSeconds = _session.RemainingTimeSeconds - 1;

            if (_session.RemainingTimeSeconds < 0)
            {
                _session.RemainingTimeSeconds = 0;
            }

            lblStatusText.Text = _session.GetStatusText();

            if (_session.RemainingTimeSeconds <= 0)
            {
                FinishGame();
            }
        }

        private void ClearQuestionImage()
        {
            if (picQuestion.Image != null)
            {
                Image oldImage = picQuestion.Image;
                picQuestion.Image = null;
                oldImage.Dispose();
            }
        }

        private void LoadQuestionImage(string imagePath)
        {
            ClearQuestionImage();

            if (File.Exists(imagePath))
            {
                using (FileStream stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                {
                    picQuestion.Image = Image.FromStream(stream);
                }
            }
        }

        private void ShowCurrentQuestion()
        {
            Question currentQuestion = _session.GetCurrentQuestion();

            ConfigureQuestionArea(currentQuestion);

            btnAnswer1.Text = currentQuestion.AnswerOptions[0];
            btnAnswer2.Text = currentQuestion.AnswerOptions[1];
            btnAnswer3.Text = currentQuestion.AnswerOptions[2];
            btnAnswer4.Text = currentQuestion.AnswerOptions[3];

            ResetAnswerButtons();

            if (_settings.GameType == GameType.Lives)
            {
                UpdateLivesText();
            }
            else
            {
                lblStatusText.Text = _session.GetStatusText();
            }

            lblProgressText.Text = _session.GetProgressText();
        }

        private void ConfigureQuestionArea(Question currentQuestion)
        {
            if (_settings.QuestionMode == QuestionMode.Classic)
            {
                ClearQuestionImage();

                lblQuestionText.Visible = true;
                lblQuestionText.Text = currentQuestion.QuestionText;
                lblQuestionText.Font = new Font("Segoe UI", 20, FontStyle.Bold);
                lblQuestionText.Height = 0;
                lblQuestionText.Dock = DockStyle.Fill;
                lblQuestionText.TextAlign = ContentAlignment.MiddleCenter;

                picQuestion.Visible = false;
            }
            else
            {
                lblQuestionText.Visible = true;
                lblQuestionText.Text = currentQuestion.QuestionText;
                lblQuestionText.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                lblQuestionText.Height = 35;
                lblQuestionText.Dock = DockStyle.Top;
                lblQuestionText.TextAlign = ContentAlignment.MiddleCenter;

                picQuestion.Visible = true;
                picQuestion.Dock = DockStyle.Fill;
                picQuestion.SizeMode = PictureBoxSizeMode.Zoom;

                string imagePath = Path.Combine(AppContext.BaseDirectory, currentQuestion.ImagePath ?? "");

                if (File.Exists(imagePath))
                {
                    LoadQuestionImage(imagePath);
                }
                else
                {
                    ClearQuestionImage();
                }
            }
        }

        private void ResetAnswerButtons()
        {
            _isTransitioning = false;

            ResetSingleButton(btnAnswer1);
            ResetSingleButton(btnAnswer2);
            ResetSingleButton(btnAnswer3);
            ResetSingleButton(btnAnswer4);
        }

        private void ResetSingleButton(Button button)
        {
            button.BackColor = SystemColors.Control;
            button.Enabled = true;
        }

        private void DisableAllAnswerButtons()
        {
            btnAnswer1.Enabled = false;
            btnAnswer2.Enabled = false;
            btnAnswer3.Enabled = false;
            btnAnswer4.Enabled = false;
        }

        private void UpdateLivesText()
        {
            if (_session.RemainingLives == 3)
            {
                lblStatusText.Text = "Жизни: ❤❤❤";
            }
            else if (_session.RemainingLives == 2)
            {
                lblStatusText.Text = "Жизни: ❤❤♡";
            }
            else if (_session.RemainingLives == 1)
            {
                lblStatusText.Text = "Жизни: ❤♡♡";
            }
            else
            {
                lblStatusText.Text = "Жизни: ♡♡♡";
            }
        }

        private void HandleAnswer(Button clickedButton)
        {
            if (_session.IsFinished)
            {
                return;
            }

            if (_isTransitioning)
            {
                return;
            }

            if (!clickedButton.Enabled)
            {
                return;
            }

            string selectedAnswer = clickedButton.Text;
            bool isCorrect = _session.CheckAnswer(selectedAnswer);

            if (_settings.GameType == GameType.Lives)
            {
                UpdateLivesText();
            }
            else
            {
                lblStatusText.Text = _session.GetStatusText();
            }

            lblProgressText.Text = _session.GetProgressText();

            if (isCorrect)
            {
                _isTransitioning = true;
                clickedButton.BackColor = Color.LightGreen;
                DisableAllAnswerButtons();

                System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                delayTimer.Interval = 450;
                delayTimer.Tick += (s, e) =>
                {
                    delayTimer.Stop();
                    delayTimer.Dispose();

                    if (_session.IsFinished)
                    {
                        FinishGame();
                    }
                    else
                    {
                        ShowCurrentQuestion();
                    }
                };
                delayTimer.Start();
            }
            else
            {
                clickedButton.BackColor = Color.LightCoral;
                clickedButton.Enabled = false;

                if (_session.IsFinished)
                {
                    _isTransitioning = true;
                    DisableAllAnswerButtons();

                    System.Windows.Forms.Timer delayTimer = new System.Windows.Forms.Timer();
                    delayTimer.Interval = 1000;
                    delayTimer.Tick += (s, e) =>
                    {
                        delayTimer.Stop();
                        delayTimer.Dispose();
                        FinishGame();
                    };
                    delayTimer.Start();
                }
            }
        }

        private void FinishGame()
        {
            if (_gameTimer != null)
            {
                _gameTimer.Stop();
            }

            GameResult result = _session.BuildResult();

            string recordsPath = Path.Combine(AppContext.BaseDirectory, "Resources", "Data", "Records.json");
            JsonRecordRepository recordRepository = new JsonRecordRepository(recordsPath);
            RecordService recordService = new RecordService(recordRepository);

            RecordEntry record = recordService.ProcessResult(result);

            this.Hide();

            using (ResultsForm resultsForm = new ResultsForm(result, record))
            {
                resultsForm.ShowDialog(this);
            }

            this.Close();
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

        private void btnAbortSession_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Прогресс текущей сессии будет потерян. Прервать игру?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                if (_gameTimer != null)
                {
                    _gameTimer.Stop();
                }

                MessageBox.Show(
                    "Игра прервана",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
        }

        private void btnAnswer1_Click(object sender, EventArgs e)
        {
            HandleAnswer(btnAnswer1);
        }

        private void btnAnswer2_Click(object sender, EventArgs e)
        {
            HandleAnswer(btnAnswer2);
        }

        private void btnAnswer3_Click(object sender, EventArgs e)
        {
            HandleAnswer(btnAnswer3);
        }

        private void btnAnswer4_Click(object sender, EventArgs e)
        {
            HandleAnswer(btnAnswer4);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearQuestionImage();

            if (_gameTimer != null)
            {
                _gameTimer.Dispose();
            }

            base.OnFormClosed(e);
        }
    }
}