namespace _2048WinFormsApp
{
    partial class StatsForm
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
            statsDataGridView = new DataGridView();
            User = new DataGridViewTextBoxColumn();
            Score = new DataGridViewTextBoxColumn();
            restartGameButton = new Button();
            closeGameButton = new Button();
            ((System.ComponentModel.ISupportInitialize)statsDataGridView).BeginInit();
            SuspendLayout();
            // 
            // statsDataGridView
            // 
            statsDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            statsDataGridView.Columns.AddRange(new DataGridViewColumn[] { User, Score });
            statsDataGridView.Location = new Point(12, 12);
            statsDataGridView.Name = "statsDataGridView";
            statsDataGridView.Size = new Size(589, 263);
            statsDataGridView.TabIndex = 0;
            // 
            // User
            // 
            User.HeaderText = "Игрок";
            User.Name = "User";
            // 
            // Score
            // 
            Score.HeaderText = "Счет";
            Score.Name = "Score";
            // 
            // restartGameButton
            // 
            restartGameButton.Location = new Point(157, 391);
            restartGameButton.Name = "restartGameButton";
            restartGameButton.Size = new Size(141, 32);
            restartGameButton.TabIndex = 1;
            restartGameButton.Text = "Играть";
            restartGameButton.UseVisualStyleBackColor = true;
            restartGameButton.Click += restartGameButton_Click;
            // 
            // closeGameButton
            // 
            closeGameButton.Location = new Point(315, 391);
            closeGameButton.Name = "closeGameButton";
            closeGameButton.Size = new Size(132, 35);
            closeGameButton.TabIndex = 2;
            closeGameButton.Text = "Закрыть игру";
            closeGameButton.UseVisualStyleBackColor = true;
            closeGameButton.Click += closeGameButton_Click;
            // 
            // StatsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(closeGameButton);
            Controls.Add(restartGameButton);
            Controls.Add(statsDataGridView);
            Name = "StatsForm";
            Text = "StatsForm";
            Load += StatsForm_Load;
            ((System.ComponentModel.ISupportInitialize)statsDataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView statsDataGridView;
        private Button restartGameButton;
        private Button closeGameButton;
        private DataGridViewTextBoxColumn User;
        private DataGridViewTextBoxColumn Score;
    }
}