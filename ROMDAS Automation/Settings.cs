using System.Configuration;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace ROMDAS_Automation
{
    public partial class Settings : Form
    {
        private SettingsManager settingsManager;

        public Settings(SettingsManager settingsManager)
        {
            this.settingsManager = settingsManager;
            InitializeComponent();
            ProjectTextBox.Text = settingsManager.GetProject();
            FileLocTextBox.Text = settingsManager.GetPath();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        

        private void SetProjectButton_Click(object sender, EventArgs e)
        {
            settingsManager.SetProject(ProjectTextBox.Text);
            ProjectLabel.Text = "Project has been set!";
        }

        private void SetFileLoc_Click(object sender, EventArgs e)
        {
            settingsManager.setPath(FileLocTextBox.Text);
            ROMDASLabel.Text = "Path has been set!";
        }
    }
}
