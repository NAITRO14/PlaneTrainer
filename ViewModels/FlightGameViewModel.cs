using PlaneTrainer.Commands;
using PlaneTrainer.Models;
using PlaneTrainer.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Media3D;

namespace PlaneTrainer.ViewModels
{
    internal class FlightGameViewModel : ViewModelBase
    {
        private ObservableCollection<Obstacle> _obstacles = new ObservableCollection<Obstacle>();
        public ObservableCollection<Obstacle> Obstacles
        {
            get => _obstacles;
            set => SetProperty(ref _obstacles, value);
        }
        public Diffs dif {  get; set; }

        //============================================
        //============================================
        //============================================

        //Комманды
        public ICommand BreakTheFlightCommand { get; set; }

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

        //Самолетик
        //X
        private double _planeX = 10;
        public double PlaneX 
        {
            get => _planeX;
            set
            {
                SetProperty(ref _planeX, value);
            }
        }

        //Y
        private double _planeY = 327;
        public double PlaneY
        {
            get => _planeY;
            set
            {
                SetProperty(ref _planeY, value);
            }
        }

        //W
        private double _planeW;
        public double PlaneW
        {
            get => _planeW;
            set
            {
                SetProperty(ref _planeW, value);
            }
        }

        //H
        private double _planeH;
        public double PlaneH
        {
            get => _planeH;
            set
            {
                SetProperty(ref _planeH, value);
            }
        }

        //============================================
        //============================================
        //============================================

        private IGameTimerService TimerService;
        private Random rand = new Random();

        //Методы
        public FlightGameViewModel(Diffs dif, IGameTimerService timer)
        {
            Title = "Текущий полет";
            BreakTheFlightCommand = new RelayCommand(BreakTheFlight);

            TimerService = timer;
            TimerService.Interval = 100;
            TimerService.Tick += Tick;
            TimerService.Start();

            this.dif = dif;

            //Базовая установка размеров
            PlaneH = GameWidth * 0.03;
            PlaneW = GameWidth * 0.03;
        }
        public void UpdateObjectsSize(double oldWidth, double oldHeight)
        {
            if (oldWidth != 0 && oldHeight != 0)
            {
                double PrevRatioX = PlaneX / oldHeight;
                double PrevRatioY = PlaneY / oldWidth;

                PlaneX = PrevRatioX * GameHeight;
                PlaneY = PrevRatioY * GameWidth;

                PlaneH = GameWidth * 0.03;
                PlaneW = GameWidth * 0.03;
            }

            foreach (var item in Obstacles)
            {
                item.Width = (rand.NextDouble() + 1) * GameWidth * 0.05;
                item.Height = (rand.NextDouble() + 1) * GameHeight * 0.05;

                double PrevRatioX = item.X / oldWidth; 
                double PrevRatioY = item.Y / oldHeight;

                item.X = PrevRatioX * (GameWidth);
                item.Y = PrevRatioY * (GameHeight);
            }
        }

        //Нужен только для конструтора в редакторе
        public FlightGameViewModel()
        {
            Title = "Текущий полет";
            BreakTheFlightCommand = new RelayCommand(BreakTheFlight);
        }

        //Приватные методы
        private void UpdatePosition()
        {
            if (Keyboard.IsKeyDown(Key.Up))
            {
                if (PlaneY > 0)
                {
                    PlaneY -= 10;
                }
            }
            else if (Keyboard.IsKeyDown(Key.Down))
            {
                if (PlaneY + PlaneH < GameHeight - MenuBackgroundHeight)
                {
                    PlaneY += 10;
                }
            }

            if (Keyboard.IsKeyDown(Key.Right))
            {
                if (PlaneX + PlaneW < GameWidth)
                {
                    PlaneX += 10;
                }
            }
            else if (Keyboard.IsKeyDown(Key.Left))
            {
                if (PlaneX > 0)
                {
                    PlaneX -= 10;
                }
            }
        }
        private void Tick(object sender, EventArgs e)
        {
            UpdatePosition();

            //шанс 0.2, что препятствие появится
            int crt = rand.Next(0, 10);
            if (crt == 1)
            {
                Obstacles.Add(new Obstacle()
                {
                    X = GameWidth,
                    Y = rand.Next(0, Convert.ToInt32(GameHeight)),
                    Width = (rand.NextDouble() + 1) * GameWidth * 0.05,
                    Height = (rand.NextDouble() + 1) * GameHeight * 0.05,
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
        private void BreakTheFlight(object p)
        {
            NavigationService.Instance.NavigateTo<MainViewModel>();
        }

    }
}
