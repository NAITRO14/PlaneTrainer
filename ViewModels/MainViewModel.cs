using PlaneTrainer.Commands;
using PlaneTrainer.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlaneTrainer.ViewModels
{
    internal class MainViewModel : ViewModelBase
    {
        //комманды
        public ICommand ToFlightPageCommand { get; private set; }
        public ICommand ToPreviousFlightsPageCommand { get; private set; }
        public ICommand ToProfileCommand { get; private set; }

        //==================================
        //==================================
        //==================================

        //сервисы
        private INavigationService navigationService;
        private IUserDataService userDataService;

        //==================================
        //==================================
        //==================================

        //методы
        public MainViewModel(INavigationService nav, IUserDataService ud) 
        {
            Title = "Главная страница";
            ToFlightPageCommand = new RelayCommand(ToFlightPage);
            ToPreviousFlightsPageCommand = new RelayCommand(ToPreviousFlightsPage);
            ToProfileCommand = new RelayCommand(ToProfile);
            userDataService = ud;

            navigationService = nav;
        }

        public MainViewModel() { Title = "Главная страница"; }

        //==================================
        //==================================
        //==================================

        //обработчики комманд
        private void ToProfile(object obj)
        {
            userDataService.ShowNeededMenu(navigationService);
        }

        private void ToFlightPage(object parametr)
        {
            navigationService.NavigateTo<FlightSettingsViewModel>();
        }

        private void ToPreviousFlightsPage(object parametr)
        {
            navigationService.NavigateTo<PreviousFlightsViewModel>();
        }
    }
}
