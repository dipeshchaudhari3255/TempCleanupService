using System;
using System.Collections.Generic;
using System.IO;
using System.ServiceProcess;
using System.Timers;
using Microsoft.Extensions.Configuration;
using TempCleanupService.Configuration;

namespace TempCleanupService
{
    public partial class TempCleanupService : ServiceBase
    {
        private Timer _timer;
        private string _logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "TempCleanupService"
        );
        private CleanupWorker _cleanupWorker;
        private CleanupServiceConfig _config;
        private int _cleanupHour = 10;

        public TempCleanupService()
        {
            ServiceName = "TempCleanupService";
            //DisplayName = "Temporary Files Cleanup Service";
            //CanHandleSessionChangeNotification = true;
            CanStop = true;
            CanPauseAndContinue = false;
            AutoLog = true;

            // Ensure log directory exists
            if (!Directory.Exists(_logPath))
                Directory.CreateDirectory(_logPath);
        }

        public void StartService()
        {
            OnStart(null);
        }

        public void StopService()
        {
            OnStop();
        }

        protected override void OnStart(string[] args)
        {
            WriteLog("Service starting...");

            try
            {
                // Load configuration
                LoadConfiguration();

                // Initialize cleanup worker
                _cleanupWorker = new CleanupWorker(_logPath, _config);

                // Run cleanup immediately on startup if enabled
                if (_config.RunOnStartup)
                {
                    WriteLog("Running cleanup on startup...");
                    _cleanupWorker.ExecuteCleanup();
                }

                // Setup timer for daily execution
                _timer = new Timer();
                _timer.Interval = 60000; // Check every minute (60 seconds)
                _timer.AutoReset = true;
                _timer.Elapsed += OnTimerElapsed;
                _timer.Start();

                WriteLog(
                    $"Service started successfully. Next cleanup scheduled at {_cleanupHour:D2}:00 AM."
                );
            }
            catch (Exception ex)
            {
                WriteLog($"Error during service start: {ex.Message}\n{ex.StackTrace}");
                throw;
            }
        }

        protected override void OnStop()
        {
            WriteLog("Service stopping...");
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            WriteLog("Service stopped.");
        }

        private void LoadConfiguration()
        {
            try
            {
                // Get the directory where the service executable is running from
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string configPath = Path.Combine(appDirectory, "appsettings.json");

                // Build configuration
                var builder = new ConfigurationBuilder()
                    .SetBasePath(appDirectory)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

                var configuration = builder.Build();

                // Bind configuration
                _config = new CleanupServiceConfig();
                configuration.GetSection("CleanupService").Bind(_config);

                _cleanupHour = _config.CleanupTimeHour;

                WriteLog($"Configuration loaded successfully. Cleanup hour: {_cleanupHour:D2}");
            }
            catch (Exception ex)
            {
                WriteLog($"Error loading configuration: {ex.Message}. Using defaults.");
                // Use default configuration if file is not found or parsing fails
                _config = new CleanupServiceConfig();
                _cleanupHour = 10;
            }
        }

        private void OnTimerElapsed(object sender, ElapsedEventArgs e)
        {
            try
            {
                DateTime now = DateTime.Now;

                // Check if it's the scheduled cleanup hour (between XX:00:00 and XX:00:59)
                if (now.Hour == _cleanupHour && now.Minute == 0)
                {
                    WriteLog($"Scheduled cleanup starting at {now:yyyy-MM-dd HH:mm:ss}...");
                    _cleanupWorker.ExecuteCleanup();
                    WriteLog("Scheduled cleanup completed.");
                }
            }
            catch (Exception ex)
            {
                WriteLog($"Error during scheduled cleanup: {ex.Message}\n{ex.StackTrace}");
            }
        }

        private void WriteLog(string message)
        {
            try
            {
                string logFile = Path.Combine(
                    _logPath,
                    $"CleanupLog_{DateTime.Now:yyyy-MM-dd}.txt"
                );
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
                File.AppendAllText(logFile, logMessage + Environment.NewLine);
            }
            catch
            { /* Ignore logging errors */
            }
        }
    }
}
