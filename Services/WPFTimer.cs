using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace PlaneTrainer.Services
{
    internal class WPFTimer : IGameTimerService
    {
        private DispatcherTimer Timer;
        public double Interval { get => Timer.Interval.TotalMilliseconds; set => Timer.Interval = TimeSpan.FromMilliseconds(value); }

        public event EventHandler Tick;

        
        public WPFTimer()
        {
            Timer = new DispatcherTimer();
            Timer.Tick += (sender, args) => Tick?.Invoke(sender, args);
        }

        public void Start()
        {
            Timer.Start();
        }

        public void Stop()
        {
            Timer.Stop();
        }
    }
}
