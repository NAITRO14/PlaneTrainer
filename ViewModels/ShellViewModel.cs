using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Shapes;

namespace PlaneTrainer.ViewModels
{
    internal class ShellViewModel : ViewModelBase
    {
        //Properties/field
        private ViewModelBase _currentPage;
        public ViewModelBase CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged();
            }
        }
     
        public ShellViewModel()
        {
            
        }
    }
}
