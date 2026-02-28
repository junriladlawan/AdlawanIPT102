using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Framework.Repositories;
using System;
using System.Collections.Generic;

namespace Framework.Services
{
    public class VapeService : IVapeService
    {
        private readonly IVapeRepository _repository;

        public VapeService(IVapeRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Vape> GetVapes()
            => _repository.GetAll();

        public IEnumerable<Vape> SearchVapes(string keyword)
            => _repository.Search(keyword);

        public void CreateVape(Vape vape)
        {
            if (string.IsNullOrWhiteSpace(vape.VapeTitle))
                throw new Exception("Vape title is required");

            _repository.Add(vape);
        }

        public void EditVape(Vape vape)
            => _repository.Update(vape);

        public void RemoveVape(string id)
            => _repository.Delete(id);
    }
}