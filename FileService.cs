using System;
using System.Collections.Generic;
using System.Text;

namespace FileSyncApp
{
    public class FileService
    {
        public List<string> ReadFiles(string folderPath)
        {
            string[] files = Directory.GetFiles(folderPath);
            return files.ToList();
        }

        public void CopyFile(string sourceFilePath, string replicaFolder)
        {
            File.Copy(sourceFilePath, replicaFolder, true);
        }
        public void DeleteFile(string filePath)
        {
            File.Delete(filePath);
        }

    }
}
