using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class DifficultyTipMpdel : ModelBase
    {
        private string _difText;
        public string DifText
        {
            get => _difText;
            set => SetProperty(ref  _difText, value);
        }

        private string _ScorePerFollow;
        public string ScorePerFollow
        {
            get => _ScorePerFollow;
            set => SetProperty(ref _ScorePerFollow, value);
        }

        private string _TimeToReachPoint;
        public string TimeToReachPoint
        {
            get => _TimeToReachPoint;
            set => SetProperty(ref _TimeToReachPoint, value);
        }

        private string _distance;
        public string Distance
        {
            get => _distance;
            set => SetProperty(ref _distance, value);
        }
    }
}
