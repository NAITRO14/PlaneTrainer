using PlaneTrainer.Commands;
using PlaneTrainer.Exeptions;
using PlaneTrainer.Models;
using PlaneTrainer.Services;
using System;
using System.Collections.ObjectModel;
using PlaneTrainer.VisualAdapters;
using System.Windows;
using System.Windows.Input;

namespace PlaneTrainer.ViewModels
{
    internal class FlightGameViewModel : ViewModelBase
    {
        //Сервисы
        private readonly IGameTimerService TimerService;
        private readonly Random rand = new Random();
        private readonly INavigationService navigationService;
        private readonly IUserDataService userDataService;
        private readonly DimensionsServise dimensionsServise;
        private readonly GameVariablesProviderService gameVariablesProviderService;

        public HeightAdapter HeightAdapter { get; private set; }

        //============================================
        //============================================
        //============================================

        //Значения
        private ObservableCollection<Obstacle> _obstacles;
        public ObservableCollection<Obstacle> Obstacles
        {
            get => _obstacles;
            set => SetProperty(ref _obstacles, value);
        }
        private Models.Environment env;
        private Dispatcher _dispatcher;
        public Dispatcher dispatcher 
        { 
            get => _dispatcher;
            private set => SetProperty(ref _dispatcher, value);
        }
        public Plane Plane { get; private set; }
        public CurFlightData Flight {  get; private set; }
        public InformationBox Information { get; private set; } = new InformationBox();

        //============================================

        //События
        public event EventHandler NeedToShowInformation;
        //public event EventHandler 

        //============================================

        //Размеры приложения


        //============================================
        //============================================
        //============================================

        //Комманды
        public ICommand BreakTheFlightCommand { get; set; }
        private ICommand PlaneTouchedCommand { get; set; }

        //============================================
        //============================================
        //============================================

        //Методы
        public FlightGameViewModel(INavigationService nav, Diffs _dif, IGameTimerService timer, IServiceProvider ser, IUserDataService us, DimensionsServise dims, GameVariablesProviderService vars)
        {
            Title = "Текущий полет";

            //Назначение сервисов
            navigationService = nav;
            TimerService = new WPFTimer();
            userDataService = us;
            dimensionsServise = dims;
            gameVariablesProviderService = vars;

            dimensionsServise.DisableResizeWindow();

            //Установка знаечний
            _obstacles = new ObservableCollection<Obstacle>();
            SetFlightParams(_dif);
            Plane = new Plane()
            {
                X = 10,
                Y = 327,
                H = dimensionsServise.ApplicationHeight * 0.03,
                W = dimensionsServise.ApplicationWidth * 0.03
            };
            env = new Models.Environment(timer, dims, vars, Flight.Dif);
            dispatcher = new Dispatcher(Plane, env, dims, Flight.Dif, vars);
            Flight.GameSpeed = 10;

            HeightAdapter = new HeightAdapter(Plane, dispatcher, dims);

            //Привязка событий
            dispatcher.NeedToCheckRecommendation += CheckIfFollowed;


            Flight.FlightEnded += env.EndTheFlight;
            Flight.FlightEnded += EndTheFlight;
            

            //Команды
            BreakTheFlightCommand = new RelayCommand(BreakTheFlight);
            PlaneTouchedCommand = new RelayCommand(PlaneTouchedHandler);

            //Таймер
            TimerService.Interval = 100;
            TimerService.Tick += Tick;
            TimerService.Start();
        }

        public FlightGameViewModel()
        {
            Title = "Текущий полет";
            BreakTheFlightCommand = new RelayCommand(BreakTheFlight);

            dispatcher = new Dispatcher();

            Plane = new Plane()
            {
                X = 0,
                Y = 0,
                H = 0,
                W = 0,
            };

            HeightAdapter = new HeightAdapter();
            Flight = new CurFlightData()
            {
                LeftFootage = 0
            };
        }

        private void EndTheFlight(object sender, EventArgs e)
        {
            try
            {
                TimerService.Stop();
                bool isLoose = Flight.CurFootage >= Flight.Footage;
                FlightData newRecord = new FlightData()
                {
                    FlightDistance = Flight.Footage,
                    CoveredDistance = Flight.CurFootage,
                    IsFinished = isLoose,
                    ScoreObtained = Flight.Score,
                    Difficulty = Flight.Dif,
                    Time = DateTime.Now,
                };
                userDataService.AddFlight(newRecord);
                MessageBox.Show($"Полет завершен. Очки: {Flight.Score}");
            }
            catch (UserNotFoundException ex)
            {
                MessageBox.Show(ex.Message);
            }
            navigationService.NavigateTo<MainViewModel>();

            dimensionsServise.EnableResizeWindow();
        }

        private void CheckIfFollowed(object sender, EventArgs e)
        {
            if (e is MyEventArgs.DispatcherEventArgs args)
            {
                if (args.WasRecommendationFollowed)
                {
                    Flight.Score += gameVariablesProviderService.GetScore(Flight.Dif, args.WasRecommendationFollowed);
                }
                else
                {
                    Flight.Score -= gameVariablesProviderService.GetScore(Flight.Dif, args.WasRecommendationFollowed);
                }

                Information.SourceOfMessage = args.WhatIsMessageAbout;
                Information.Message = args.Message;
                NeedToShowInformation?.Invoke(this, args);
            }
            else
            {
                throw new Exception("Переданы не те параметры события в CheckIfFollowed");
            }
            
        }

        //Нужен только для конструтора в редакторе
        

