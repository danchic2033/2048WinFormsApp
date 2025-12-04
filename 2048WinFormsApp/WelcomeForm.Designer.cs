namespace _2048WinFormsApp
{
    partial class WelcomeForm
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
            nameLabel = new Label();
            nameTextBox = new TextBox();
            startGameButton = new Button();
            rulesButton = new Button();
            welcomeLabel = new Label();
            resultsButton = new Button();
            mapSizeTextBox = new TextBox();
            mapSizeLabel = new Label();
            SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(209, 145);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new Size(75, 15);
            nameLabel.TabIndex = 0;
            nameLabel.Text = "Введите имя";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(311, 142);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(100, 23);
            nameTextBox.TabIndex = 1;
            // 
            // startGameButton
            // 
            startGameButton.Location = new Point(285, 222);
            startGameButton.Name = "startGameButton";
            startGameButton.Size = new Size(126, 34);
            startGameButton.TabIndex = 2;
            startGameButton.Text = "Начать игру";
            startGameButton.UseVisualStyleBackColor = true;
            startGameButton.Click += startGameButton_Click;
            // 
            // rulesButton
            // 
            rulesButton.Location = new Point(285, 279);
            rulesButton.Name = "rulesButton";
            rulesButton.Size = new Size(126, 36);
            rulesButton.TabIndex = 3;
            rulesButton.Text = "Правила игры";
            rulesButton.UseVisualStyleBackColor = true;
            rulesButton.Click += rulesButton_Click;
            // 
            // welcomeLabel
            // 
            welcomeLabel.AutoSize = true;
            welcomeLabel.Location = new Point(122, 47);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(205, 15);
            welcomeLabel.TabIndex = 4;
            welcomeLabel.Text = "Добро пожаловать в мою игру 2048";
            // 
            // resultsButton
            // 
            resultsButton.Location = new Point(285, 339);
            resultsButton.Name = "resultsButton";
            resultsButton.Size = new Size(126, 33);
            resultsButton.TabIndex = 5;
            resultsButton.Text = "Статистика игр";
            resultsButton.UseVisualStyleBackColor = true;
            resultsButton.Click += resultsButton_Click;
            // 
            // mapSizeTextBox
            // 
            mapSizeTextBox.Location = new Point(608, 145);
            mapSizeTextBox.Name = "mapSizeTextBox";
            mapSizeTextBox.Size = new Size(19, 23);
            mapSizeTextBox.TabIndex = 6;
            // 
            // mapSizeLabel
            // 
            mapSizeLabel.AutoSize = true;
            mapSizeLabel.Location = new Point(481, 150);
            mapSizeLabel.Name = "mapSizeLabel";
            mapSizeLabel.Size = new Size(108, 15);
            mapSizeLabel.TabIndex = 8;
            mapSizeLabel.Text = "Размерность поля";
            // 
            // WelcomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(mapSizeLabel);
            Controls.Add(mapSizeTextBox);
            Controls.Add(resultsButton);
            Controls.Add(welcomeLabel);
            Controls.Add(rulesButton);
            Controls.Add(startGameButton);
            Controls.Add(nameTextBox);
            Controls.Add(nameLabel);
            Name = "WelcomeForm";
            Text = "WelcomeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label nameLabel;
        public TextBox nameTextBox;
        private Button startGameButton;
        private Button rulesButton;
        private Label welcomeLabel;
        private Button resultsButton;
        private TextBox mapSizeTextBox;
        private Label mapSizeLabel;
    }
}