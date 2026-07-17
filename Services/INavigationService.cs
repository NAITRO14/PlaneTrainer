using PlaneTrainer.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PlaneTrainer.Services
{
    internal interface INavigationService
    {
        void NavigateTo<T>() where T : ViewModelBase;
        void NavigateTo<T>(object parametr) where T : ViewModelBase;
        void NavigateTo<T>(object[] parametrs) where T : ViewModelBase;
    }
}
