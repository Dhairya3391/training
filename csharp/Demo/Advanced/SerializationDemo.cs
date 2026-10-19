using System.Text.Json;
using System.Xml.Serialization;

// Module: serialization demo
// Purpose: turn a contribution into JSON for the API and XML for a legacy export
// Description: serialize one record both ways, deserialize the JSON back
// Author: dhairya
namespace AppraisalPortal.Training.Advanced;

/// <summary>
/// One contribution row, just enough fields for the JSON/XML demo.
/// Property names become the JSON keys and XML tags, so they match
/// the contribution table columns on purpose.
/// </summary>
public class ContributionRecord
{
    #region Public Properties

    public string Developer { get; set; } = string.Empty;

    public decimal Effort { get; set; }

    #endregion
}

/// <summary>
/// Runs the serialization demo and prints the result.
/// Real-life use: the API returns the contribution list as JSON;
/// an old export tool expects XML, so both directions are shown.
/// </summary>
public static class SerializationDemo
{
    #region Public Methods

    /// <summary>
    /// Serializes one contribution to JSON and XML, then
    /// deserializes the JSON back. Called once from Program.cs.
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
