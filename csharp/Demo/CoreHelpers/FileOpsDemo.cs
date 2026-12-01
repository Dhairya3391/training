// Module: basic file operations demo
// Purpose: static File helpers, StreamWriter, and StreamReader for reports
// Description: File.WriteAllText/ReadAllText, multi-line buffered
//   StreamWriter, and StreamReader line-by-line reading.
// Original Author: dhairya

using System.IO;

namespace AppraisalPortal.Training.CoreHelpers;

/// <summary>
/// File IO the audit archive needs: write a quarterly report, read it back,
/// delete the temp copy. I used a temp path so reruns never clash.
/// </summary>
public static class FileOpsDemo
{
    #region Public Methods

    /// <summary>
    /// Writes then reads a temp report. Called from Program.cs, once at
    /// startup.
    /// Process (4 steps): 1) quick WriteAllText header, 2) buffered
    /// StreamWriter appends 3 developer lines, 3) AppendAllLines adds a
    /// status line, 4) StreamReader prints every line numbered. Temp file
    /// is deleted in finally.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("File Operations (File, StreamReader, StreamWriter)");

        // Temp report path, e.g. /tmp/appraisal_report.txt. Deleted at the end.
        var tempPath = Path.Combine(Path.GetTempPath(), "appraisal_report.txt");

        try
        {
            // 1. Static File quick write
            File.WriteAllText(tempPath, " Appraisal Portal Q1 FY27 Report \n");
            Console.WriteLine($"static File.WriteAllText: created {Path.GetFileName(tempPath)}");

            // 2. StreamWriter: buffered writing line-by-line
            // append: true ensures lines are appended rather than overwriting
            using (var writer = new StreamWriter(tempPath, append: true))
            {
                writer.WriteLine("Developer: ajay | Effort: 4.5h | Rating: 4.5");
                writer.WriteLine("Developer: khushi | Effort: 3.0h | Rating: 4.0");
                writer.WriteLine("Developer: hardd | Effort: 5.0h | Rating: 4.8");
            } // writer is automatically flushed and closed here by using

            Console.WriteLine("StreamWriter: appended 3 report lines");

            // 3. File.AppendAllLines convenience
            File.AppendAllLines(tempPath, ["Status: Closed"]);
            Console.WriteLine("File.AppendAllLines: appended status line");

            // 4. StreamReader: reading line-by-line using ReadLine() until EndOfStream
            Console.WriteLine("StreamReader (reading line-by-line):");
            using (var reader = new StreamReader(tempPath))
            {
                int lineNum = 1; // 1-based display counter, e.g. 1, 2, 3
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    Console.WriteLine($"  [{lineNum++}] {line}");
                }
            }

            Console.WriteLine($"total file size: {new FileInfo(tempPath).Length} bytes");
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
                Console.WriteLine("temp report file deleted.");
            }
        }

        Console.WriteLine();
    }

    #endregion
}
