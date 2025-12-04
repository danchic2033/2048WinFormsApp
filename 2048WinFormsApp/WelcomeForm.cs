using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2048WinFormsApp
{
    public partial class WelcomeForm : Form
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void startGameButton_Click(object sender, EventArgs e)
        {
            if (nameTextBox.Text != string.Empty)
            {
                var gameForm = new MainForm();
                gameForm.UserName = nameTextBox.Text;
                gameForm.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Введите имя! Это важно!");
            }
        }

        private void rulesButton_Click(object sender, EventArgs e)
        {
            var rulesForm = new RulesForm();
            rulesForm.ShowDialog();
            this.Close();
        }

        private void resultsButton_Click(object sender, EventArgs e)
        {
            var statsForm = new StatsForm();
            statsForm.ShowDialog();
            this.Close();
        }
    }
}
