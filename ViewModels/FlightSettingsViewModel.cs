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
        private Diffs dif {  get; set; }
        public ICommand ToMainPageCommand { get; set; }
        public ICommand StartTheFlightCommand {  get; set; }
        public ICommand ChangeDifficultyCommand {  get; set; }

        private INavigationService _navigationService;

        public FlightSettingsViewModel(INavigationService nav) 
        { 
            Title = "Настройка полета"; 
            ToMainPageCommand = new RelayCommand(ToMainPage);
            StartTheFlightCommand = new RelayCommand(StartTheFlight);
            ChangeDifficultyCommand = new RelayCommand(ChangeDifficulty);

            _navigationService = nav;
        }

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
            var timer = new WPFTimer();
            var parameters = new object[] { dif, timer };

            _navigationService.NavigateTo<FlightGameViewModel>(parameters);
        }

        private void ToMainPage(object parameter)
        {
            _navigationService.NavigateTo<MainViewModel>();
        }
    }
}
