using PlaneTrainer.Services;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class Obstacle : ModelBase
    {
        //Свойства
        public char Orientation { get; set; }
        //============

        public string Color
        {
            get
            {
                if (Orientation == 'V')
                {
                    return "Orange";
                }
                else
                {
                    return "Red";
                }
            }
        }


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

        private double _width;
        public double Width
        {
            get => _width;
            set => SetProperty(ref _width, value);
        }

        private double _height;
        public double Height
        {
            get => _height;
            set => SetProperty(ref _height, value);
        }

        private bool _isActive;
        public bool isActive
        {
            get => _isActive;
            set => SetProperty(ref _isActive, value);
        }

        //Методы
        public void OnTick(int speed, DimensionsServise dims)
        {
            switch (Orientation)
            {
                case 'V':
                    {
                        if (Y + speed < dims.ApplicationHeight)
                        {
                            Y += speed; //идет вниз
                        }
                        else
                        {
                            isActive = false;
                        }
                        break;
                    }
                case 'H':
                    {
                        if (X + Width - speed > 0)
                        {
                            X -= speed; //идет влево
                        }
                        else
                        {
                            isActive = false;
                        }
                        break;
                    }
            }
        }
    }
}
