using PlaneTrainer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal class HeightAdapter : ModelBase
    {
        private readonly DimensionsServise dimensionsServise;

        private Plane plane;
        private Dispatcher dispatcher;

        private double _planeY;
        public double PlaneY
        {
            set => SetProperty(ref _planeY, value);
            get
            {
                return _planeY;
            }
        }

        private double _recY;
        public double RecY
        {
            set => SetProperty(ref _recY, value);
            get
            {
                return _recY;
            }
        }
        public void UpdateHeights()
        {
            PlaneY = dimensionsServise.ApplicationHeight - dimensionsServise.FlightInformationBorderHeight - plane.Y;
            RecY = dimensionsServise.ApplicationHeight - dimensionsServise.FlightInformationBorderHeight - dispatcher.RecomendedHeight;
        }

        public HeightAdapter(Plane p, Dispatcher d, DimensionsServise dims)
        {
            dimensionsServise = dims;

            plane = p;
            dispatcher = d;
        }
    }
}
