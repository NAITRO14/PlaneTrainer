using PlaneTrainer.Models;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.VisualAdapters
{
    internal class FlightsVisualAdapter : FlightData
    {
        private readonly FlightData RowFlight;

        public FlightsVisualAdapter(FlightData flight) 
        {
            RowFlight = flight;

            CoveredDistance = flight.CoveredDistance;
            FlightDistance = flight.FlightDistance;
            ScoreObtained = flight.ScoreObtained;
        }

        public new string Difficulty
        {
            get
            {
                switch (RowFlight.Difficulty)
                {
                    case Diffs.Easy:
                        {
                            return "Новичок";
                        }
                    case Diffs.Normal:
                        {
                            return "Любитель";
                        }
                    case Diffs.Hard:
                        {
                            return "Опытный";
                        }
                }
                throw new Exception("Указана неверная сложность");
            }
        }


        public new string IsFinished
        {
            get
            {
                if(RowFlight.IsFinished)
                {
                    return "Да";
                }
                else
                {
                    return "Нет";
                }
            }

        }

    }
}
