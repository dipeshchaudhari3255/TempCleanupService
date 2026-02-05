using System;
using System.ServiceProcess;

namespace TempCleanupService
{
    static class Program
    {
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--console")
            {
                // Run in console mode for testing
                var service = new TempCleanupService();
                service.StartService();
                Console.WriteLine("Service started in console mode. Press any key to stop.");
                Console.ReadKey();
                service.StopService();
            }
            else
            {
                ServiceBase[] ServicesToRun;
                ServicesToRun = new ServiceBase[] { new TempCleanupService() };
                ServiceBase.Run(ServicesToRun);
            }
        }
    }
}
