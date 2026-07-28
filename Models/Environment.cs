using PlaneTrainer.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PlaneTrainer.Models
{
    internal class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public double Distance(Point other)
        {
            if (other == null)
                throw new ArgumentNullException(nameof(other));

            double dx = X - other.X;
            double dy = Y - other.Y;

            return Math.Sqrt(dx * dx + dy * dy);
        }
    }

    internal class SafeZone
    {
        public Point Start { get; set; }
        public Point End { get; set; }

        public bool isInSafeZone(Point p)
        {
            if (p.Y > Start.Y && p.Y < End.Y 
                || p.X > Start.X && p.X < End.X)
            {
                return true;
            }
            return false;
        }
    }

    internal class Environment
    {
        //События
        public EventHandler EnvironmentChanged;

        //Значения
        private Random rand = new Random();
        public SafeZone sf {  get; private set; }
        //Сервисы
        private IGameTimerService timer;


        public Environment(IGameTimerService t)
        {
            timer = t;
            timer.Interval = 20_000;
            timer.Tick += UpdateZones;
            timer.Start();

            sf = new SafeZone();

            UpdateZones(null, null);
        }

        private void UpdateZones(object sender, EventArgs e)
        { 
            Debug.WriteLine("Updated Zone");
            Point start = new Point();
            Point end = new Point();

            start.X = rand.Next(0, Convert.ToInt32(MainWindow.myWidth));
            end.X = rand.Next(Convert.ToInt32(start.X), Convert.ToInt32(MainWindow.myWidth));

            start.Y = rand.Next(0, Convert.ToInt32(MainWindow.myHeight));
            end.Y = rand.Next(Convert.ToInt32(start.Y), Convert.ToInt32(MainWindow.myHeight));

            while (end.X - start.X < MainWindow.myWidth * 0.3 || end.X - start.X > MainWindow.myWidth * 0.4 || end.X > MainWindow.myWidth)
            {
                start.X = rand.Next(0, Convert.ToInt32(MainWindow.myWidth));
                end.X = rand.Next(Convert.ToInt32(start.X), Convert.ToInt32(MainWindow.myWidth));
            }

            while (end.Y - start.Y < MainWindow.myHeight * 0.3 || end.Y - start.Y > MainWindow.myHeight * 0.4 || end.Y > MainWindow.myHeight - MainWindow.myHeight * 0.2)
            {
                start.Y = rand.Next(0, Convert.ToInt32(MainWindow.myHeight));
                end.Y = rand.Next(Convert.ToInt32(start.Y), Convert.ToInt32(MainWindow.myHeight));
            }

            sf.Start = start;
            sf.End = end;

            EnvironmentChanged?.Invoke(this, EventArgs.Empty);
            Debug.WriteLine($"XS {start.X} | XE {end.X} | YS {start.Y} | YE {end.Y}");
            //MessageBox.Show($"XS {start.X} | XE {end.X} | YS {start.Y} | YE {end.Y}");
        }

        public Point GetObstaclePos(Obstacle obs)
        {
            Point tmp = new Point();

            switch (obs.Orientation)
            {
                case 'H':
                    {
                        tmp.X = MainWindow.myWidth;
                        tmp.Y = rand.Next(0, Convert.ToInt32(MainWindow.myHeight));

                        while(ObstacleOverlapsSafeZone(obs, tmp.X, tmp.Y))
                        {
                            tmp.Y = rand.Next(0, Convert.ToInt32(MainWindow.myHeight));
                        }
                        break;
                    }
                case 'V':
                    {
                        tmp.X = rand.Next(0, Convert.ToInt32(MainWindow.myWidth));
                        tmp.Y = 0 - obs.Height;

                        while (ObstacleOverlapsSafeZone(obs, tmp.X, tmp.Y))
                        {
                            tmp.X = rand.Next(0, Convert.ToInt32(MainWindow.myWidth));
                        }
                        break;
                    }
            }

            obs.X = tmp.X; 
            obs.Y = tmp.Y;
            Debug.WriteLine($"Object spawned at: X {tmp.X} | Y {tmp.Y}");

            return tmp;
        }

        private bool ObstacleOverlapsSafeZone(Obstacle obs, double x, double y)
        {
            // Проверяем все углы объекта
            Point[] corners = new Point[]
            {
                new Point() { X = x, Y = y },
                new Point() { X = x + obs.Width, Y = y },
                new Point() { X = x, Y = y + obs.Height },
                new Point() { X = x + obs.Width, Y = y + obs.Height }
            };

            return corners.Any(c => sf.isInSafeZone(c));
        }

        internal void EndTheFlight(object sender, EventArgs e)
        {
            timer.Stop();
        }
    }
}
