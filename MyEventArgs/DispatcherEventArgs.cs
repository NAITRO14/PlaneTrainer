using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.MyEventArgs
{
    internal class DispatcherEventArgs : EventArgs
    {
        public string WhatIsMessageAbout { get; set; }
        public string Message { get; set; }
        public string Color { get; set; }
        public bool WasRecommendationFollowed {  get; set; }
    }
}
