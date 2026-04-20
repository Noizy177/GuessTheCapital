namespace GuessTheCapital
{
    partial class SettingsForm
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
            lblDescription = new Label();
            lblRegion = new Label();
            lblQuestionMode = new Label();
            lblGameType = new Label();
            cmbRegion = new ComboBox();
            cmbQuestionMode = new ComboBox();
            cmbGameType = new ComboBox();
            btnBack = new Button();
            btnStartGame = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblTitle.Location = new Point(210, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Настройка игры";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDescription
            // 
            lblDescription.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblDescription.Location = new Point(72, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(676, 60);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Пожалуйста, выберите из выпадающих списков: регион, режим игры, тип игры.";
            lblDescription.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRegion
            // 
            lblRegion.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRegion.Location = new Point(50, 160);
            lblRegion.Name = "lblRegion";
            lblRegion.Size = new Size(180, 40);
            lblRegion.TabIndex = 2;
            lblRegion.Text = "Регион";
            lblRegion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblQuestionMode
            // 
            lblQuestionMode.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblQuestionMode.Location = new Point(320, 160);
            lblQuestionMode.Name = "lblQuestionMode";
            lblQuestionMode.Size = new Size(180, 40);
            lblQuestionMode.TabIndex = 3;
            lblQuestionMode.Text = "Режим игры";
            lblQuestionMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblGameType
            // 
            lblGameType.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGameType.Location = new Point(590, 160);
            lblGameType.Name = "lblGameType";
            lblGameType.Size = new Size(180, 40);
            lblGameType.TabIndex = 4;
            lblGameType.Text = "Тип игры";
            lblGameType.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cmbRegion
            // 
            cmbRegion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRegion.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbRegion.FormattingEnabled = true;
            cmbRegion.Location = new Point(50, 220);
            cmbRegion.Name = "cmbRegion";
            cmbRegion.Size = new Size(180, 28);
            cmbRegion.TabIndex = 5;
            // 
            // cmbQuestionMode
            // 
            cmbQuestionMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbQuestionMode.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbQuestionMode.FormattingEnabled = true;
            cmbQuestionMode.Location = new Point(293, 220);
            cmbQuestionMode.Name = "cmbQuestionMode";
            cmbQuestionMode.Size = new Size(229, 28);
            cmbQuestionMode.TabIndex = 6;
            // 
            // cmbGameType
            // 
            cmbGameType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGameType.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            cmbGameType.FormattingEnabled = true;
            cmbGameType.Location = new Point(590, 220);
            cmbGameType.Name = "cmbGameType";
            cmbGameType.Size = new Size(180, 28);
            cmbGameType.TabIndex = 7;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.None;
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnBack.Location = new Point(60, 360);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(240, 55);
            btnBack.TabIndex = 8;
            btnBack.Text = "Вернуться в главное меню";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnStartGame
            // 
            btnStartGame.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnStartGame.Location = new Point(520, 360);
            btnStartGame.Name = "btnStartGame";
            btnStartGame.Size = new Size(240, 55);
            btnStartGame.TabIndex = 9;
            btnStartGame.Text = "Начать игру";
            btnStartGame.UseVisualStyleBackColor = true;
            btnStartGame.Click += btnStartGame_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(804, 461);
            Controls.Add(btnStartGame);
            Controls.Add(btnBack);
            Controls.Add(cmbGameType);
            Controls.Add(cmbQuestionMode);
            Controls.Add(cmbRegion);
            Controls.Add(lblGameType);
            Controls.Add(lblQuestionMode);
            Controls.Add(lblRegion);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Настройка игры";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblDescription;
        private Label lblRegion;
        internal Label lblQuestionMode;
        private Label lblGameType;
        private ComboBox cmbRegion;
        private ComboBox cmbQuestionMode;
        private ComboBox cmbGameType;
        private Button btnBack;
        private Button btnStartGame;
    }
}