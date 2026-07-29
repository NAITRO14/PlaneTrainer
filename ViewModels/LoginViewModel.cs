using PlaneTrainer.Commands;
using PlaneTrainer.Exeptions;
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

        //==================================
        //==================================
        //==================================

        //Сервисы
        private INavigationService navigationService;
        private IUserDataService userDataService;

        //==================================
        //==================================
        //==================================

        //Значения
        public tmpUserData tmpUser { get; private set; }

        //==================================
        //==================================
        //==================================

        //методы
        public LoginViewModel() { }
        
        public LoginViewModel(INavigationService nav, IUserDataService user)
        {
            Title = "Вход в аккаунт";

            tmpUser = new tmpUserData()
            {
                Login = "Логин",
                Password = "Пароль",
                PasswordAgain = "Подтверждение пароля",
            };

            ToMainPageCommand = new RelayCommand(ToMainViewPage);
            ToRegisterPageCommand = new RelayCommand(ToRegisterPage);
            LoginCommand = new RelayCommand(Login);

            navigationService = nav;
            userDataService = user;
        }

        //==================================
        //==================================
        //==================================

        //обработчики комманд
        private void Login(object obj)
        {
            try
            {
                userDataService.Login(tmpUser.Login, tmpUser.Password);
                navigationService.NavigateTo<MainViewModel>();
                MessageBox.Show($"Выполнен вход как {tmpUser.Login}");
            }
            catch (UserNotFoundException e)
            {
                MessageBox.Show($"Не удалось найти пользователя с именем {e.Message}");
            }
            catch (PasswordIsIncorrectException e)
            {
                MessageBox.Show(e.Message);
            }
        }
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
