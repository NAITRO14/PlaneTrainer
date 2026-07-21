using PlaneTrainer.Commands;
using PlaneTrainer.Models;
using PlaneTrainer.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;

//Идея будущего игры:
//чтобы заставлять игрока менять скорость, сверху будут лететь случайно блоки.
//чтобы заставлять игрока менять высоту, справа влево будут лететь блоки.

//блоки должны не просто беспорядочно лететь, экран разделится на части, которые будут сейчас активны(блоки тут летят)
//или неактивны(сейчас безопасны)
//диспетчеры будут предлогать высоту и скорость по местам, где сейчас безопаснее всего

namespace PlaneTrainer.ViewModels
{
    internal class FlightGameViewModel : ViewModelBase
    {
        //Сервисы
        private IGameTimerService TimerService;
        private readonly Random rand = new Random();
        private readonly INavigationService navigationService;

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
        public Diffs dif { get; private set; }
        public Plane plane { get; private set; }
        public CurFlightData flight {  get; private set; }

        //============================================
        //============================================
        //============================================

        //Комманды
        public ICommand BreakTheFlightCommand { get; set; }
        private ICommand PlaneTouchedCommand { get; set; }
        private ICommand GameIsOverCommand { get; set; }

        //============================================
        //============================================
        //============================================

        //Размеры приложения
        private double _menuBackgroundHeight;
        public double MenuBackgroundHeight
        {
            get => _menuBackgroundHeight;
            set => SetProperty(ref _menuBackgroundHeight, value);
        }
        private double _gameWidth = 800;
        public double GameWidth
        {
            get => _gameWidth;
            set => SetProperty(ref _gameWidth, value);
        }
        private double _gameHeight = 450;
        public double GameHeight
        {
            get => _gameHeight;
            set => SetProperty(ref _gameHeight, value);
        }

        //============================================
        //============================================
        //============================================

        //Методы
        public FlightGameViewModel(INavigationService nav, Diffs _dif, IGameTimerService timer)
        {
            Title = "Текущий полет";

            //Установка знаечний
            _obstacles = new ObservableCollection<Obstacle>();
            this.dif = _dif;
            SetFlightParams();
            plane = new Plane()
            {
                X = 10,
                Y = 327,
                H = GameWidth * 0.03,
                W = GameWidth * 0.03
            };
            navigationService = nav;
            

            //Команды
            BreakTheFlightCommand = new RelayCommand(BreakTheFlight);
            PlaneTouchedCommand = new RelayCommand(PlaneTouchedHandler);
            GameIsOverCommand = new RelayCommand(StopTheFlight);

            //Таймер
            TimerService = timer;
            TimerService.Interval = 100;
            TimerService.Tick += Tick;
            TimerService.Start();
        }

        

        //Основной игровой цикл
        private void Tick(object sender, EventArgs e)
        {
            UpdatePosition();
            CheckIfCrushed();

            flight.CurFootage += 5;

            //шанс 0.1, что препятствие появится
            int crt = rand.Next(0, 10);
            if (crt == 1)
            {
                double height = (rand.NextDouble() + 1) * GameHeight * 0.05;
                Obstacles.Add(new Obstacle()
                {
                    Width = (rand.NextDouble() + 1) * GameWidth * 0.05,
                    Height = height,
                    X = GameWidth,
                    Y = rand.Next(0, Convert.ToInt32(GameHeight - MenuBackgroundHeight - height)),
                    isActive = true,
                });
            }

            //Обновить позиции препятсвий
            foreach (var obstacle in Obstacles)
            {
                if (obstacle.X + obstacle.Width - 10 > 0)
                {
                    Debug.WriteLine($"Old: {obstacle.X}, New: {obstacle.X - 20}");
                    obstacle.X -= 5;
                    var first = Obstacles[0];
                }
                else
                {
                    obstacle.isActive = false;
                }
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
        private void UpdatePosition()
        {
            if (Keyboard.IsKeyDown(Key.Up))
            {
                if (plane.Y > 0)
                {
                    plane.Y -= 10;
                }
            }
            else if (Keyboard.IsKeyDown(Key.Down))
            {
                if (plane.Y + plane.H < GameHeight - MenuBackgroundHeight)
                {
                    plane.Y += 10;
                }
            }

            if (Keyboard.IsKeyDown(Key.Right))
            {
                if (plane.X + plane.W < GameWidth)
                {
                    plane.X += 10;
                }
            }
            else if (Keyboard.IsKeyDown(Key.Left))
            {
                if (plane.X > 0)
                {
                    plane.X -= 10;
                }
            }
        }

        //============================================

        //Вспомогательные методы(просто делегирующие)
        public void UpdateObjectsSize(double oldWidth, double oldHeight)
        {
            if (oldWidth != 0 && oldHeight != 0)
            {
                double PrevRatioX = plane.X / oldHeight;
                double PrevRatioY = plane.Y / oldWidth;

                plane.X = PrevRatioX * GameHeight;
                plane.Y = PrevRatioY * GameWidth;

                plane.H = GameWidth * 0.03;
                plane.W = GameWidth * 0.03;
            }

            foreach (var item in Obstacles)
            {
                item.Width = (rand.NextDouble() + 1) * GameWidth * 0.05;
                item.Height = (rand.NextDouble() + 1) * GameHeight * 0.05;

                double PrevRatioX = item.X / oldWidth;
                double PrevRatioY = item.Y / oldHeight;

                item.X = PrevRatioX * GameWidth;
                item.Y = PrevRatioY * GameHeight;
            }
        }
        private void CheckIfCrushed()
        {
            foreach (var obstacle in Obstacles)
            {
                if (plane.isTouched(obstacle))
                {
                    PlaneTouchedCommand.Execute(obstacle);
                }
            }
        }
        private void SetFlightParams()
        {
            int _footage = 0;

            switch (dif)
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

            flight = new CurFlightData()
            {
                Footage = _footage,
                CurFootage = 0,
            };
        }

        //============================================

        //Нужен только для конструтора в редакторе
        public FlightGameViewModel()
        {
            Title = "Текущий полет";
            BreakTheFlightCommand = new RelayCommand(BreakTheFlight);
        }

        //============================================

        //Обработчики комманд ICommand
        private void BreakTheFlight(object p)
        {
            navigationService.NavigateTo<MainViewModel>();
            TimerService.Stop();
        }
        private void StopTheFlight(object p)
        {
            MessageBox.Show("Touched!");
        }
        private void PlaneTouchedHandler(object p)
        {
            if (p is Obstacle)
            {
                GameIsOverCommand.Execute(true);
            }
        }

        

    }
}
