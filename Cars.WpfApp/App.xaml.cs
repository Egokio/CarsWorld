
using Cars.WpfApp.DependencyInjection;
using Cars.WpfApp.ViewModels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Cars.WpfApp
{
    public partial class App : Application
    {
        private ServiceProvider? serviceProvider;
        private IServiceScope? serviceScope;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IConfiguration configuration = new ConfigurationBuilder()
                .AddUserSecrets<App>()
                .Build();

            ServiceCollection services = new ServiceCollection();

            // Register application dependencies.
            services.AddWorldStorage(configuration);

            // Register the ViewModel and MainWindow.
            services.AddTransient<MainViewModel>();
            services.AddTransient<MainWindow>();

            // Build the dependency injection container.
            serviceProvider = services.BuildServiceProvider();

            // Create a scope for the application's main window.
            serviceScope = serviceProvider.CreateScope();

            // Resolve MainWindow inside the created scope.
            MainWindow mainWindow =
                serviceScope.ServiceProvider.GetRequiredService<MainWindow>();

            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            // Dispose the application scope first.
            serviceScope?.Dispose();

            // Dispose the root service provider.
            serviceProvider?.Dispose();

            base.OnExit(e);
        }
    }
}
