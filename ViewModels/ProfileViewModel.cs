using PlaneTrainer.Commands;
using PlaneTrainer.Models;
using PlaneTrainer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace PlaneTrainer.ViewModels
{
    internal class ProfileViewModel : ViewModelBase
    {
        //Комманды
        public ICommand ToMainPageCommand { get; private set; }
        public ICommand LogoutCommand { get; private set; }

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
        public CurUserProfile Profile { get; private set; }
        public ProfileViewModel(INavigationService nav, IUserDataService user)
        {
            Title = "Профиль текущего пользователя";

            navigationService = nav;
            userDataService = user;

            Profile = userDataService.CurrentUser;

            ToMainPageCommand = new RelayCommand(ToMainPage);
            LogoutCommand = new RelayCommand(Logout);
        }

        public ProfileViewModel()
        {
            Title = "Профиль текущего пользователя";
            Profile = new CurUserProfile();
            Profile.Login = "Имя пользователя";
            Profile.Password = "Пароль";
        }

        //==================================
        //==================================
        //==================================

        //Обработчики комманд
        private void Logout(object obj)
        {
            userDataService.QuitAccount();
            navigationService.NavigateTo<MainViewModel>();
        }
        private void ToMainPage(object obj)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
