namespace ROMDAS_Automation
{
    partial class Settings
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            SetProjectButton = new Button();
            ProjectTextBox = new TextBox();
            label1 = new Label();
            ROMDASSetPath = new Button();
            ErrorLabel = new Label();
            SetFileLoc = new Button();
            FileLocTextBox = new TextBox();
            label2 = new Label();
            ProjectLabel = new Label();
            ROMDASLabel = new Label();
            SuspendLayout();
            // 
            // SetProjectButton
            // 
            SetProjectButton.Location = new Point(228, 32);
            SetProjectButton.Name = "SetProjectButton";
            SetProjectButton.Size = new Size(110, 23);
            SetProjectButton.TabIndex = 0;
            SetProjectButton.Text = "Set Project";
            SetProjectButton.UseVisualStyleBackColor = true;
            SetProjectButton.Click += SetProjectButton_Click;
            // 
            // ProjectTextBox
            // 
            ProjectTextBox.Location = new Point(24, 32);
            ProjectTextBox.Name = "ProjectTextBox";
            ProjectTextBox.Size = new Size(183, 23);
            ProjectTextBox.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 10);
            label1.Name = "label1";
            label1.Size = new Size(87, 15);
            label1.TabIndex = 3;
            label1.Text = "Current Project";
            // 
            // ROMDASSetPath
            // 
            ROMDASSetPath.Location = new Point(634, 31);
            ROMDASSetPath.Name = "ROMDASSetPath";
            ROMDASSetPath.Size = new Size(125, 23);
            ROMDASSetPath.TabIndex = 4;
            ROMDASSetPath.Text = "Set ROMDAS Path";
            ROMDASSetPath.UseVisualStyleBackColor = true;
            // 
            // ErrorLabel
            // 
            ErrorLabel.AutoSize = true;
            ErrorLabel.Location = new Point(364, 36);
            ErrorLabel.Name = "ErrorLabel";
            ErrorLabel.Size = new Size(0, 15);
            ErrorLabel.TabIndex = 5;
            // 
            // SetFileLoc
            // 
            SetFileLoc.Location = new Point(228, 100);
            SetFileLoc.Name = "SetFileLoc";
            SetFileLoc.Size = new Size(110, 23);
            SetFileLoc.TabIndex = 6;
            SetFileLoc.Text = "Set File Location";
            SetFileLoc.UseVisualStyleBackColor = true;
            SetFileLoc.Click += SetFileLoc_Click;
            // 
            // FileLocTextBox
            // 
            FileLocTextBox.Location = new Point(24, 100);
            FileLocTextBox.Name = "FileLocTextBox";
            FileLocTextBox.Size = new Size(183, 23);
            FileLocTextBox.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 73);
            label2.Name = "label2";
            label2.Size = new Size(144, 15);
            label2.TabIndex = 8;
            label2.Text = "ROMDAS Config Location";
            // 
            // ProjectLabel
            // 
            ProjectLabel.AutoSize = true;
            ProjectLabel.Location = new Point(228, 67);
            ProjectLabel.Name = "ProjectLabel";
            ProjectLabel.Size = new Size(0, 15);
            ProjectLabel.TabIndex = 9;
            // 
            // ROMDASLabel
            // 
            ROMDASLabel.AutoSize = true;
            ROMDASLabel.Location = new Point(228, 134);
            ROMDASLabel.Name = "ROMDASLabel";
            ROMDASLabel.Size = new Size(0, 15);
            ROMDASLabel.TabIndex = 10;
            // 
            // Settings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(361, 158);
            Controls.Add(ROMDASLabel);
            Controls.Add(ProjectLabel);
            Controls.Add(label2);
            Controls.Add(FileLocTextBox);
            Controls.Add(SetFileLoc);
            Controls.Add(ErrorLabel);
            Controls.Add(ROMDASSetPath);
            Controls.Add(label1);
            Controls.Add(ProjectTextBox);
            Controls.Add(SetProjectButton);
            Name = "Settings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Settings";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button SetProjectButton;
        private TextBox ProjectTextBox;
        private Label label1;
        private Button ROMDASSetPath;
        private Label ErrorLabel;
        private Button SetFileLoc;
        private TextBox FileLocTextBox;
        private Label label2;
        private Label ProjectLabel;
        private Label ROMDASLabel;
    }
}
