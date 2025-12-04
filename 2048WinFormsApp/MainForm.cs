using _2048ClassLibrery;
using System.ComponentModel;
using System.Drawing;

namespace _2048WinFormsApp
{
    public partial class MainForm : Form
    {
        public int mapSize;
        private Label[,] labelsMap;
        private static Random random = new Random();
        private int score = 0;
        private User user;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UserName { get; set; }
        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            user = new User(UserName);
            initMap();
            GenerateNumber();
            ShowScore();
        }

        private void ShowScore()
        {
            scoreLabel.Text = score.ToString();
        }

        private void initMap()
        {
            labelsMap = new Label[mapSize, mapSize];

            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    var newLabel = CreateLabel(i, j);
                    Controls.Add(newLabel);
                    labelsMap[i, j] = newLabel;
                }
            }
        }
        private void GenerateNumber()
        {
            while (true) // подумать как избавиться от бесконечного цикла, т.к. может не повести и будет большое кол-во итераций
            {
                var endGame = AllLabelsFull();
                var randomNumberLabel = random.Next(mapSize * mapSize);
                var indexRow = randomNumberLabel / mapSize;
                var indexColumn = randomNumberLabel % mapSize;
                if (labelsMap[indexRow, indexColumn].Text == string.Empty)
                {
                    if (random.NextDouble() < 0.75)
                    {
                        labelsMap[indexRow, indexColumn].Text = "2";
                    }
                    else
                    {
                        labelsMap[indexRow, indexColumn].Text = "4";
                    }
                    labelsMap[indexRow, indexColumn].BackColor = GetColorByValue(labelsMap[indexRow, indexColumn].Text);
                    break;
                }
                if (endGame)
                {
                    user.Score = score.ToString();
                    UserStorage.Save(user);
                    DialogResult result = MessageBox.Show("У вас закончились ходы.Вы хотите перезапустить игру?", "Вы проиграли", MessageBoxButtons.YesNo);

                    if (result == DialogResult.Yes)
                    {
                        Application.Restart();
                    }
                    else
                    {
                        Application.Exit();
                    }
                    break;
                }
            }
        }

        private Label CreateLabel(int indexRow, int indexColumn)
        {
            var label = new Label();
            label.BackColor = SystemColors.ButtonShadow;
            label.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label.Size = new Size(70, 70);
            label.TextAlign = ContentAlignment.MiddleCenter;
            int x = 10 + indexColumn * 76;
            int y = 70 + indexRow * 76;
            label.Location = new Point(x, y);
            return label;
        }
        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Right)
            {
                for (int i = 0; i < mapSize; i++)
                {
                    for (int j = mapSize - 1; j >= 0; j--)
                    {
                        if (labelsMap[i, j].Text != string.Empty)
                        {
                            for (int k = j - 1; k >= 0; k--)
                            {
                                if (labelsMap[i, k].Text != string.Empty)
                                {
                                    if (labelsMap[i, j].Text == labelsMap[i, k].Text)
                                    {
                                        var number = int.Parse(labelsMap[i, j].Text);
                                        score += number * 2;
                                        labelsMap[i, j].Text = (number * 2).ToString();
                                        labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                        labelsMap[i, k].Text = string.Empty;
                                        labelsMap[i, k].BackColor = GetColorByValue(labelsMap[i, k].Text);
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
                for (int i = 0; i < mapSize; i++)
                {
                    for (int j = mapSize - 1; j >= 0; j--)
                    {
                        if (labelsMap[i, j].Text == string.Empty)
                        {
                            for (int k = j - 1; k >= 0; k--)
                            {
                                if (labelsMap[i, k].Text != string.Empty)
                                {
                                    labelsMap[i, j].Text = labelsMap[i, k].Text;
                                    labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                    labelsMap[i, k].Text = string.Empty;
                                    labelsMap[i, k].BackColor = GetColorByValue(labelsMap[i, k].Text);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            if (e.KeyCode == Keys.Left)
            {
                for (int i = 0; i < mapSize; i++)
                {
                    for (int j = 0; j < mapSize; j++)
                    {
                        if (labelsMap[i, j].Text != string.Empty)
                        {
                            for (int k = j + 1; k < mapSize; k++)
                            {
                                if (labelsMap[i, k].Text != string.Empty)
                                {
                                    if (labelsMap[i, j].Text == labelsMap[i, k].Text)
                                    {
                                        var number = int.Parse(labelsMap[i, j].Text);
                                        score += number * 2;
                                        labelsMap[i, j].Text = (number * 2).ToString();
                                        labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                        labelsMap[i, k].Text = string.Empty;
                                        labelsMap[i, k].BackColor = GetColorByValue(labelsMap[i, k].Text);
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
                for (int i = 0; i < mapSize; i++)
                {
                    for (int j = 0; j < mapSize; j++)
                    {
                        if (labelsMap[i, j].Text == string.Empty)
                        {
                            for (int k = j + 1; k < mapSize; k++)
                            {
                                if (labelsMap[i, k].Text != string.Empty)
                                {
                                    labelsMap[i, j].Text = labelsMap[i, k].Text;
                                    labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                    labelsMap[i, k].Text = string.Empty;
                                    labelsMap[i, k].BackColor = GetColorByValue(labelsMap[i, k].Text);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            if (e.KeyCode == Keys.Up)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    for (int i = 0; i < mapSize; i++)
                    {
                        if (labelsMap[i, j].Text != string.Empty)
                        {
                            for (int k = i + 1; k < mapSize; k++)
                            {
                                if (labelsMap[k, j].Text != string.Empty)
                                {
                                    if (labelsMap[i, j].Text == labelsMap[k, j].Text)
                                    {
                                        var number = int.Parse(labelsMap[i, j].Text);
                                        score += number * 2;
                                        labelsMap[i, j].Text = (number * 2).ToString();
                                        labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                        labelsMap[k, j].Text = string.Empty;
                                        labelsMap[k, j].BackColor = GetColorByValue(labelsMap[k, j].Text);
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
                for (int j = 0; j < mapSize; j++)
                {
                    for (int i = 0; i < mapSize; i++)
                    {
                        if (labelsMap[i, j].Text == string.Empty)
                        {
                            for (int k = i + 1; k < mapSize; k++)
                            {
                                if (labelsMap[k, j].Text != string.Empty)
                                {
                                    labelsMap[i, j].Text = labelsMap[k, j].Text;
                                    labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                    labelsMap[k, j].Text = string.Empty;
                                    labelsMap[k, j].BackColor = GetColorByValue(labelsMap[k, j].Text);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            if (e.KeyCode == Keys.Down)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    for (int i = mapSize - 1; i >= 0; i--)
                    {
                        if (labelsMap[i, j].Text != string.Empty)
                        {
                            for (int k = i - 1; k >= 0; k--)
                            {
                                if (labelsMap[k, j].Text != string.Empty)
                                {
                                    if (labelsMap[i, j].Text == labelsMap[k, j].Text)
                                    {
                                        var number = int.Parse(labelsMap[i, j].Text);
                                        score += number * 2;
                                        labelsMap[i, j].Text = (number * 2).ToString();
                                        labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                        labelsMap[k, j].Text = string.Empty;
                                        labelsMap[k, j].BackColor = GetColorByValue(labelsMap[k, j].Text);
                                    }
                                    break;
                                }
                            }
                        }
                    }
                }
                for (int j = 0; j < mapSize; j++)
                {
                    for (int i = mapSize - 1; i >= 0; i--)
                    {
                        if (labelsMap[i, j].Text == string.Empty)
                        {
                            for (int k = i - 1; k >= 0; k--)
                            {
                                if (labelsMap[k, j].Text != string.Empty)
                                {
                                    labelsMap[i, j].Text = labelsMap[k, j].Text;
                                    labelsMap[i, j].BackColor = GetColorByValue(labelsMap[i, j].Text);
                                    labelsMap[k, j].Text = string.Empty;
                                    labelsMap[k, j].BackColor = GetColorByValue(labelsMap[k, j].Text);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            GenerateNumber();
            ShowScore();
        }

        private void правилаИгрыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var rulesScreen = new RulesForm();
            rulesScreen.ShowDialog();
        }
        private void рестартИгрыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private bool AllLabelsFull()
        {
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0;  j < mapSize; j++)
                {
                    if (string.IsNullOrEmpty(labelsMap[i, j].Text))
                        return false;
                }
            }
            return true;
        }
        private bool FinalScore()
        {
            for (int i = 0; i < mapSize; i++)
            {
                for (int j = 0; j < mapSize; j++)
                {
                    if (int.Parse(labelsMap[i, j].Text) == 2048)
                        return true;
                }
            }
            return false;
        }

        private Color GetColorByValue(string value)
        {
            switch (value)
            {
                case "2": return Color.LightYellow;
                case "4": return Color.LightGoldenrodYellow;
                case "8": return Color.Orange;
                case "16": return Color.DarkOrange;
                case "32": return Color.OrangeRed;
                case "64": return Color.Red;
                case "128": return Color.Purple;
                case "256": return Color.BlueViolet;
                case "512": return Color.DeepSkyBlue;
                case "1024": return Color.Gold;
                case "2048": return Color.GreenYellow;
                default: return SystemColors.ButtonShadow; // для пустых или других значений
            }
        }
    }
}
