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
    internal class LoginViewModel : ViewModelBase
    {
        //Комманды
        public ICommand ToMainPageCommand { get; private set; }
        public ICommand ToRegisterPageCommand {  get; private set; }

        private INavigationService navigationService;

        //==================================
        //==================================
        //==================================

        //Конструкторы
        public LoginViewModel() { }
        
        public LoginViewModel(INavigationService nav)
        {
            Title = "Вход в аккаунт";

            ToMainPageCommand = new RelayCommand(ToMainViewPage);
            ToRegisterPageCommand = new RelayCommand(ToRegisterPage);
            navigationService = nav;
        }

        //==================================
        //==================================
        //==================================

        //Методы
        private void ToRegisterPage(object obj)
        {
            navigationService.NavigateTo<RegisterViewModel>();
        }

        private void ToMainViewPage(object obj)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
