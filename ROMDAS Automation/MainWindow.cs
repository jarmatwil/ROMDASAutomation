namespace ROMDAS_Automation
{
    public partial class MainWindow : Form
    {
        private Processor proc = new Processor();
        private SettingsManager settingsManager = new SettingsManager();
        private String project;
        private String path;

        public MainWindow()
        {
            project = settingsManager.GetProject();
            path = settingsManager.GetPath();
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void CreateFolderButton_Click(object sender, EventArgs e)
        {
            if (IsProjectNameEmpty()) return;
            if(!Directory.Exists("A:") || !Directory.Exists("B:"))
            {
                FolderLabel.Text = "Error. No A or B drives on this device.";
                return;
            }
            GenerateFolders();
            FolderLabel.Text = "Successfully created new folders in A and B drives.";
        }

        private void GenerateFolders()
        {
            proc.CreateFolders(project);
        }


        private bool IsProjectNameEmpty()
        {
            if (project.Equals(String.Empty))
            {
                FolderLabel.Text = "Error. No project name is set. Check the settings.";
                return true;
            }
            return false;
        }

        private bool IsPathValid()
        {
            if (File.Exists(path))
            {
                PathLabel.Text = "Error. Ini file's path is invalid.";
                return true;
            }
            return false;
        }

        private void SettingsButton_Click(object sender, EventArgs e)
        {
            Settings settings = new Settings(settingsManager);
            settings.Show();
        }

        private void SetROMDASButton_Click(object sender, EventArgs e)
        {
            if (!IsPathValid()) return;
            if(proc.setRomdasIniFolders(path, project))
            {
                PathLabel.Text = "Successfully set ROMDAS path for application.";
                return;
            }
            PathLabel.Text = "Error. Ini file is not correct.";            
        }
    }
}
