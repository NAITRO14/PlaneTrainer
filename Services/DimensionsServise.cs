using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal class DimensionsServise
    {
        public event EventHandler ScreenSizeChanged;
        public double ApplicationWidth { get; set; }
        public double ApplicationHeight { get; set; }
        public double FlightInformationBorderHeight { get; set; }

        public void UpdatePosition()
        {

        }

        public void InvokeScreenSizeChangedEvent()
        {
            ScreenSizeChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
