using PlaneTrainer.MyEventArgs;
using PlaneTrainer.Services;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PlaneTrainer.Models
{
    internal class Dispatcher : ModelBase
    {
        private readonly DimensionsServise dimensionsServise;
        private readonly GameVariablesProviderService variablesProviderService;

        //Значения
        public event EventHandler NeedToCheckRecommendation;

        private Environment env;
        private Diffs difficulty;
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


        public Dispatcher(Plane p, Environment e, DimensionsServise dims, Diffs dif, GameVariablesProviderService vars) 
        {
            dimensionsServise = dims;
            variablesProviderService = vars;

            difficulty = dif;

            plane = p;
            env = e;

            env.EnvironmentChanged += OnEnvironmentChanged;
            env.EnvironmentChanged.Invoke(null, null);
        }

        public Dispatcher()
        {
            RecomendedSpeed = 0;
            RecomendedHeight = 0;
        }
        private void OnEnvironmentChanged(object sender, EventArgs e)
        {
            if (e is EnvironmentEventArgs && !(e as EnvironmentEventArgs).IsProgramJustStarted)
            {
                if (IsPlaneAtSF())
                {
                    NeedToCheckRecommendation?.Invoke(this, new DispatcherEventArgs() 
                    { 
                        WhatIsMessageAbout = "Рекомендация выполнена",
                        Message = $"+{variablesProviderService.GetScore(difficulty, true)} очков",
                        Color = "Green",
                        WasRecommendationFollowed = true,
                    });
                }
                else
                {
                    NeedToCheckRecommendation?.Invoke(this, new DispatcherEventArgs()
                    {
                        WhatIsMessageAbout = "Рекомендация не выполнена",
                        Message = $"-{variablesProviderService.GetScore(difficulty, false)} очков",
                        Color = "Red",
                        WasRecommendationFollowed = false,
                    });
                }
            }
            
            CalculateNewRecomends();
        }
        private bool IsPlaneAtSF()
        {
            if (plane.X > RecomendedSpeed - dimensionsServise.ApplicationWidth * 0.05 && plane.X < RecomendedSpeed + dimensionsServise.ApplicationWidth * 0.05
                && plane.Y > RecomendedHeight - dimensionsServise.ApplicationHeight * 0.05 && plane.Y < RecomendedHeight + dimensionsServise.ApplicationHeight * 0.05)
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
