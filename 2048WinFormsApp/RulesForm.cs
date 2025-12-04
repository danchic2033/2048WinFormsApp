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
    public partial class RulesForm : Form
    {
        public RulesForm()
        {
            InitializeComponent();
        }

        private void RulesForm_Load(object sender, EventArgs e)
        {
            rulesListBox.Items.Clear();
            var rules = Rules.GetRulesList();
            foreach (var rule in rules)
            {
                rulesListBox.Items.Add(rule);
            }
        }

        private void closeRulesButton_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
