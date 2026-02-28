using Framework.Data;
using Framework.Repositories;
using Framework.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Windows;
using Vapeshop.ViewModels;
using Vapeshop.Views;

namespace Vapeshop
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Setup DI
            var services = new ServiceCollection();

            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();

            // Show MainWindow
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Add configuration from appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            services.AddSingleton<IConfiguration>(configuration);

            // Add DbContext (example, adjust to your context)
            services.AddSingleton<AppDbContext>();

            // Register repositories and services
            services.AddSingleton<IVapeRepository, VapeRepository>();
            services.AddSingleton<IVapeService, VapeService>();

            // Register ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<HomeVapeViewModel>();
            services.AddTransient<AddVapeViewModel>();

            // Register Views
            services.AddSingleton<MainWindow>();
        }
    }
}