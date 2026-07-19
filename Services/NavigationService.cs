using Microsoft.Extensions.DependencyInjection;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal class NavigationService : INavigationService
    {
        private readonly ShellViewModel Shell;
        private readonly IServiceProvider Services;

        public NavigationService(ShellViewModel _shell, IServiceProvider services)
        {
            Shell = _shell;
            Services = services;
        }

        public void NavigateTo<T>() where T : ViewModelBase
        {
            var page = Services.GetRequiredService<T>();

            Shell.CurrentPage = page;
        }

        public void NavigateTo<T>(object parametr) where T : ViewModelBase
        {
            var page = ActivatorUtilities.CreateInstance<T>(Services, parametr);

            Shell.CurrentPage = page;
        }

        public void NavigateTo<T>(object[] parametrs) where T : ViewModelBase
        {
            var page = ActivatorUtilities.CreateInstance<T>(Services, parametrs);

            Shell.CurrentPage = page;
        }
    }
}
