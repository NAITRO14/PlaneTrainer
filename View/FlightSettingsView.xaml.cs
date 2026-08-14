using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using PlaneTrainer.ViewModels;


namespace PlaneTrainer.View
{
    /// <summary>
    /// Логика взаимодействия для FlightSettingsView.xaml
    /// </summary>
    public partial class FlightSettingsView : UserControl, INotifyPropertyChanged
    {
        private Brush _brush;
        public Brush Brush
        {
            get => _brush;
            set
            {
                _brush = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Brush)));
            }
        }

        private bool isAnimationInProgress = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public FlightSettingsView()
        {
            InitializeComponent();
            Notif.Visibility = Visibility.Hidden;
            Brush = new SolidColorBrush(Colors.Red);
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            animateNotification();
        }

        private void animateNotification()
        {
            if (!isAnimationInProgress)
            {
                isAnimationInProgress = true;

                DoubleAnimation anim = new DoubleAnimation()
                {
                    From = ActualWidth,
                    To = 0 - Notif.ActualWidth,
                    Duration = TimeSpan.FromSeconds(4)
                    
                };

                anim.Completed += (a, b) =>
                {
                    isAnimationInProgress = false;
                    Notif.Visibility = Visibility.Hidden;
                };

                Notif.Visibility = Visibility.Visible;
                Notification.BeginAnimation(TranslateTransform.XProperty, anim);
            }
            else
            {
                Random r = new Random();

                switch (r.Next(1, 5))
                {
                    case 1:
                        {
                            Border.Background = new SolidColorBrush(Colors.Red);
                            break;
                        }
                    case 2:
                        {
                            Border.Background = new SolidColorBrush(Colors.Orange);
                            break;
                        }
                    case 3:
                        {
                            Border.Background = new SolidColorBrush(Colors.Green);
                            break;
                        }
                    case 4:
                        {
                            Border.Background = new SolidColorBrush(Colors.Magenta);
                            break;
                        }
                    case 5:
                        {
                            Border.Background = new SolidColorBrush(Colors.Yellow);
                            break;
                        }
                }
            }

        }


    }
}
