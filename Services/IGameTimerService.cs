using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal interface IGameTimerService
    {
        event EventHandler Tick;
        double Interval { get; set; }
        void Start();
        void Stop();
    }
}
