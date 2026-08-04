using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using PlaneTrainer.ViewModels;


namespace PlaneTrainer.View
{
    /// <summary>
    /// Логика взаимодействия для FlightSettingsView.xaml
    /// </summary>
    public partial class FlightSettingsView : UserControl
    {
        public FlightSettingsView()
        {
            InitializeComponent();
        }

        private void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            if (DataContext is FlightSettingsViewModel dc)
            {
                Diffs d = Diffs.Easy;
                switch ((sender as Button).Tag)
                {
                    case "1":
                        {
                            d = Diffs.Easy;
                            break;
                        }
                    case "2":
                        {
                            d = Diffs.Normal;
                            break;
                        }
                    case "3":
                        {
                            d = Diffs.Hard;
                            break;
                        }
                }
                dc.ChangeTipText(d);
            }
        }
    }
}
