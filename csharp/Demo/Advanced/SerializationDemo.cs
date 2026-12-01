// Module: serialization demo
// Purpose: a contribution to JSON for the API and XML for a legacy export
// Description: serialize one record both ways, deserialize the JSON back.
// Original Author: dhairya
namespace AppraisalPortal.Training.Advanced;

using System.Text.Json;
using System.Xml.Serialization;

/// <summary>
/// One contribution row, trimmed to two fields. Names become the JSON keys
/// and XML tags, matching the contribution columns deliberately.
/// </summary>
public class ContributionRecord
{
    #region Public Properties

    /// <summary>
    /// Who logged it. Possible values: a login name, e.g. 'ajay'.
    /// Becomes the "Developer" key/tag.
    /// </summary>
    public string Developer { get; set; } = string.Empty;

    /// <summary>
    /// Hours logged. Possible values: any decimal >= 0, e.g. 4.5m.
    /// Becomes the "Effort" key/tag.
    /// </summary>
    public decimal Effort { get; set; }

    #endregion
}

/// <summary>
/// Both wire formats the portal touches: JSON for the API, XML for the old
/// export tool. Round-tripping the JSON proves the shape survives.
/// </summary>
public static class SerializationDemo
{
    #region Public Methods

    /// <summary>
    /// Serializes one record to JSON + XML, parses the JSON back. Called
    /// from Program.cs, once at startup.
    /// Process: System.Text.Json serialize, deserialize back, then
    /// XmlSerializer to a string (newlines stripped for one-line output).
    /// </summary>
    public static void Run()
    {
        Console.WriteLine("Serialization");

        var record = new ContributionRecord { Developer = "ajay", Effort = 4.5m };

        var json = JsonSerializer.Serialize(record);
        Console.WriteLine($"json: {json}");

        var back = JsonSerializer.Deserialize<ContributionRecord>(json);
        Console.WriteLine($"json back: {back?.Developer}, {back?.Effort}");

        var xmlSer = new XmlSerializer(typeof(ContributionRecord));
        using var writer = new StringWriter();
        xmlSer.Serialize(writer, record);
        Console.WriteLine($"xml: {writer.ToString().Replace("\r", "").Replace("\n", "")}");

        Console.WriteLine();
    }

    #endregion
}
