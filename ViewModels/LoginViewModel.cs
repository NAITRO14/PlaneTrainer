using PlaneTrainer.Commands;
using PlaneTrainer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PlaneTrainer.ViewModels
{
    internal class LoginViewModel : ViewModelBase
    {
        //Комманды
        public ICommand ToMainPageCommand { get; private set; }
        public ICommand ToRegisterPageCommand {  get; private set; }
        public ICommand LoginCommand { get; private set; }

        //Сервисы
        private INavigationService navigationService;
        private IUserDataService userDataService;


        //Значения
        public tmpUserData tmpUser { get; private set; }


        //==================================
        //==================================
        //==================================

        //Конструкторы
        public LoginViewModel() { }
        
        public LoginViewModel(INavigationService nav, IUserDataService user)
        {
            Title = "Вход в аккаунт";

            tmpUser = new tmpUserData();

            ToMainPageCommand = new RelayCommand(ToMainViewPage);
            ToRegisterPageCommand = new RelayCommand(ToRegisterPage);
            LoginCommand = new RelayCommand(Login);

            navigationService = nav;
            userDataService = user;
        }

        private void Login(object obj)
        {
            userDataService.Login(tmpUser.Login, tmpUser.Password);

            MessageBox.Show($"Выполнен вход как {tmpUser.Login}");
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
