// Module: file system demo
// Purpose: manage the folder evidence files would be uploaded into
// Description: create a temp folder, list it, then clean it up
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Runs the file-system demo and prints the result.
/// Real-life use: check the evidence-upload folder exists before
/// saving a contribution's evidence file.
/// </summary>
public static class FileSystemDemo
{
    #region Public Methods

    /// <summary>
    /// Creates a temp folder + file, lists the folder, then
    /// cleans up. Called once from Program.cs.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("File System");

        var folder = Path.Combine(Path.GetTempPath(), "appraisal_evidence");
        Directory.CreateDirectory(folder);

        var file = Path.Combine(folder, "contrib42.txt");
        File.WriteAllText(file, "evidence placeholder");

        Console.WriteLine($"folder exists: {Directory.Exists(folder)}");
        Console.WriteLine($"files: {string.Join(", ", Directory.GetFiles(folder).Select(Path.GetFileName))}");

        Directory.Delete(folder, true);
        Console.WriteLine("temp folder deleted.");

        Console.WriteLine();
    }

    #endregion
}
