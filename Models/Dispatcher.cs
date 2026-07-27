using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PlaneTrainer.Models
{
    internal class Dispatcher : ModelBase
    {
        //Значения
        public event EventHandler RecomendationWasFollowed;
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
            if (IsPlaneAtSF())
            {
                //MessageBox.Show("Рекомендация соблюдена");
                RecomendationWasFollowed?.Invoke(this, null);
            }
            else
            {
                MessageBox.Show("Рекомендация не соблюдена");
            }
            CalculateNewRecomends();
        }
        private bool IsPlaneAtSF()
        {
            if (plane.X > RecomendedSpeed - MainWindow.myWidth * 0.05 && plane.X < RecomendedSpeed + MainWindow.myWidth * 0.05
                && plane.Y > RecomendedHeight - MainWindow.myHeight * 0.05 && plane.Y < RecomendedHeight + MainWindow.myHeight * 0.05)
            {
                return true;
            }
            return false;
        }

        private void CalculateNewRecomends()
        {
            RecomendedHeight = env.sf.Start.Y + (env.sf.End.Y - env.sf.Start.Y) * 0.5;
            RecomendedSpeed = env.sf.Start.X + (env.sf.End.X - env.sf.Start.X) * 0.5;
        }
    }
}
