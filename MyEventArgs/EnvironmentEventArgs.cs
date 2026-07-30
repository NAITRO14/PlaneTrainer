using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.MyEventArgs
{
    internal class EnvironmentEventArgs : EventArgs
    {
        public bool IsProgramJustStarted { get; set; }
    }
}
