using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using System.Collections.ObjectModel;
using Vapeshop.Commands;
using Vapeshop.ViewModels;

namespace Vapeshop.ViewModels
{
    public class HomeVapeViewModel : BaseViewModel
    {
        private readonly IVapeService _service;
        private readonly MainViewModel _main;

        public ObservableCollection<Vape> Vapes { get; set; }
        public Vape SelectedVape { get; set; }
        public string SearchText { get; set; }

        public RelayCommand SearchCommand { get; }
        public RelayCommand DeleteCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand OpenAddCommand { get; }

        public HomeVapeViewModel(IVapeService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            Vapes = new ObservableCollection<Vape>(_service.GetVapes());

            SearchCommand = new RelayCommand(_ => Search());
            DeleteCommand = new RelayCommand(_ => Delete());
            UpdateCommand = new RelayCommand(_ => Update());
            OpenAddCommand = new RelayCommand(_ => _main.OpenAddCommand.Execute(null));
        }

        private void Search()
        {
            var result = _service.SearchVapes(SearchText);
            Vapes.Clear();
            foreach (var v in result)
                Vapes.Add(v);
        }

        private void Delete()
        {
            if (SelectedVape == null) return;

            _service.RemoveVape(SelectedVape.VapeId);
            Vapes.Remove(SelectedVape);
        }

        private void Update()
        {
            if (SelectedVape == null) return;

            _service.EditVape(SelectedVape);
        }
    }
}