using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace TempCleanupService
{
    [RunInstaller(true)]
    public class ProjectInstaller : Installer
    {
        private ServiceProcessInstaller serviceProcessInstaller;
        private ServiceInstaller serviceInstaller;

        public ProjectInstaller()
        {
            serviceProcessInstaller = new ServiceProcessInstaller();
            serviceInstaller = new ServiceInstaller();

            // Run service as Local System (requires admin privileges)
            serviceProcessInstaller.Account = ServiceAccount.LocalSystem;

            // Service configuration
            serviceInstaller.ServiceName = "TempCleanupService";
            serviceInstaller.DisplayName = "Temporary Files Cleanup Service";
            serviceInstaller.Description =
                "Clears temporary files and cache daily at 10:00 AM and on Windows startup";
            serviceInstaller.StartType = ServiceStartMode.Automatic;

            Installers.Add(serviceProcessInstaller);
            Installers.Add(serviceInstaller);
        }
    }
}
