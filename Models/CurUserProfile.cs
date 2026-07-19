using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Models
{
    internal class CurUserProfile : ModelBase
    {
        private string _login;
        public string Login 
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        private string _password;
        public string Password 
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }
        public List<FlightData> Flights { get; set; }

        public CurUserProfile() { }

        public void AddFlight(FlightData flight)
        {
            if (flight != null)
            {
                Flights.Add(flight);
            }
        }

    }
}
