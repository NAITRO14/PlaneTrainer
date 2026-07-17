using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PlaneTrainer.View
{
    /// <summary>
    /// Логика взаимодействия для FlightGameView.xaml
    /// </summary>
    public partial class FlightGameView : UserControl
    {
        public FlightGameView()
        {
            InitializeComponent();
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
