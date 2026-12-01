// Module: Common / PortalExtensions
// Purpose: Little string/date formatters every demo ends up needing.
// Description: I pulled these out of the flow/services because three
//   places were each hand-rolling "Ajay" casing and "4.50h" text.
//   All are pure (no DB), so safe to call from anywhere.
// Original Author: dhairya
namespace AppraisalPortal.PortalDemo;

/// <summary>
/// Display + quarter helpers. Overall tasks: one canonical way to show
/// names, effort, quarters, roles and clipped comments.
/// </summary>
public static class PortalExtensions
{
    #region Public Methods

    /// <summary>
    /// Tasks: "  ajay " -&gt; "Ajay" for printed output.
    /// Called From: report/grid printing paths.
    /// Process logic: trim, lowercase all, then upper first char.
    /// </summary>
    /// <param name="value">Data type string, raw name. Example: "  ajay ".</param>
    /// <returns>Title-cased name; input back unchanged when null/empty.</returns>
    public static string ToDisplayName(this string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }
        string clean = value.Trim().ToLower();
        string first = clean.Substring(0, 1).ToUpper();
        string rest = clean.Substring(1);
        return first + rest;
    }

    /// <summary>
    /// Tasks: 4.5 -&gt; "4.50h" for report lines.
    /// Called From: anywhere effort is printed.
    /// </summary>
    /// <param name="hours">Data type decimal. Example: 4.5m.</param>
    /// <returns>Fixed-2 string with "h" suffix. Example: "4.50h".</returns>
    public static string ToEffort(this decimal hours)
    {
        return hours.ToString("F2") + "h";
    }

    /// <summary>
    /// Tasks: date -&gt; "Q1 FY27" using April-start fiscal year.
    /// Called From: anything grouping by quarter.
    /// Process logic: month decides Q (1-3 = Q1..) and FY flips in
    /// April, so 2026-05-12 is Q1 FY27. Example: 2026-05-12 -&gt; "Q1 FY27".
    /// </summary>
    /// <param name="date">Data type DateTime. Example: 2026-05-12.</param>
    /// <returns>Quarter label. Example: "Q1 FY27".</returns>
    public static string ToQuarterLabel(this DateTime date)
    {
        // Integer math: (month-1)/3 gives 0..3, +1 makes Q1..Q4.
        int q = (date.Month - 1) / 3 + 1;
        // FY starts April, hence the -2000+1 shift. Jan-Mar stay in prior FY.
        int fy = date.Month >= 4 ? date.Year - 2000 + 1 : date.Year - 2000;
        return "Q" + q + " FY" + fy.ToString("D2");
    }

    /// <summary>
    /// Tasks: "SrDeveloper" -&gt; "Sr Developer" for display.
    /// Called From: UI-ish prints of role names.
    /// Process logic: space before each inner capital.
    /// </summary>
    /// <param name="role">Data type string. Example: "SrDeveloper".</param>
    /// <returns>Spaced form; input back when null/empty.</returns>
    public static string ToSpacedRole(this string role)
    {
        if (string.IsNullOrEmpty(role))
        {
            return role;
        }
        string result = role.Substring(0, 1);
        // Purpose of loop: walk chars 1..n inserting a blank
        // ahead of every uppercase (the word boundary).
        for (int i = 1; i < role.Length; i++)
        {
            if (char.IsUpper(role[i]))
            {
                result = result + " ";
            }
            result = result + role[i];
        }
        return result;
    }

    /// <summary>
    /// Tasks: clip long comments for grids, keeping short ones whole.
    /// Called From: grid cell rendering.
    /// </summary>
    /// <param name="value">Data type string. Example: a 200-char review.</param>
    /// <param name="max">Data type int, keep length. Example: 60.</param>
    /// <returns>Original when short, else first max chars + "...".</returns>
    public static string Truncate(this string value, int max)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= max)
        {
            return value;
        }
        return value.Substring(0, max) + "...";
    }

    #endregion
}
