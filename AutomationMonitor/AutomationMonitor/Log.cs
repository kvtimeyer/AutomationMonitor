using System;
using System.IO;

namespace AutomationMonitor
{
    static class Log
    {
        public static string date = DateTime.Now.ToString("yyyyMMdd");

        // Log Data to Desktop Folder
        public static void log(string log)
        {
            System.Threading.Thread.Sleep(10);

            string path = $@"{Properties.Settings.Default.LogFolder}";
            bool exists = Directory.Exists(path);
            if (!exists) { Directory.CreateDirectory(path); }

            // Append Date time:
            log = $"\n{DateTime.Now.ToString("[hh:MM(ss)]:")} {log}";

            Console.WriteLine(log);

            string filePath = $@"{path}\{date}.txt";

            // If file does not exist, write all text
            if (!File.Exists(filePath)) { File.WriteAllText(filePath, log); }
            else { File.AppendAllText(filePath, log); }
        }
    }
}
