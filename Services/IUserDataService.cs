using PlaneTrainer.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal interface IUserDataService
    {
        CurUserProfile CurrentUser { get; }
        void LoadUserData(string Login);
        void AddFlight(FlightData record);
        void SaveUserData();
        void ShowNeededMenu(INavigationService nav);
        void QuitAccount();
        void CreateEmptyUser(string _login, string _password, string _passAgain);
        void Login(string login, string password);

        bool IsUserExists();
    }
}
