using PlaneTrainer.Models;
using PlaneTrainer.Services;

namespace PlaneTrainer.VisualAdapters
{
    internal class HeightAdapter : ModelBase
    {
        private readonly DimensionsServise dimensionsServise;
        private readonly GameVariablesProviderService gameVariablesProviderService;

        private Plane plane;
        private Dispatcher dispatcher;

        private double _planeY;
        public double PlaneY
        {
            set => SetProperty(ref _planeY, value);
            get
            {
                return (int)_planeY;
            }
        }

        private double _recY;
        public double RecY
        {
            set => SetProperty(ref _recY, value);
            get
            {
                return (int)_recY;
            }
        }



        private double _recX;
        public double RecX
        {
            set => SetProperty(ref _recX, value);
            get
            {
                return (int)(_recX + gameVariablesProviderService.minSpeed);
            }
        }

        private double _planeX;
        public double PlaneX
        {
            set => SetProperty(ref _planeX, value);
            get
            {
                return (int)(_planeX + gameVariablesProviderService.minSpeed);
            }
        }

        public void UpdateHeights()
        {
            PlaneY = dimensionsServise.ApplicationHeight - dimensionsServise.FlightInformationBorderHeight - plane.Y;
            RecY = dimensionsServise.ApplicationHeight - dimensionsServise.FlightInformationBorderHeight - dispatcher.RecomendedHeight;

            RecX = dispatcher.RecomendedSpeed;
            PlaneX = plane.X;
        }

        public HeightAdapter(Plane p, Dispatcher d, DimensionsServise dims, GameVariablesProviderService pr)
        {
            dimensionsServise = dims;
            gameVariablesProviderService = pr;

            plane = p;
            dispatcher = d;
        }

        public HeightAdapter()
        {
            gameVariablesProviderService = new GameVariablesProviderService();

            PlaneY = 0;
            RecY = 0;

            PlaneX = 0;
            RecX = 0;
        }
    }
}
