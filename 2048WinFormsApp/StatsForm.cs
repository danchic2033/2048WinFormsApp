using _2048ClassLibrery;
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
    public partial class StatsForm : Form
    {
        public StatsForm()
        {
            InitializeComponent();
        }

        private void restartGameButton_Click(object sender, EventArgs e)
        {
            var newGameForm = new MainForm();
            newGameForm.ShowDialog();
            this.Close();
        }

        private void closeGameButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {
            statsDataGridView.Rows.Clear();
            var resultsUsers = UserStorage.GetAll();
            foreach (var user in resultsUsers)
            {
                statsDataGridView.Rows.Add(user.Name, user.Score);
            }
        }
    }
}
