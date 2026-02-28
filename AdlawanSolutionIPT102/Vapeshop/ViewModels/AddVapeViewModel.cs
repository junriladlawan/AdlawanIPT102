using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Services;
using Vapeshop.Commands;
using System;

namespace Vapeshop.ViewModels
{
    public class AddVapeViewModel : BaseViewModel
    {
        private readonly IVapeService _service;
        private readonly MainViewModel _main;

        public string VapeId { get; set; } = Guid.NewGuid().ToString();
        public string VapeCode { get; set; }
        public string VapeTitle { get; set; }
        public double VapeCredit { get; set; }

        public RelayCommand SaveCommand { get; }
        public RelayCommand BackCommand { get; }

        public AddVapeViewModel(IVapeService service, MainViewModel main)
        {
            _service = service;
            _main = main;

            SaveCommand = new RelayCommand(_ => Save());
            BackCommand = new RelayCommand(_ => _main.OpenHomeCommand.Execute(null));
        }

        private void Save()
        {
            var vape = new Vape
            {
                VapeId = VapeId,
                VapeCode = VapeCode,
                VapeTitle = VapeTitle,
                VapeCredit = VapeCredit
            };

            _service.CreateVape(vape);
            _main.OpenHomeCommand.Execute(null);
        }
    }
}