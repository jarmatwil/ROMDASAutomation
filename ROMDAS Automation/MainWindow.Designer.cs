namespace ROMDAS_Automation
{
    partial class MainWindow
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
            CreateFolderButton = new Button();
            label1 = new Label();
            FolderLabel = new Label();
            label2 = new Label();
            SetROMDASButton = new Button();
            ROMDASLabel = new Label();
            Settings = new Button();
            PathLabel = new Label();
            SuspendLayout();
            // 
            // CreateFolderButton
            // 
            CreateFolderButton.Location = new Point(28, 32);
            CreateFolderButton.Name = "CreateFolderButton";
            CreateFolderButton.Size = new Size(110, 23);
            CreateFolderButton.TabIndex = 0;
            CreateFolderButton.Text = "Create Folders";
            CreateFolderButton.UseVisualStyleBackColor = true;
            CreateFolderButton.Click += CreateFolderButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 10);
            label1.Name = "label1";
            label1.Size = new Size(151, 15);
            label1.TabIndex = 3;
            label1.Text = "Create Daily Project Folders";
            // 
            // FolderLabel
            // 
            FolderLabel.AutoSize = true;
            FolderLabel.Location = new Point(35, 68);
            FolderLabel.Name = "FolderLabel";
            FolderLabel.Size = new Size(0, 15);
            FolderLabel.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(247, 10);
            label2.Name = "label2";
            label2.Size = new Size(129, 15);
            label2.TabIndex = 6;
            label2.Text = "Set Folders in ROMDAS";
            // 
            // SetROMDASButton
            // 
            SetROMDASButton.Location = new Point(247, 32);
            SetROMDASButton.Name = "SetROMDASButton";
            SetROMDASButton.Size = new Size(129, 23);
            SetROMDASButton.TabIndex = 11;
            SetROMDASButton.Text = "Set ROMDAS Folders";
            SetROMDASButton.Click += SetROMDASButton_Click;
            // 
            // ROMDASLabel
            // 
            ROMDASLabel.AutoSize = true;
            ROMDASLabel.Location = new Point(247, 68);
            ROMDASLabel.Name = "ROMDASLabel";
            ROMDASLabel.Size = new Size(0, 15);
            ROMDASLabel.TabIndex = 8;
            // 
            // Settings
            // 
            Settings.Location = new Point(35, 131);
            Settings.Name = "Settings";
            Settings.Size = new Size(75, 23);
            Settings.TabIndex = 9;
            Settings.Text = "Settings";
            Settings.UseVisualStyleBackColor = true;
            Settings.Click += SettingsButton_Click;
            // 
            // PathLabel
            // 
            PathLabel.AutoSize = true;
            PathLabel.Location = new Point(35, 97);
            PathLabel.Name = "PathLabel";
            PathLabel.Size = new Size(0, 15);
            PathLabel.TabIndex = 12;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 188);
            Controls.Add(PathLabel);
            Controls.Add(Settings);
            Controls.Add(ROMDASLabel);
            Controls.Add(SetROMDASButton);
            Controls.Add(label2);
            Controls.Add(FolderLabel);
            Controls.Add(label1);
            Controls.Add(CreateFolderButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ROMDAS Daily Setup";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button CreateFolderButton;
        private Label label1;
        private Label FolderLabel;
        private Label label2;
        private Button SetROMDASButton;
        private Label ROMDASLabel;
        private Button Settings;
        private Label PathLabel;
    }
}
