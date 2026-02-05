using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using TempCleanupService.Configuration;

namespace TempCleanupService
{
    public class CleanupWorker
    {
        private string _logPath;
        private CleanupServiceConfig _config;
        private string _currentUser;

        public CleanupWorker(string logPath, CleanupServiceConfig config)
        {
            _logPath = logPath;
            _config = config;
            _currentUser = Environment.UserName;
        }

        public void ExecuteCleanup()
        {
            int filesDeleted = 0;
            int foldersDeleted = 0;
            long bytesFreed = 0;

            foreach (var pathConfig in _config.Paths)
            {
                try
                {
                    if (string.IsNullOrEmpty(pathConfig.Path))
                        continue;

                    string expandedPath = Environment.ExpandEnvironmentVariables(pathConfig.Path);
                    expandedPath = expandedPath.Replace("{User}", _currentUser);

                    if (!Directory.Exists(expandedPath))
                    {
                        LogMessage($"Path not found: {expandedPath}");
                        continue;
                    }

                    LogMessage($"Cleaning: {expandedPath}");
                    var (deleted, folders, freed) = CleanDirectory(expandedPath);

                    filesDeleted += deleted;
                    foldersDeleted += folders;
                    bytesFreed += freed;

                    LogMessage(
                        $"  - Deleted {deleted} files, {folders} folders, freed {FormatBytes(freed)}"
                    );
                }
                catch (UnauthorizedAccessException ex)
                {
                    if (!_config.IgnoreAccessDenied)
                        LogMessage($"Access denied for {pathConfig.Path}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    LogMessage($"Error cleaning {pathConfig.Path}: {ex.Message}");
                }
            }

            // Age-based cleanup
            foreach (var ageConfig in _config.AgeBasedCleanup)
            {
                try
                {
                    if (string.IsNullOrEmpty(ageConfig.Path))
                        continue;

                    string expandedPath = Environment.ExpandEnvironmentVariables(ageConfig.Path);
                    expandedPath = expandedPath.Replace("{User}", _currentUser);

                    if (!Directory.Exists(expandedPath))
                    {
                        LogMessage($"Age-based path not found: {expandedPath}");
                        continue;
                    }

                    LogMessage(
                        $"Age-based cleanup: {expandedPath} (files older than {ageConfig.DeleteFilesOlderThanDays} days)"
                    );
                    var (deleted, folders, freed) = CleanDirectoryByAge(
                        expandedPath,
                        ageConfig.DeleteFilesOlderThanDays
                    );

                    filesDeleted += deleted;
                    foldersDeleted += folders;
                    bytesFreed += freed;

                    LogMessage(
                        $"  - Deleted {deleted} files, {folders} folders, freed {FormatBytes(freed)}"
                    );
                }
                catch (UnauthorizedAccessException ex)
                {
                    if (!_config.IgnoreAccessDenied)
                        LogMessage($"Access denied for {ageConfig.Path}: {ex.Message}");
                }
                catch (Exception ex)
                {
                    LogMessage($"Error in age-based cleanup {ageConfig.Path}: {ex.Message}");
                }
            }

            if (_config.LogSummary)
            {
                LogMessage(
                    $"Cleanup Summary: {filesDeleted} files deleted, {foldersDeleted} folders deleted, {FormatBytes(bytesFreed)} freed"
                );
            }
        }

        private (int filesDeleted, int foldersDeleted, long bytesFreed) CleanDirectory(string path)
        {
            int filesDeleted = 0;
            int foldersDeleted = 0;
            long bytesFreed = 0;

            try
            {
                var dirInfo = new DirectoryInfo(path);
                var files = dirInfo.GetFiles("*", SearchOption.AllDirectories);

                foreach (var file in files)
                {
                    try
                    {
                        bytesFreed += file.Length;
                        file.Delete();
                        filesDeleted++;
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (!_config.IgnoreFileInUse)
                            LogMessage($"File in use: {file.FullName}");
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Error deleting file {file.FullName}: {ex.Message}");
                    }
                }

                // Try to delete empty subdirectories
                var directories = dirInfo.GetDirectories("*", SearchOption.AllDirectories);
                Array.Reverse(directories); // Delete deepest first

                foreach (var dir in directories)
                {
                    try
                    {
                        if (
                            dir.GetFiles("*", SearchOption.AllDirectories).Length == 0
                            && dir.GetDirectories().Length == 0
                        )
                        {
                            dir.Delete(false);
                            foldersDeleted++;
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (!_config.IgnoreAccessDenied)
                            LogMessage($"Access denied deleting directory: {dir.FullName}");
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Error deleting directory {dir.FullName}: {ex.Message}");
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                if (!_config.IgnoreAccessDenied)
                    LogMessage($"Access denied accessing {path}: {ex.Message}");
            }

            return (filesDeleted, foldersDeleted, bytesFreed);
        }

        private (int filesDeleted, int foldersDeleted, long bytesFreed) CleanDirectoryByAge(
            string path,
            int daysOld
        )
        {
            int filesDeleted = 0;
            int foldersDeleted = 0;
            long bytesFreed = 0;
            DateTime cutoffDate = DateTime.Now.AddDays(-daysOld);

            try
            {
                var dirInfo = new DirectoryInfo(path);
                var files = dirInfo.GetFiles("*", SearchOption.AllDirectories);

                foreach (var file in files)
                {
                    try
                    {
                        if (file.LastWriteTime < cutoffDate)
                        {
                            bytesFreed += file.Length;
                            file.Delete();
                            filesDeleted++;
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (!_config.IgnoreFileInUse)
                            LogMessage($"File in use: {file.FullName}");
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Error deleting file {file.FullName}: {ex.Message}");
                    }
                }

                // Try to delete empty subdirectories
                var directories = dirInfo.GetDirectories("*", SearchOption.AllDirectories);
                Array.Reverse(directories); // Delete deepest first

                foreach (var dir in directories)
                {
                    try
                    {
                        if (
                            dir.GetFiles("*", SearchOption.AllDirectories).Length == 0
                            && dir.GetDirectories().Length == 0
                        )
                        {
                            dir.Delete(false);
                            foldersDeleted++;
                        }
                    }
                    catch (UnauthorizedAccessException)
                    {
                        if (!_config.IgnoreAccessDenied)
                            LogMessage($"Access denied deleting directory: {dir.FullName}");
                    }
                    catch (Exception ex)
                    {
                        LogMessage($"Error deleting directory {dir.FullName}: {ex.Message}");
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                if (!_config.IgnoreAccessDenied)
                    LogMessage($"Access denied accessing {path}: {ex.Message}");
            }

            return (filesDeleted, foldersDeleted, bytesFreed);
        }

        private string FormatBytes(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        private void LogMessage(string message)
        {
            try
            {
                string logFile = Path.Combine(
                    _logPath,
                    $"CleanupLog_{DateTime.Now:yyyy-MM-dd}.txt"
                );
                string logMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
                File.AppendAllText(logFile, logMessage + Environment.NewLine);
            }
            catch
            { /* Ignore logging errors */
            }
        }
    }
}
