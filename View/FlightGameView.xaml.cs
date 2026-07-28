using PlaneTrainer.Models;
using PlaneTrainer.Services;
using PlaneTrainer.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;


namespace PlaneTrainer.View
{
    /// <summary>
    /// Логика взаимодействия для FlightGameView.xaml
    /// </summary>
    public partial class FlightGameView : UserControl
    {
        private readonly DimensionsServise dimensionsServise;

        private readonly WPFTimer t = new WPFTimer();
        public FlightGameView()
        {
            InitializeComponent();

            t.Interval = 3_000;
            t.Tick += HideInformation;

            DataContextChanged += OnDataContextChanged;
        }

        private void OnDataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (DataContext is FlightGameViewModel vm)
            {
                vm.NeedToShowInformation += ShowInformation;
                
            }
        }

        private void ShowInformation(object sender, EventArgs e)
        {
            PlusScoreBlock.Visibility = Visibility.Visible;

            t.Start();
        }

        private void HideInformation(object sender, EventArgs e)
        {
            PlusScoreBlock.Visibility = Visibility.Hidden;
            t.Stop();
        }

        private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is FlightGameViewModel vm)
            {
                vm.GameWidth = e.NewSize.Width;
                vm.GameHeight = e.NewSize.Height;
                vm.MenuBackgroundHeight = MenuBackground.ActualHeight;

                vm.UpdateObjectsSize(e.PreviousSize.Width, e.PreviousSize.Height);
            }
        }
    }
}
