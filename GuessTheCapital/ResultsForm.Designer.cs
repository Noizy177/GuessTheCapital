namespace GuessTheCapital
{
    partial class ResultsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblExtraInfo = new Label();
            lblCorrectAnswers = new Label();
            lblWrongAnswers = new Label();
            lblAccuracy = new Label();
            lblRecord = new Label();
            btnBackToMenu = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(90, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Игра завершена";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblExtraInfo
            // 
            lblExtraInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblExtraInfo.Location = new Point(25, 120);
            lblExtraInfo.Name = "lblExtraInfo";
            lblExtraInfo.Size = new Size(500, 35);
            lblExtraInfo.TabIndex = 1;
            lblExtraInfo.Text = "Затрачено времени/Оставшиеся жизни: ??";
            // 
            // lblCorrectAnswers
            // 
            lblCorrectAnswers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblCorrectAnswers.Location = new Point(25, 190);
            lblCorrectAnswers.Name = "lblCorrectAnswers";
            lblCorrectAnswers.Size = new Size(420, 35);
            lblCorrectAnswers.TabIndex = 2;
            lblCorrectAnswers.Text = "Правильных ответов: ??";
            // 
            // lblWrongAnswers
            // 
            lblWrongAnswers.AutoSize = true;
            lblWrongAnswers.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblWrongAnswers.Location = new Point(25, 260);
            lblWrongAnswers.Name = "lblWrongAnswers";
            lblWrongAnswers.Size = new Size(178, 21);
            lblWrongAnswers.TabIndex = 3;
            lblWrongAnswers.Text = "Ответы с ошибкой: ??";
            // 
            // lblAccuracy
            // 
            lblAccuracy.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblAccuracy.Location = new Point(25, 330);
            lblAccuracy.Name = "lblAccuracy";
            lblAccuracy.Size = new Size(460, 35);
            lblAccuracy.TabIndex = 4;
            lblAccuracy.Text = "Точность правильных ответов: ??%";
            // 
            // lblRecord
            // 
            lblRecord.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRecord.Location = new Point(25, 400);
            lblRecord.Name = "lblRecord";
            lblRecord.Size = new Size(460, 35);
            lblRecord.TabIndex = 5;
            lblRecord.Text = "Ваш рекорд: ...";
            // 
            // btnBackToMenu
            // 
            btnBackToMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBackToMenu.Location = new Point(140, 500);
            btnBackToMenu.Name = "btnBackToMenu";
            btnBackToMenu.Size = new Size(300, 70);
            btnBackToMenu.TabIndex = 6;
            btnBackToMenu.Text = "Вернуться в главное меню";
            btnBackToMenu.UseVisualStyleBackColor = true;
            btnBackToMenu.Click += btnBackToMenu_Click;
            // 
            // ResultsForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(564, 591);
            Controls.Add(btnBackToMenu);
            Controls.Add(lblRecord);
            Controls.Add(lblAccuracy);
            Controls.Add(lblWrongAnswers);
            Controls.Add(lblCorrectAnswers);
            Controls.Add(lblExtraInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ResultsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Результаты";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblExtraInfo;
        private Label lblCorrectAnswers;
        private Label lblWrongAnswers;
        private Label lblAccuracy;
        private Label lblRecord;
        private Button btnBackToMenu;
    }
}