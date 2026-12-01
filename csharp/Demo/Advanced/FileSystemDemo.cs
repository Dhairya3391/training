// Module: file system demo
// Purpose: manage the folder evidence files would be uploaded into
// Description: create a temp folder, list it, then clean it up.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// Evidence-folder handling in miniature. Real use is checking the upload
/// folder exists before saving a contribution's evidence file — same calls.
/// </summary>
public static class FileSystemDemo
{
    #region Public Methods

    /// <summary>
    /// Creates, lists, deletes a temp folder. Called from Program.cs, once
    /// at startup. Process: CreateDirectory, write one placeholder file,
    /// print existence + file names, then Delete recursively.
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("File System");

        // Temp upload stand-in, e.g. /tmp/appraisal_evidence. Removed below.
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
