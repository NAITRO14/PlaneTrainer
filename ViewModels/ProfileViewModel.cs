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
        public CurUserProfile Profile { get; private set; }

        public ICommand ToMainPageCommand { get; private set; }

        private INavigationService navigationService;
        private IUserDataService userDataService;
        public ProfileViewModel(INavigationService nav, IUserDataService user)
        {
            Title = "Профиль текущего пользователя";

            navigationService = nav;
            userDataService = user;
            Profile = userDataService.CurrentUser;

            ToMainPageCommand = new RelayCommand(ToMainPage);
        }

        private void ToMainPage(object obj)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
