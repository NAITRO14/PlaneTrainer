using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class CurFlightData : ModelBase
    {

        public int GameSpeed { get; set; }
        public Diffs dif { get; set; }

        private int _score;
        public int Score 
        { 
            get => _score; 
            set => SetProperty(ref _score, value); 
        }

        //Метраж(нужно пролететь)
        private int _footage;
        public int Footage
        {
            get => _footage;
            set => SetProperty(ref  _footage, value);
        }

        private int _curFootage;
        public int CurFootage
        {
            get => _curFootage;
            set
            {
                SetProperty(ref _curFootage, value);
                LeftFootage = Footage - CurFootage;
            }
        }

        private int _leftFootage;
        public int LeftFootage
        {
            get => _leftFootage;
            set => SetProperty(ref _leftFootage, value);
        }
    }
}
