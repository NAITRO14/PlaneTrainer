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
        private ShellViewModel Shell;

        private static NavigationService _instance;
        internal static NavigationService Instance 
        { 
            get
            {
                if (_instance == null)
                {
                    throw new InvalidOperationException("NavigationService not initialized. Call Inicialize() first.");
                }
                return _instance;
            }
            set => _instance = value;
        }

        public static void Inicialize(ShellViewModel shell)
        {
            if (_instance == null)
            {
                _instance = new NavigationService(shell);
            }
        }
        private NavigationService(ShellViewModel _shell)
        {
            Shell = _shell;
        }

        public void NavigateTo<T>() where T : ViewModelBase
        {
            var page = (T)Activator.CreateInstance(typeof(T));

            Shell.CurrentPage = page;
        }

        public void NavigateTo<T>(object parameter) where T : ViewModelBase
        {
            var page = (T)Activator.CreateInstance(typeof(T), parameter);

            Shell.CurrentPage = page;
        }

        public void NavigateTo<T>(object[] parametrs) where T : ViewModelBase
        {
            var page = (T)Activator.CreateInstance(typeof(T), parametrs);

            Shell.CurrentPage = page;
        }
    }
}
