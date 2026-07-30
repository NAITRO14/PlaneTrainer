using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    public class DimensionsServise
    {
        private MainWindow _mainW;
        public MainWindow MainW
        { 
            set
            {
                if (_mainW == null)
                {
                    _mainW = value;
                }
            }
            private get => _mainW;
        }
        public double ApplicationWidth { get; set; }
        public double ApplicationHeight { get; set; }
        public double FlightInformationBorderHeight { get; set; }

        public void EnableResizeWindow()
        {
            MainW.ResizeMode = System.Windows.ResizeMode.CanResize;
        }

        public void DisableResizeWindow()
        {
            MainW.ResizeMode = System.Windows.ResizeMode.NoResize;
        }
    }
}
