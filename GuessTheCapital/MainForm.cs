using System;
using System.Windows.Forms;

namespace GuessTheCapital
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm();
            settingsForm.FormClosed += ChildForm_FormClosed;
            settingsForm.Show();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            RecordsForm recordsForm = new RecordsForm();
            recordsForm.FormClosed += ChildForm_FormClosed;
            recordsForm.Show();
            this.Hide();
        }

        private void ChildForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}