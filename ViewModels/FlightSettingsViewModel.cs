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
using System.Windows.Media;
using System.Windows.Media.Animation;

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
        private readonly GameVariablesProviderService gameVariablesProviderService;
        public DimensionsServise dimensionsServise { get; private set; }

        //==================================
        //==================================
        //==================================

        //значения
        private Diffs dif { get; set; }

        private string _TMPTEXT;
        public DifficultyTipMpdel Tip { get; set; }

        //==================================
        //==================================
        //==================================

        //методы
        public FlightSettingsViewModel() { }
        public FlightSettingsViewModel(INavigationService nav, IUserDataService us, DimensionsServise dims, GameVariablesProviderService vars) 
        { 
            Title = "Настройка полета"; 
            ToMainPageCommand = new RelayCommand(ToMainPage);
            StartTheFlightCommand = new RelayCommand(StartTheFlight);
            ChangeDifficultyCommand = new RelayCommand(ChangeDifficulty);

            navigationService = nav;
            userDataService = us;
            dimensionsServise = dims;
            gameVariablesProviderService = vars;

            Tip = new DifficultyTipMpdel();
        }

        public void ChangeTipText(Diffs dif)
        {

            

            Tip.DifText = gameVariablesProviderService.GetDifficultyText(dif);

            Tip.TimeToReachPoint = Convert.ToString(gameVariablesProviderService.GetUpdateEnvTime(dif) / 1000);

            Tip.ScorePerFollow = Convert.ToString(gameVariablesProviderService.GetScore(dif, true));

            Tip.Distance = Convert.ToString(gameVariablesProviderService.GetDistance(dif));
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
        }
        private void StartTheFlight(object p)
        {
            var timer = new WPFTimer();
            var parameters = new object[] { dif, timer };
            if (!userDataService.IsUserExists())
            {
                var res = MessageBox.Show("Вы не вошли в аккаунт. Если вы не войдете, то ваш прогресс не сохранится, желаете войти?", "Вход в аккаунт", MessageBoxButton.YesNoCancel, MessageBoxImage.Question);

                switch (res)
                {
                    case MessageBoxResult.Yes:
                        {
                            navigationService.NavigateTo<LoginViewModel>();
                            break;
                        }
                    case MessageBoxResult.No:
                        {
                            navigationService.NavigateTo<FlightGameViewModel>(parameters);
                            break;
                        }
                }
            }
            else
            {
                navigationService.NavigateTo<FlightGameViewModel>(parameters);
            }
            

            
        }
        private void ToMainPage(object p)
        {
            navigationService.NavigateTo<MainViewModel>();
        }
    }
}
