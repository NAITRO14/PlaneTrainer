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
        public ICommand ToMainPageCommand { get; set; }
        public PreviousFlightsViewModel()
        {
            Title = "Предыдущие полеты";
            ToMainPageCommand = new RelayCommand(ToMainPage);
        }
        private void ToMainPage(object parameter)
        {
            NavigationService.Instance.NavigateTo<MainViewModel>();
        }
    }
}
