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
        public ICommand ToFlightPageCommand { get; set; }
        public ICommand ToPreviousFlightsPageCommand { get; set; }

        private INavigationService _navigationService;

        //Methods
        public MainViewModel(INavigationService nav) 
        {
            Title = "Главная страница";
            ToFlightPageCommand = new RelayCommand(ToFlightPage);
            ToPreviousFlightsPageCommand = new RelayCommand(ToPreviousFlightsPage);

            _navigationService = nav;
        }
        private void ToFlightPage(object parametr)
        {
            _navigationService.NavigateTo<FlightSettingsViewModel>();
        }

        private void ToPreviousFlightsPage(object parametr)
        {
            _navigationService.NavigateTo<PreviousFlightsViewModel>();
        }
    }
}
