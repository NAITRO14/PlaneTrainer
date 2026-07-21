using PlaneTrainer.Commands;
using PlaneTrainer.Services;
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
        private INavigationService navigationService;

        //==================================
        //==================================
        //==================================

        //методы
        public PreviousFlightsViewModel(INavigationService nav)
        {
            Title = "Предыдущие полеты";

            ToMainPageCommand = new RelayCommand(ToMainPage);
            navigationService = nav;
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
