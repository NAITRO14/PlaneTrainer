using Microsoft.Extensions.DependencyInjection;
using PlaneTrainer.Services;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace PlaneTrainer
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public IServiceProvider serviceProvider {  get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            RegisterServices(services);

            serviceProvider = services.BuildServiceProvider();

            var Shell = serviceProvider.GetRequiredService<ShellViewModel>();

            var navigator = serviceProvider.GetRequiredService<INavigationService>();
            navigator.NavigateTo<MainViewModel>();

            var mainWindow = new MainWindow(serviceProvider) { DataContext = Shell };
            MainWindow.Show();
        }

        private void RegisterServices(ServiceCollection services)
        {
            services.AddSingleton<ShellViewModel>();
            services.AddSingleton<INavigationService,  NavigationService>();
            services.AddSingleton<IUserDataService, UserDataService>();
            services.AddSingleton<DimensionsServise>();
            services.AddSingleton<GameVariablesProviderService>();
            services.AddTransient<IGameTimerService, WPFTimer>();
            services.AddTransient<Models.Environment>();

            services.AddTransient<MainViewModel>();
            services.AddTransient<FlightSettingsViewModel>();
            services.AddTransient<FlightGameViewModel>();
            services.AddTransient<PreviousFlightsViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegisterViewModel>();
            services.AddTransient<ProfileViewModel>();
        }
    }
}
