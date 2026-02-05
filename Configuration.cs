using System.Collections.Generic;

namespace TempCleanupService.Configuration
{
    public class CleanupPath
    {
        public string Path { get; set; }
        public bool Recursive { get; set; } = true;
        public bool RequiresAdmin { get; set; } = false;
        public bool SkipIfLocked { get; set; } = false;
    }

    public class AgeBasedCleanupPath
    {
        public string Path { get; set; }
        public bool Recursive { get; set; } = true;
        public bool RequiresAdmin { get; set; } = false;
        public int DeleteFilesOlderThanDays { get; set; } = 30;
    }

    public class CleanupServiceConfig
    {
        public bool RunOnStartup { get; set; } = true;
        public bool LogSummary { get; set; } = true;
        public bool IgnoreAccessDenied { get; set; } = true;
        public bool IgnoreFileInUse { get; set; } = true;
        public int CleanupTimeHour { get; set; } = 10;
        public List<CleanupPath> Paths { get; set; } = new List<CleanupPath>();
        public List<AgeBasedCleanupPath> AgeBasedCleanup { get; set; } =
            new List<AgeBasedCleanupPath>();
    }

    public class AppSettings
    {
        public CleanupServiceConfig CleanupService { get; set; } = new CleanupServiceConfig();
    }
}
