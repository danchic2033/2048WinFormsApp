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
            if (int.Parse(mapSizeTextBox.Text) == 1)
            {
                MessageBox.Show("Введите одно число, больше 1");
                return;
            }
            try
            {
                int number = int.Parse(mapSizeTextBox.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Введите одно число, больше 1");
            }
            if (nameTextBox.Text != string.Empty && mapSizeTextBox.Text != string.Empty)
            {
                var gameForm = new MainForm();
                gameForm.UserName = nameTextBox.Text;
                gameForm.mapSize = int.Parse(mapSizeTextBox.Text);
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
