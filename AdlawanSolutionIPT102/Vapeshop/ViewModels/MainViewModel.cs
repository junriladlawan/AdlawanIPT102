using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Framework.Services;
using Vapeshop.Commands;

namespace Vapeshop.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentView;
        private readonly IVapeService _service;

        public BaseViewModel CurrentView
        {
            get => _currentView;
            set { _currentView = value; OnPropertyChanged(); }
        }

        public RelayCommand OpenHomeCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        public MainViewModel(IVapeService service)
        {
            _service = service;

            OpenHomeCommand = new RelayCommand(_ => OpenHome());
            OpenAddCommand = new RelayCommand(_ => OpenAdd());

            OpenHome();
        }

        private void OpenHome()
        {
            CurrentView = new HomeVapeViewModel(_service, this);
        }

        private void OpenAdd()
        {
            CurrentView = new AddVapeViewModel(_service, this);
        }
    }
}
