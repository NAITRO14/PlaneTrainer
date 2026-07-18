using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class Plane : ModelBase
    {
        public Plane() { }

        private double _x;
        public double X
        {
            get => _x;
            set => SetProperty(ref _x, value);
        }

        private double _y;
        public double Y
        {
            get => _y;
            set => SetProperty(ref _y, value);
        }

        private double _w;
        public double W
        {
            get => _w;
            set => SetProperty(ref _w, value);
        }

        private double _h;
        public double H
        {
            get => _h;
            set => SetProperty(ref _h, value);
        }

        public bool isTouched(Obstacle model)
        {
            if (X < model.X + model.Width &&
                X + W > model.X &&
                Y < model.Y + model.Height &&
                Y + H > model.Y)
            {
                return true;
            }
            return false;
        }
    }
}
