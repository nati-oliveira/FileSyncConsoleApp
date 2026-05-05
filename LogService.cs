using System;
using System.Collections.Generic;
using System.Text;

namespace FileSyncApp
{
    public class LogService
    {
        public void CreateLogFile(string filePath)
        {
            var dir = Path.GetDirectoryName(filePath);
            Directory.CreateDirectory(dir);

            if (!File.Exists(filePath))
            {
                using (var writer = File.CreateText(filePath))
                {
                    writer.WriteLine($"{DateTime.Now:O} Initial Log");
                }
            }
        }

        public void WriteToLogFile(string text, string filePath)
        {
            using (var writer = File.AppendText(filePath))
            {
                writer.WriteLine($"{DateTime.Now:O} {text}");
            }

        }
    }
}