        //Основной игровой цикл
        private void Tick(object sender, EventArgs e)
        {
            UpdatePosition();
            CheckIfCrushed();
            TryToSpawnObstacles();
            UpdateObstacles();

            HeightAdapter.UpdateHeights();
        }

        private void UpdateObstacles()
        {
            //Обновить позиции препятсвий
            foreach (var obstacle in Obstacles)
            {
                obstacle.OnTick(Flight.GameSpeed, dimensionsServise);
            }

            //Удалить ушедшие
            for (var i = 0; i < Obstacles.Count; i++)
            {
                if (!Obstacles[i].isActive)
                {
                    Obstacles.Remove(Obstacles[i]);
                }
            }
        }

        private void TryToSpawnObstacles()
        {
            if (!Flight.CanObsBeSpawned) return;

            double height = (rand.NextDouble() + 1) * dimensionsServise.ApplicationHeight * 0.05;
            double width = (rand.NextDouble() + 1) * dimensionsServise.ApplicationWidth * 0.05;

            //шанс 0.1, что препятствие появится
            int crt = rand.Next(0, 5);
            if (crt == 1)
            {            
                Obstacle obs = new Obstacle()
                {
                    Width = width,
                    Height = height,
                    Orientation = 'H',
                    isActive = true,
                };
                env.GetObstaclePos(obs);

                Obstacles.Add(obs);
            }

            if(crt == 2)
            {
                Obstacle obs = new Obstacle()
                {
                    Width = width,
                    Height = height,
                    Orientation = 'V',
                    isActive = true,
                };
                env.GetObstaclePos(obs);

                Obstacles.Add(obs);
            }
        }

        private void UpdatePosition()
        {
            if (Keyboard.IsKeyDown(Key.Up))
            {
                if (Plane.Y > 0)
                {
                    Plane.Y -= Flight.GameSpeed * 1.5;
                }
            }
            else if (Keyboard.IsKeyDown(Key.Down))
            {
                if (Plane.Y + Plane.H < dimensionsServise.ApplicationHeight - dimensionsServise.FlightInformationBorderHeight*1.55)
                {
                    Plane.Y += Flight.GameSpeed * 1.5;
                }
            }

            if (Keyboard.IsKeyDown(Key.Right))
            {
                if (Plane.X + Plane.W < dimensionsServise.ApplicationWidth)
                {
                    Plane.X += Flight.GameSpeed * 1.5;
                }
            }
            else if (Keyboard.IsKeyDown(Key.Left))
            {
                if (Plane.X > 0)
                {
                    Plane.X -= Flight.GameSpeed * 1.5;
                }
            }

            if (Plane.X > dimensionsServise.ApplicationWidth * 0.2 && Plane.X <= dimensionsServise.ApplicationWidth * 0.4)
            {
                Flight.GameSpeed = 8;
            }
            else if (Plane.X > dimensionsServise.ApplicationWidth * 0.4 && Plane.X <= dimensionsServise.ApplicationWidth * 0.6)
            {
                Flight.GameSpeed = 9;
            }
            else if (Plane.X > dimensionsServise.ApplicationWidth * 0.6 && Plane.X <= dimensionsServise.ApplicationWidth * 0.8)
            {
                Flight.GameSpeed = 13;
            }
            else if (Plane.X > dimensionsServise.ApplicationWidth * 0.8)
            {
                Flight.GameSpeed = 14;
            }
            else
            {
                Flight.GameSpeed = 5;
            }

            Flight.CurFootage += Flight.GameSpeed;
        }

        //============================================

        //Вспомогательные методы(просто делегирующие)
        public void setMenuBarSizeFromView(double Height)
        {
            dimensionsServise.FlightInformationBorderHeight = Height;
        }
        private void CheckIfCrushed()
        {
            foreach (var obstacle in Obstacles)
            {
                if (Plane.isTouched(obstacle))
                {
                    PlaneTouchedCommand.Execute(obstacle);
                }
            }
        }
        private void SetFlightParams(Diffs _dif)
        {
            int _footage = 0;

            switch (_dif)
            {
                case Diffs.Easy:
                    {
                        _footage = 2000;
                        break;
                    }
                case Diffs.Normal:
                    {
                        _footage = 3500;
                        break;
                    }
                case Diffs.Hard:
                    {
                        _footage = 5000;
                        break;
                    }
            }

            Flight = new CurFlightData()
            {
                Footage = _footage,
                CurFootage = 0,
                Dif = _dif,
            };
        }

        //============================================

        //Обработчики комманд
        private void BreakTheFlight(object p)
        {
            TimerService.Stop();
            env.StopTimer();

            MessageBoxResult res;
            if (userDataService.IsUserExists())
            {
                res = MessageBox.Show("Если вы прервете полет, он все равно отобразится в таблице как незавершенный, прервать?", "Вы уверены?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            }
            else
            {
                res = MessageBox.Show("Вы уверены, что хотите прервать полет?", "Вы уверены?", MessageBoxButton.YesNo, MessageBoxImage.Question);
            }

            switch (res)
            {
                case MessageBoxResult.Yes:
                    {
                        navigationService.NavigateTo<MainViewModel>();
                        Flight.StopThisFlight();
                        break;
                    }
                case MessageBoxResult.No:
                    {
                        TimerService.Start();
                        env.StartTimer();
                        break;
                    }
            }
        }
        private void PlaneTouchedHandler(object p)
        {
            if (p is Obstacle)
            {
                MessageBox.Show("Вы коснулись препятсвия. Проигрыш!");
                Flight.StopThisFlight();
            }
        }
    }
}
