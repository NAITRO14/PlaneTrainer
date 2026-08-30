using PlaneTrainer.Exeptions;
using PlaneTrainer.Models;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace PlaneTrainer.Services
{
    internal class UserDataService : IUserDataService
    {
        public CurUserProfile CurrentUser {  get; private set; }

        public void AddFlight(FlightData flight)
        {
            if (CurrentUser == null)
            {
                throw new UserNotFoundException("Вы не выполнили вход. Прогресс будт потерян.");
            }
            
            CurrentUser.AddFlight(flight);

            CurrentUser.Flights.Sort((a, b) => b.Time.CompareTo(a.Time));
            SaveUserData();
        }

        public void CreateEmptyUser(string _login, string _password, string _passAgain)
        {
            if (_password.Length < 6) throw new PasswordIsIncorrectException("Длинна пароля должна быть как минимум 6 символов");
            if (_password != _passAgain) throw new PasswordIsIncorrectException("Введенные пароли не совпадают");
            CurrentUser = new CurUserProfile()
            {
                Login = _login,
                Password = _password,
                Flights = new List<FlightData>(),
            };

            string profilePath = GetUsersFolder();
            profilePath = Path.Combine(profilePath, $"{CurrentUser.Login}.json");

            if (File.Exists(profilePath)) 
            {
                CurrentUser = null;
                throw new UserIsAlreadyExistsExeption("Пользователь с таким именем уже существует.");
            }

            SaveUserData();
        }

        public void QuitAccount()
        {
            SaveUserData();
            CurrentUser = null;
        }

        public void SaveUserData()
        {
            if (CurrentUser != null)
            {
                string profilePath = GetUsersFolder();
                profilePath = Path.Combine(profilePath, $"{CurrentUser.Login}.json");

                var json = JsonSerializer.Serialize(CurrentUser);

                

                File.WriteAllText(profilePath, json);
            }
            
        }

        public void ShowNeededMenu(INavigationService nav)
        {
            if (CurrentUser == null)
            {
                nav.NavigateTo<LoginViewModel>();
            }
            else
            {
                nav.NavigateTo<ProfileViewModel>();
            }
        }

        private string GetUsersFolder()
        {
            string basePath = AppDomain.CurrentDomain.BaseDirectory;

            string folder = Path.Combine(basePath, "Data", "Users");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            
            return folder;
        }
        public void Login(string login, string Pass)
        {
            string profile = Path.Combine(GetUsersFolder(), $"{login}.json");
            if (File.Exists(profile))
            {
                CurUserProfile tmpU = JsonSerializer.Deserialize<CurUserProfile>(File.ReadAllText(profile));
                if (tmpU.Password != Pass)
                {
                    throw new PasswordIsIncorrectException("Введен неверный пароль");
                }
                CurrentUser = tmpU;
            }
            else
            {
                throw new UserNotFoundException(login);
            }
            
        }
        public bool IsUserExists()
        {
            if (CurrentUser == null)
            {
                return false;
            }
            return true;
        }
    }
}
