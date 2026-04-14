using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ROMDAS_Automation
{
    internal class Processor
    {
        private string GetDateFormatted()
        {
            return Convert.ToDateTime(DateTime.Now).ToString("yyMMdd");
        }

        public void CreateFolders(string project)
        {
            System.IO.Directory.CreateDirectory(GetADrivePath(project));
            System.IO.Directory.CreateDirectory(GetBDrivePath(project));
            //Test line for a system without A and B drive.
            //System.IO.Directory.CreateDirectory(GetADrivePath(project));

        }

        public string GetADrivePath(string project)
        {
            return @"C:\" + project + @"\" + GetDateFormatted() + @"\";
        }

        public string GetBDrivePath(string project)
        {
            return @"B:\" + project + @"\" + GetDateFormatted() + @"\LCMS\";

        }

        public bool setRomdasIniFolders(string path, string project)
        {

            var ini = new IniFile(path);

            bool set1 = ini.Write("Data Path", GetADrivePath(project), "Customize");
            bool set2 = ini.Write("Analysis: LCMS Process Data Path", GetBDrivePath(project), "LCMS - Analyzer");
            bool set3 = ini.Write("LCMS Data Path", GetBDrivePath(project), "LCMS");

            if(!set1 || !set2 || !set3)
            {
                return false;
            }

            return true;
        }


        public string GetDriveInfo(string driveName)
        {
            DriveInfo DI = new DriveInfo("C");

            string DrivePath = driveName + @":\";

            if (!DI.IsReady)
            {
                return driveName + " Drive is inaccessible.";
            }
            string usedSpace = ((DI.TotalSize - DI.AvailableFreeSpace)*100).ToString();
            int folderCount = Directory.GetDirectories(DrivePath).Length;
            string folders = folderCount.ToString();
            long fileCount = Directory.EnumerateFiles(DrivePath, "*.*", SearchOption.AllDirectories).LongCount();
            string files = fileCount.ToString();

            StringBuilder SB = new StringBuilder();
            SB.AppendLine(usedSpace);
            SB.AppendLine(folders);
            SB.AppendLine(files);


            return SB.ToString();
        }


    }
}
