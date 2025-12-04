namespace _2048WinFormsApp
{
    partial class RulesForm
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
            rulesListBox = new ListBox();
            closeRulesButton = new Button();
            SuspendLayout();
            // 
            // rulesListBox
            // 
            rulesListBox.FormattingEnabled = true;
            rulesListBox.Location = new Point(12, 12);
            rulesListBox.Name = "rulesListBox";
            rulesListBox.Size = new Size(776, 244);
            rulesListBox.TabIndex = 0;
            // 
            // closeRulesButton
            // 
            closeRulesButton.Location = new Point(624, 400);
            closeRulesButton.Name = "closeRulesButton";
            closeRulesButton.Size = new Size(149, 38);
            closeRulesButton.TabIndex = 1;
            closeRulesButton.Text = "Закрыть правила";
            closeRulesButton.UseVisualStyleBackColor = true;
            closeRulesButton.Click += closeRulesButton_Click;
            // 
            // RulesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(closeRulesButton);
            Controls.Add(rulesListBox);
            Name = "RulesForm";
            Text = "RulesForm";
            Load += RulesForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListBox rulesListBox;
        private Button closeRulesButton;
    }
}