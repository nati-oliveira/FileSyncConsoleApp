using FileSyncApp;

Console.WriteLine("Source folder path: ");
string sourceFolder = Console.ReadLine();

Console.WriteLine("Replica foolder path: ");
string replicaFolder = Console.ReadLine();

Console.WriteLine("Logs folder path: ");
string logFolder = Console.ReadLine();

Console.WriteLine("Sync interval (seconds): ");
int syncInterval = int.Parse(Console.ReadLine());

Console.WriteLine("Max app runtime (minutes): ");
int runInterval = int.Parse(Console.ReadLine());

//validate if folder exists
if (!Directory.Exists(sourceFolder))
{
    Console.WriteLine($"Source folder not found: {sourceFolder}");
    return;
}

if (!Directory.Exists(replicaFolder))
{
    Console.WriteLine($"Replica folder not found. Created a new folder");
    Directory.CreateDirectory(replicaFolder);
}

if (!Directory.Exists(logFolder))
{
    Console.WriteLine($"Log folder not found. Created a new folder");
    Directory.CreateDirectory(logFolder);
}

Console.WriteLine("\n=====  input given =====");
Console.WriteLine($"Source folder path:      {sourceFolder}");
Console.WriteLine($"Replica folder path:     {replicaFolder}");
Console.WriteLine($"Logs folder path:        {logFolder}");
Console.WriteLine($"Sync interval (seconds): {syncInterval}");
Console.WriteLine($"Max runtime (minutes):   {runInterval}");
Console.WriteLine("==========================\n");

FileService fileService = new FileService();
LogService logService = new LogService();
var stopwatch = System.Diagnostics.Stopwatch.StartNew();

do
{
    var logFileList = fileService.ReadFiles(logFolder);
    var sourceFileList = fileService.ReadFiles(sourceFolder);
    var replicaFileList = fileService.ReadFiles(replicaFolder);
    var logFilePath = Path.Combine(logFolder, "logs.txt");
    if (!File.Exists(logFilePath))
    {
        logService.CreateLogFile(logFilePath);
    }
    else
    {
        logService.WriteToLogFile("Program started", logFilePath);
    }
    //If replica foldes is empty just copy the files from source
    if (!replicaFileList.Any())
    {
        foreach (var sourceFile in sourceFileList)
        {
            var sourceFileName = sourceFile.Split('\\').Last();
            fileService.CopyFile(sourceFile, Path.Combine(replicaFolder, sourceFileName));
            logService.WriteToLogFile($"File {sourceFileName} created in replica", logFilePath);
        }
    }
    else
    {
        foreach (var sourceFile in sourceFileList)
        {
            var sourceFileName = sourceFile.Split('\\').Last();
            bool noFileExists = true;
            foreach (var replicaFile in replicaFileList)
            {
                if (replicaFile.Contains(sourceFileName))
                {
                    noFileExists = false;
                    continue;
                }
            }

            if (noFileExists)
            {
                fileService.CopyFile(sourceFile, Path.Combine(replicaFolder, sourceFileName));
                logService.WriteToLogFile($"File {sourceFileName} created in replica", logFilePath);
            }

            else
            {
                fileService.CopyFile(sourceFile, Path.Combine(replicaFolder, sourceFileName));
                logService.WriteToLogFile($"File {sourceFileName} overwritten in replica", logFilePath);
            }
        }

        foreach (var replicaFile in replicaFileList)
        {
            var replicaFileName = replicaFile.Split('\\').Last();
            bool fileNotInSource = true;
            foreach (var sourceFile in sourceFileList)
            {
                if (sourceFile.Contains(replicaFileName))
                {
                    fileNotInSource = false;
                    continue;
                }
            }

            if (fileNotInSource)
            {
                fileService.DeleteFile(replicaFile);
                logService.WriteToLogFile($"File {replicaFileName} deleted in replica", logFilePath);
            }
        }

        logService.WriteToLogFile($"Process end", logFilePath);
        
    }
    Console.WriteLine("Folders synced");
    Thread.Sleep((int)TimeSpan.FromSeconds(syncInterval).TotalMilliseconds);
}
while (stopwatch.Elapsed < TimeSpan.FromMinutes(runInterval));

