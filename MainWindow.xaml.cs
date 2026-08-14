using Microsoft.Extensions.DependencyInjection;
using PlaneTrainer.Services;
using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;

namespace PlaneTrainer
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DimensionsServise dimensionsServise { get; set; }

        public MainWindow(IServiceProvider serv)
        {
            InitializeComponent();
            dimensionsServise = serv.GetRequiredService<DimensionsServise>();
            dimensionsServise.MainW = this;
        }

        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            dimensionsServise.ApplicationHeight = Height;
            dimensionsServise.ApplicationWidth = Width;

            Debug.WriteLine($"X : {Height} | Y : {Width}");
        }

        private void Window_SizeChanged(object sender, RoutedEventArgs e)
        {
            dimensionsServise.ApplicationHeight = Height;
            dimensionsServise.ApplicationWidth = Width;

            Debug.WriteLine($"X : {Height} | Y : {Width}");
        }

        private void Window_SizeChanged(object sender, EventArgs e)
        {
            dimensionsServise.ApplicationHeight = Height;
            dimensionsServise.ApplicationWidth = Width;

            Debug.WriteLine($"X : {Height} | Y : {Width}");
        }
    }
}
