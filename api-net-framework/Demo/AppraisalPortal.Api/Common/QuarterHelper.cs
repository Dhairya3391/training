using System;

namespace AppraisalPortal.Api
{
    /// <summary>Pure helper: map a work date to a quarter label like "Q2".</summary>
    public static class QuarterHelper
    {
        public static string ToQuarter(DateTime workDate)
        {
            return "Q" + (((workDate.Month - 1) / 3) + 1);
        }
    }
}
