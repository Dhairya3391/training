// Module: basic file operations demo
// Purpose: demonstrate static File helpers, StreamWriter, and StreamReader for appraisal reports
// Description: File.WriteAllText/ReadAllText, multi-line buffered StreamWriter, and StreamReader line-by-line reading
// Author: dhairya

using System.IO;

namespace AppraisalPortal.Training.CoreHelpers;

/// <summary>
/// Runs the basic file operations demo including static File helpers,
/// StreamWriter, and StreamReader.
/// Real-life use: exporting and reading the quarterly appraisal report
/// as text files for audit archives.
/// </summary>
public static class FileOpsDemo
{
    #region Public Methods

    /// <summary>
    /// Demonstrates static File operations alongside buffered StreamWriter
    /// and StreamReader with automatic using-disposal.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("File Operations (File, StreamReader, StreamWriter)");

        var tempPath = Path.Combine(Path.GetTempPath(), "appraisal_report.txt");

        try
        {
            // 1. Static File quick write and read
            File.WriteAllText(tempPath, "=== Appraisal Portal Q1 FY27 Report ===\n");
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

            // 3. StreamReader: reading line-by-line using ReadLine() until EndOfStream
            Console.WriteLine("StreamReader (reading line-by-line):");
            using (var reader = new StreamReader(tempPath))
            {
                int lineNum = 1;
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    Console.WriteLine($"  [{lineNum++}] {line}");
                }
            }

            // 4. File.AppendAllLines convenience
            File.AppendAllLines(tempPath, ["Status: Closed"]);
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
