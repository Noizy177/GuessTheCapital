namespace GuessTheCapital
{
    partial class GameForm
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
            tlpMain = new TableLayoutPanel();
            tlpTopInfo = new TableLayoutPanel();
            lblRegionText = new Label();
            lblModeText = new Label();
            lblGameTypeText = new Label();
            tlpContent = new TableLayoutPanel();
            pnlStatusArea = new Panel();
            tlpStatus = new TableLayoutPanel();
            btnAbortSession = new Button();
            lblStatusText = new Label();
            lblProgressText = new Label();
            tlpLeftArea = new TableLayoutPanel();
            pnlQuestionArea = new Panel();
            picQuestion = new PictureBox();
            lblQuestionText = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnAnswer3 = new Button();
            btnAnswer2 = new Button();
            btnAnswer4 = new Button();
            btnAnswer1 = new Button();
            tlpMain.SuspendLayout();
            tlpTopInfo.SuspendLayout();
            tlpContent.SuspendLayout();
            pnlStatusArea.SuspendLayout();
            tlpStatus.SuspendLayout();
            tlpLeftArea.SuspendLayout();
            pnlQuestionArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQuestion).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 1;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpMain.Controls.Add(tlpTopInfo, 0, 0);
            tlpMain.Controls.Add(tlpContent, 0, 1);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 0);
            tlpMain.Name = "tlpMain";
            tlpMain.RowCount = 2;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpMain.Size = new Size(1264, 681);
            tlpMain.TabIndex = 9;
            // 
            // tlpTopInfo
            // 
            tlpTopInfo.ColumnCount = 3;
            tlpTopInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 21F));
            tlpTopInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpTopInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpTopInfo.Controls.Add(lblRegionText, 0, 0);
            tlpTopInfo.Controls.Add(lblModeText, 1, 0);
            tlpTopInfo.Controls.Add(lblGameTypeText, 2, 0);
            tlpTopInfo.Dock = DockStyle.Fill;
            tlpTopInfo.Location = new Point(3, 3);
            tlpTopInfo.Name = "tlpTopInfo";
            tlpTopInfo.RowCount = 1;
            tlpTopInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTopInfo.Size = new Size(1258, 44);
            tlpTopInfo.TabIndex = 0;
            // 
            // lblRegionText
            // 
            lblRegionText.Dock = DockStyle.Left;
            lblRegionText.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblRegionText.Location = new Point(10, 10);
            lblRegionText.Margin = new Padding(10, 10, 3, 10);
            lblRegionText.Name = "lblRegionText";
            lblRegionText.Size = new Size(246, 24);
            lblRegionText.TabIndex = 13;
            lblRegionText.Text = "Регион: ...";
            lblRegionText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblModeText
            // 
            lblModeText.Dock = DockStyle.Left;
            lblModeText.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblModeText.Location = new Point(267, 10);
            lblModeText.Margin = new Padding(3, 10, 3, 10);
            lblModeText.Name = "lblModeText";
            lblModeText.Size = new Size(421, 24);
            lblModeText.TabIndex = 14;
            lblModeText.Text = "Режим игры: ...";
            lblModeText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblGameTypeText
            // 
            lblGameTypeText.Dock = DockStyle.Left;
            lblGameTypeText.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblGameTypeText.Location = new Point(694, 10);
            lblGameTypeText.Margin = new Padding(3, 10, 3, 10);
            lblGameTypeText.Name = "lblGameTypeText";
            lblGameTypeText.Size = new Size(291, 24);
            lblGameTypeText.TabIndex = 15;
            lblGameTypeText.Text = "Тип игры: ...";
            lblGameTypeText.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpContent
            // 
            tlpContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tlpContent.ColumnCount = 2;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpContent.Controls.Add(pnlStatusArea, 1, 0);
            tlpContent.Controls.Add(tlpLeftArea, 0, 0);
            tlpContent.Location = new Point(3, 53);
            tlpContent.Name = "tlpContent";
            tlpContent.RowCount = 1;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContent.Size = new Size(1258, 625);
            tlpContent.TabIndex = 1;
            // 
            // pnlStatusArea
            // 
            pnlStatusArea.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlStatusArea.BackColor = SystemColors.Window;
            pnlStatusArea.BorderStyle = BorderStyle.FixedSingle;
            pnlStatusArea.Controls.Add(tlpStatus);
            pnlStatusArea.Location = new Point(983, 12);
            pnlStatusArea.Margin = new Padding(40, 12, 40, 35);
            pnlStatusArea.Name = "pnlStatusArea";
            pnlStatusArea.Size = new Size(235, 578);
            pnlStatusArea.TabIndex = 15;
            // 
            // tlpStatus
            // 
            tlpStatus.ColumnCount = 1;
            tlpStatus.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpStatus.Controls.Add(btnAbortSession, 0, 2);
            tlpStatus.Controls.Add(lblStatusText, 0, 0);
            tlpStatus.Controls.Add(lblProgressText, 0, 1);
            tlpStatus.Dock = DockStyle.Fill;
            tlpStatus.Location = new Point(0, 0);
            tlpStatus.Name = "tlpStatus";
            tlpStatus.RowCount = 3;
            tlpStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 13.1944447F));
            tlpStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 12.6736107F));
            tlpStatus.RowStyles.Add(new RowStyle(SizeType.Percent, 74.13194F));
            tlpStatus.Size = new Size(233, 576);
            tlpStatus.TabIndex = 0;
            // 
            // btnAbortSession
            // 
            btnAbortSession.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAbortSession.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAbortSession.Location = new Point(3, 513);
            btnAbortSession.Name = "btnAbortSession";
            btnAbortSession.Size = new Size(227, 60);
            btnAbortSession.TabIndex = 12;
            btnAbortSession.Text = "Прервать сессию";
            btnAbortSession.UseVisualStyleBackColor = true;
            btnAbortSession.Click += btnAbortSession_Click;
            // 
            // lblStatusText
            // 
            lblStatusText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatusText.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblStatusText.Location = new Point(3, 20);
            lblStatusText.Margin = new Padding(3, 20, 3, 20);
            lblStatusText.Name = "lblStatusText";
            lblStatusText.Size = new Size(227, 36);
            lblStatusText.TabIndex = 10;
            lblStatusText.Text = "Жизни/таймер: ...";
            lblStatusText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProgressText
            // 
            lblProgressText.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProgressText.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblProgressText.Location = new Point(3, 96);
            lblProgressText.Margin = new Padding(3, 20, 3, 20);
            lblProgressText.Name = "lblProgressText";
            lblProgressText.Size = new Size(227, 28);
            lblProgressText.TabIndex = 11;
            lblProgressText.Text = "Вопрос: ??/??";
            lblProgressText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpLeftArea
            // 
            tlpLeftArea.ColumnCount = 1;
            tlpLeftArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeftArea.Controls.Add(pnlQuestionArea, 0, 0);
            tlpLeftArea.Controls.Add(tableLayoutPanel1, 0, 1);
            tlpLeftArea.Dock = DockStyle.Fill;
            tlpLeftArea.Location = new Point(3, 3);
            tlpLeftArea.Name = "tlpLeftArea";
            tlpLeftArea.RowCount = 2;
            tlpLeftArea.RowStyles.Add(new RowStyle(SizeType.Percent, 68F));
            tlpLeftArea.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            tlpLeftArea.Size = new Size(937, 619);
            tlpLeftArea.TabIndex = 0;
            // 
            // pnlQuestionArea
            // 
            pnlQuestionArea.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlQuestionArea.BackColor = SystemColors.HighlightText;
            pnlQuestionArea.BorderStyle = BorderStyle.FixedSingle;
            pnlQuestionArea.Controls.Add(picQuestion);
            pnlQuestionArea.Controls.Add(lblQuestionText);
            pnlQuestionArea.Location = new Point(10, 10);
            pnlQuestionArea.Margin = new Padding(10);
            pnlQuestionArea.Name = "pnlQuestionArea";
            pnlQuestionArea.Size = new Size(917, 400);
            pnlQuestionArea.TabIndex = 14;
            // 
            // picQuestion
            // 
            picQuestion.BackColor = SystemColors.Menu;
            picQuestion.Dock = DockStyle.Fill;
            picQuestion.Location = new Point(0, 70);
            picQuestion.Name = "picQuestion";
            picQuestion.Size = new Size(915, 328);
            picQuestion.SizeMode = PictureBoxSizeMode.Zoom;
            picQuestion.TabIndex = 1;
            picQuestion.TabStop = false;
            // 
            // lblQuestionText
            // 
            lblQuestionText.BorderStyle = BorderStyle.FixedSingle;
            lblQuestionText.Dock = DockStyle.Top;
            lblQuestionText.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            lblQuestionText.Location = new Point(0, 0);
            lblQuestionText.Name = "lblQuestionText";
            lblQuestionText.Size = new Size(915, 70);
            lblQuestionText.TabIndex = 0;
            lblQuestionText.Text = "Задание";
            lblQuestionText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btnAnswer3, 1, 0);
            tableLayoutPanel1.Controls.Add(btnAnswer2, 0, 1);
            tableLayoutPanel1.Controls.Add(btnAnswer4, 1, 1);
            tableLayoutPanel1.Controls.Add(btnAnswer1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(3, 423);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(10);
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(931, 193);
            tableLayoutPanel1.TabIndex = 15;
            // 
            // btnAnswer3
            // 
            btnAnswer3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAnswer3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAnswer3.Location = new Point(515, 30);
            btnAnswer3.Margin = new Padding(50, 20, 50, 20);
            btnAnswer3.Name = "btnAnswer3";
            btnAnswer3.Size = new Size(356, 46);
            btnAnswer3.TabIndex = 21;
            btnAnswer3.Text = "Ответ 3";
            btnAnswer3.UseVisualStyleBackColor = true;
            btnAnswer3.Click += btnAnswer3_Click;
            // 
            // btnAnswer2
            // 
            btnAnswer2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAnswer2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAnswer2.Location = new Point(60, 116);
            btnAnswer2.Margin = new Padding(50, 20, 50, 20);
            btnAnswer2.Name = "btnAnswer2";
            btnAnswer2.Size = new Size(355, 47);
            btnAnswer2.TabIndex = 20;
            btnAnswer2.Text = "Ответ 2";
            btnAnswer2.UseVisualStyleBackColor = true;
            btnAnswer2.Click += btnAnswer2_Click;
            // 
            // btnAnswer4
            // 
            btnAnswer4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAnswer4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAnswer4.Location = new Point(515, 116);
            btnAnswer4.Margin = new Padding(50, 20, 50, 20);
            btnAnswer4.Name = "btnAnswer4";
            btnAnswer4.Size = new Size(356, 47);
            btnAnswer4.TabIndex = 22;
            btnAnswer4.Text = "Ответ 4";
            btnAnswer4.UseVisualStyleBackColor = true;
            btnAnswer4.Click += btnAnswer4_Click;
            // 
            // btnAnswer1
            // 
            btnAnswer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnAnswer1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnAnswer1.Location = new Point(60, 30);
            btnAnswer1.Margin = new Padding(50, 20, 50, 20);
            btnAnswer1.Name = "btnAnswer1";
            btnAnswer1.Size = new Size(355, 46);
            btnAnswer1.TabIndex = 19;
            btnAnswer1.Text = "Ответ 1";
            btnAnswer1.UseVisualStyleBackColor = true;
            btnAnswer1.Click += btnAnswer1_Click;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1264, 681);
            Controls.Add(tlpMain);
            MinimumSize = new Size(1100, 650);
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Игровая сессия";
            WindowState = FormWindowState.Maximized;
            tlpMain.ResumeLayout(false);
            tlpTopInfo.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            pnlStatusArea.ResumeLayout(false);
            tlpStatus.ResumeLayout(false);
            tlpLeftArea.ResumeLayout(false);
            pnlQuestionArea.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picQuestion).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label lblStatusValue;
        private TableLayoutPanel tlpMain;
        private TableLayoutPanel tlpTopInfo;
        private Label lblRegionText;
        private Label lblModeText;
        private Label lblGameTypeText;
        private TableLayoutPanel tlpContent;
        private TableLayoutPanel tlpLeftArea;
        private Panel pnlQuestionArea;
        private PictureBox picQuestion;
        private Label lblQuestionText;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnAnswer4;
        private Button btnAnswer3;
        private Button btnAnswer2;
        private Button btnAnswer1;
        private Panel pnlStatusArea;
        private TableLayoutPanel tlpStatus;
        private Button btnAbortSession;
        private Label lblProgressText;
        private Label lblStatusText;
    }
}