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
        }

        public void setPath(string p)
        {
            Path = p;
        }

    }
}
