using PlaneTrainer.Commands;
using PlaneTrainer.Models;
using PlaneTrainer.Services;
using PlaneTrainer.View;
using PlaneTrainer.VisualAdapters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace PlaneTrainer.ViewModels
{
    internal class PreviousFlightsViewModel : ViewModelBase
    {
        //комманды
        public ICommand ToMainPageCommand { get; set; }

        //==================================
        //==================================
        //==================================
        
        //сервисы
        private readonly INavigationService navigationService;
        private readonly IUserDataService userDataService;

        //==================================
        //==================================
        //==================================

        //Значения

        public CurUserProfile User { get; set; }
        public List<FlightsVisualAdapter> Flights { get; set; }

        //методы
        public PreviousFlightsViewModel(INavigationService nav, IUserDataService us)
        {
            Title = "Предыдущие полеты";

            ToMainPageCommand = new RelayCommand(ToMainPage);

            navigationService = nav;
            userDataService = us;

            User = userDataService.CurrentUser;

            Flights = new List<FlightsVisualAdapter>();
            foreach (var item in User.Flights)
            {
                Flights.Add(new FlightsVisualAdapter(item));
            }
        }

        public PreviousFlightsViewModel() 
        { 
            Title = "Предыдущие полеты";

        }

        //==================================
        //==================================
        //==================================

        //обработчики комманд
        private void ToMainPage(object parameter)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
