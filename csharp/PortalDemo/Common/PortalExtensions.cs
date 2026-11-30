// Extension methods used across the portal. Each one solves a real
// formatting or lookup problem that comes up in multiple places.
// Author: dhairya
namespace AppraisalPortal.PortalDemo;

public static class PortalExtensions
{
    // "  ajay " -> "Ajay". Used everywhere names get printed.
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

    // 4.5 -> "4.50h" for report lines.
    public static string ToEffort(this decimal hours)
    {
        return hours.ToString("F2") + "h";
    }

    // DateTime -> "Q1 FY27". The quarter math the whole portal runs on.
    public static string ToQuarterLabel(this DateTime date)
    {
        int q = (date.Month - 1) / 3 + 1;
        int fy = date.Month >= 4 ? date.Year - 2000 + 1 : date.Year - 2000;
        return "Q" + q + " FY" + fy.ToString("D2");
    }

    // "SrDeveloper" -> "Sr Developer" for display.
    public static string ToSpacedRole(this string role)
    {
        if (string.IsNullOrEmpty(role))
        {
            return role;
        }
        string result = role.Substring(0, 1);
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

    // Truncate long comments for grid display.
    public static string Truncate(this string value, int max)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= max)
        {
            return value;
        }
        return value.Substring(0, max) + "...";
    }
}
