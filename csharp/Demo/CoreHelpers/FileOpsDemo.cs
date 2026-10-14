// Module: basic file operations demo
// Purpose: write a report line to a temp file and read it back
// Description: stands in for exporting the appraisal summary to disk
// Author: dhairya
namespace AppraisalPortal.Training.CoreHelpers;

/// <summary>
/// Runs the basic file read/write demo and prints the result.
/// Real-life use: export the appraisal report to a text file.
/// </summary>
public static class FileOpsDemo
{
    #region Public Methods

    /// <summary>
    /// Writes one line to a temp file, reads it back, then
    /// deletes the file. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("File Operations");

        var path = Path.Combine(Path.GetTempPath(), "appraisal_demo.txt");

        File.WriteAllText(path, "Q1 FY27 report: ajay total effort 4.5");
        var back = File.ReadAllText(path);
        Console.WriteLine($"read back: {back}");

        File.Delete(path);
        Console.WriteLine("temp file deleted.");

        Console.WriteLine();
    }

    #endregion
}
