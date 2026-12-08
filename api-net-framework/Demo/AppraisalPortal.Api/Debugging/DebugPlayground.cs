using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace AppraisalPortal.Api
{
    /// <summary>
    /// Debugging playground: exercises Debug.WriteLine, conditional compilation (#if DEBUG)
    /// and object inspection through the API. Called via /api/v1/demo/debug.
    /// </summary>
    public static class DebugPlayground
    {
        public static object Snapshot(int count)
        {
            var steps = new List<string>();
            for (var i = 0; i < count; i++)
            {
                var line = "Processing contribution " + i;
                Debug.WriteLine(line);
                steps.Add(line);
            }

            var contribution = new Contribution
            {
                Id = 1,
                Developer = "ajay",
                Type = enmContributionType.Development,
                Effort = 2.5m,
                WorkDate = new DateTime(2026, 5, 12),
                Quarter = QuarterHelper.ToQuarter(new DateTime(2026, 5, 12)),
                EvidenceLink = "https://example.com/evidence/1"
            };

            return new { build = BuildMode(), steps, contribution };
        }

        public static string BuildMode()
        {
#if DEBUG
            return "DEBUG";
#else
            return "RELEASE";
#endif
        }
    }
}
