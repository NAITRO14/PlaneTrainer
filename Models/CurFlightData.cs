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
        public event EventHandler FlightEnded;

        public bool CanObsBeSpawned = true;
        public int GameSpeed { get; set; }
        public Diffs Dif { get; set; }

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

                if (Footage - CurFootage < 0)
                {
                    LeftFootage = 0;
                }
                else
                {
                    LeftFootage = Footage - CurFootage;
                }
                    
                if (LeftFootage < 300 && CanObsBeSpawned == true)
                {
                    CanObsBeSpawned = false;
                }

                if (LeftFootage <= 0)
                {
                    FlightEnded?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private int _leftFootage;
        public int LeftFootage
        {
            get => _leftFootage;
            set => SetProperty(ref _leftFootage, value);
        }


        public void StopThisFlight()
        {
            FlightEnded?.Invoke(null, null);
        }
    }
}
