using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace ROMDAS_Automation
{
    public class SettingsManager
    {

        string Project;
        string Path;

        public SettingsManager()
        {

            Project = ConfigurationManager.AppSettings.Get("project");
            Path = ConfigurationManager.AppSettings.Get("path");
        }

        public string GetProject()
        {
            return Project;
        }

        public string GetPath()
        {
            return Path;
        }

        public void SetProject(string p)
        {
            Project = p;
            writeData("project", p);
        }

        public void setPath(string p)
        {
            Path = p;
            writeData("path", p);
        }


        private void writeData(string key, string value) { 
            Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            var settings = config.AppSettings.Settings;
            if (settings[key] == null)
            {
                settings.Add(key, value);
            }
            else
            {
                settings[key].Value = value;
            }
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection(config.AppSettings.SectionInformation.Name);
        }

    }
}
