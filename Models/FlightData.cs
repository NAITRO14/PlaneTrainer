using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class FlightData : ModelBase
    {
        private Diffs _difficulty;
        public Diffs Difficulty
        {
            get => _difficulty;
            set => SetProperty(ref _difficulty, value);
        }

        private bool _isFinished;
        public bool IsFinished
        {
            get => _isFinished;
            set => SetProperty(ref _isFinished, value);
        }

        private double _flightDistance;
        public double FlightDistance
        {
            get => _flightDistance;
            set => SetProperty(ref _flightDistance, value);
        }

        private double _coveredDistance;
        public double CoveredDistance
        {
            get => _coveredDistance;
            set => SetProperty(ref _coveredDistance, value);
        }

        private double _scoreObtained;
        public double ScoreObtained
        {
            get => _scoreObtained;
            set => SetProperty(ref _scoreObtained, value);
        }

        public DateTime Time { get; set; }
    }
}
