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
    enum Diffs
    {
        Easy,
        Normal,
        Hard,
    }

    internal class FlightSettingsViewModel : ViewModelBase
    {
        //комманды
        public ICommand ToMainPageCommand { get; set; }
        public ICommand StartTheFlightCommand {  get; set; }
        public ICommand ChangeDifficultyCommand {  get; set; }

        //==================================
        //==================================
        //==================================

        //сервисы
        private readonly INavigationService navigationService;
        private readonly IUserDataService userDataService;

        //==================================
        //==================================
        //==================================

        //значения
        private Diffs dif { get; set; }

        //==================================
        //==================================
        //==================================

        //методы
        public FlightSettingsViewModel(INavigationService nav, IUserDataService us) 
        { 
            Title = "Настройка полета"; 
            ToMainPageCommand = new RelayCommand(ToMainPage);
            StartTheFlightCommand = new RelayCommand(StartTheFlight);
            ChangeDifficultyCommand = new RelayCommand(ChangeDifficulty);

            navigationService = nav;
            userDataService = us;
        }

        //==================================
        //==================================
        //==================================

        //обработчики комманд
        private void ChangeDifficulty(object p)
        {
            switch (Convert.ToInt32(p))
            {
                case 1:
                    {
                        dif = Diffs.Easy;
                        break;
                    }
                case 2:
                    {
                        dif = Diffs.Normal;
                        break;
                    }
                case 3:
                    {
                        dif = Diffs.Hard;
                        break;
                    }
            }
            MessageBox.Show($"Difficulty is {dif}");
        }
        private void StartTheFlight(object p)
        {
            if (!userDataService.IsUserExists())
            {
                //var res = MessageBox.Show("Вход в аккаунт", "Вы не вошли в аккаунт. Если вы не войдете, то ваш прогресс не сохранится, желаете войти?", MessageBoxButton.YesNo, MessageBoxImage.Question);

                //switch (res)
                //{
                //    case 
                //}
            }
            var timer = new WPFTimer();
            var parameters = new object[] { dif, timer };

            navigationService.NavigateTo<FlightGameViewModel>(parameters);
        }
        private void ToMainPage(object p)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
