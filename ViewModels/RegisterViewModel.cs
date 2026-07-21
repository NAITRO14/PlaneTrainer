using PlaneTrainer.Commands;
using PlaneTrainer.Models;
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

    internal class tmpUserData : CurUserProfile
    {
        public string PasswordAgain {  get; set; }

        public tmpUserData() { }
    }

    internal class RegisterViewModel : ViewModelBase
    {
        //Сервисы
        private INavigationService navigationService;
        private IUserDataService userDataService;

        //==================================
        //==================================
        //==================================

        //Комманды
        public ICommand ToMainPageCommand { get; private set; }
        public ICommand ToLoginMenuCommand { get; private set; }
        public ICommand RegisterUserCommand { get; private set; }

        //==================================
        //==================================
        //==================================

        //Значения
        public tmpUserData tmpUser { get; private set; }

        //==================================
        //==================================
        //==================================

        //Конструкторы
        public RegisterViewModel()
        {

        }
        public RegisterViewModel(INavigationService nav, IUserDataService user)
        {
            Title = "Зарегистрировать новый аккаунт";

            navigationService = nav;
            userDataService = user;

            ToMainPageCommand = new RelayCommand(ToMainPage);
            ToLoginMenuCommand = new RelayCommand(ToLoginPage);
            RegisterUserCommand = new RelayCommand(RegisterUser);

            tmpUser = new tmpUserData();
        }

        //==================================
        //==================================
        //==================================

        //Методы
        private void RegisterUser(object obj)
        {
            if (string.IsNullOrEmpty(tmpUser.Login) ||
                string.IsNullOrEmpty(tmpUser.Password) ||
                string.IsNullOrEmpty(tmpUser.PasswordAgain))
            {
                MessageBox.Show($"Все поля должны быть заполнены!"); return;
            }

            if (tmpUser.Password != tmpUser.PasswordAgain)
            {
                MessageBox.Show($"Пароли не совпадают!"); return;
            }

            userDataService.CreateEmptyUser(tmpUser.Login, tmpUser.Password);

        }
        private void ToLoginPage(object obj)
        {
            navigationService.NavigateTo<LoginViewModel>();
        }
        private void ToMainPage(object obj)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
