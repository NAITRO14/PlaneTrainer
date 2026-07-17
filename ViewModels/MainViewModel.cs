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

        //Methods
        public MainViewModel() 
        {
            Title = "Главная страница";
            ToFlightPageCommand = new RelayCommand(ToFlightPage);
            ToPreviousFlightsPageCommand = new RelayCommand(ToPreviousFlightsPage);
        }
        private void ToFlightPage(object parametr)
        {
            NavigationService.Instance.NavigateTo<FlightSettingsViewModel>();
        }

        private void ToPreviousFlightsPage(object parametr)
        {
            NavigationService.Instance.NavigateTo<PreviousFlightsViewModel>();
        }
    }
}
