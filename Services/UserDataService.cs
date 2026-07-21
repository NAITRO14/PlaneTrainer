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
            CurrentUser.AddFlight(flight);
        }

        public void CreateEmptyUser(string _login, string _password)
        {
            if (CurrentUser != null)
            {
                var res = MessageBox.Show("Сессия активна. Продолжить создание нового аккаунта?", "Создание нового порльзователя", MessageBoxButton.YesNo, MessageBoxImage.Asterisk);
                if (res == MessageBoxResult.No) return;
            }

            SaveUserData();

            CurrentUser = new CurUserProfile()
            {
                Login = _login,
                Password = _password,
                Flights = new List<FlightData>(),
            };

            SaveUserData();
            MessageBox.Show($"Новый пользователь успешно зарегистрирован!");
        }

        public void QuitAccount()
        {
            SaveUserData();
            CurrentUser = null;
        }

        public void LoadUserData(string Login)
        {
            CurrentUser = JsonSerializer.Deserialize<CurUserProfile>(File.ReadAllText($"{Login}.json"));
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
                CurrentUser = JsonSerializer.Deserialize<CurUserProfile>(File.ReadAllText(profile));
            }
            else
            {
                MessageBox.Show("Пользователь не найден!");
            }

        }
    }
}
