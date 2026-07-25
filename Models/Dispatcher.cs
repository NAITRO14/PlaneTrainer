using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class Dispatcher : ModelBase
    {
        //Значения
        private Environment env;
        public Plane plane;

        private double _recSpeed;
        public double RecomendedSpeed 
        {
            get => _recSpeed;
            set => SetProperty(ref _recSpeed, value);
        }
        
        private double _recHeight;
        public double RecomendedHeight
        {
            get => _recHeight;
            set => SetProperty(ref _recHeight, value);
        }


        public Dispatcher(Plane p, Environment e) 
        { 
            plane = p;
            env = e;

            env.EnvironmentChanged += OnEnvironmentChanged;
            env.EnvironmentChanged.Invoke(null, null);
        }
        private void OnEnvironmentChanged(object sender, EventArgs e)
        {
            CalculateNewRecomends();
        }

        private void CalculateNewRecomends()
        {
            RecomendedHeight = env.sf.Start.Y + (env.sf.End.Y - env.sf.Start.Y) * 0.5;
            RecomendedSpeed = env.sf.Start.X + (env.sf.End.X - env.sf.Start.X) * 0.5;
        }
    }
}
