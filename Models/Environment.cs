using PlaneTrainer.MyEventArgs;
using PlaneTrainer.Services;
using PlaneTrainer.ViewModels;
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
        private readonly Random rand = new Random();
        private bool IsProgramJustStarted = true;
        private Diffs difficulty;
        public SafeZone sf {  get; private set; }

        //Сервисы
        private readonly IGameTimerService timer;
        private readonly DimensionsServise dimensionsServise;
        private readonly GameVariablesProviderService gameVariablesProviderService;

        public Environment(IGameTimerService t, DimensionsServise dims, GameVariablesProviderService vars, Diffs dif)
        {
            dimensionsServise = dims;
            gameVariablesProviderService = vars;
            timer = t;

            difficulty = dif;

            timer.Interval = gameVariablesProviderService.GetUpdateEnvTime(dif);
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

            SetStartEnd(start, end);

            sf.Start = start;
            sf.End = end;

            EnvironmentChanged?.Invoke(this, new EnvironmentEventArgs() { IsProgramJustStarted = this.IsProgramJustStarted});

            if(IsProgramJustStarted) IsProgramJustStarted = false; 
        }

        private void SetStartEnd(Point start, Point end)
        {
            start.X = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationWidth));
            end.X = rand.Next(Convert.ToInt32(start.X), Convert.ToInt32(dimensionsServise.ApplicationWidth));

            start.Y = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationHeight));
            end.Y = rand.Next(Convert.ToInt32(start.Y), Convert.ToInt32(dimensionsServise.ApplicationHeight));

            while (end.X - start.X < dimensionsServise.ApplicationWidth * 0.3 || end.X - start.X > dimensionsServise.ApplicationWidth * 0.4 || end.X > dimensionsServise.ApplicationWidth)
            {
                start.X = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationWidth));
                end.X = rand.Next(Convert.ToInt32(start.X), Convert.ToInt32(dimensionsServise.ApplicationWidth));
            }

            while (end.Y - start.Y < dimensionsServise.ApplicationHeight * 0.3 || end.Y - start.Y > dimensionsServise.ApplicationHeight * 0.4 || end.Y > dimensionsServise.ApplicationHeight - dimensionsServise.ApplicationHeight * 0.2)
            {
                start.Y = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationHeight));
                end.Y = rand.Next(Convert.ToInt32(start.Y), Convert.ToInt32(dimensionsServise.ApplicationHeight));
            }

        }

        public Point GetObstaclePos(Obstacle obs)
        {
            Point tmp = new Point();

            switch (obs.Orientation)
            {
                case 'H':
                    {
                        tmp.X = dimensionsServise.ApplicationWidth;
                        tmp.Y = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationHeight));

                        while(ObstacleOverlapsSafeZone(obs, tmp.X, tmp.Y))
                        {
                            tmp.Y = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationHeight));
                        }
                        break;
                    }
                case 'V':
                    {
                        tmp.X = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationWidth));
                        tmp.Y = 0 - obs.Height;

                        while (ObstacleOverlapsSafeZone(obs, tmp.X, tmp.Y))
                        {
                            tmp.X = rand.Next(0, Convert.ToInt32(dimensionsServise.ApplicationWidth));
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

        public void StopTimer()
        {
            timer.Stop();
        }

        public void StartTimer()
        {
            timer.Start();
        }

        internal void EndTheFlight(object sender, EventArgs e)
        {
            timer.Stop();
        }
    }
}
