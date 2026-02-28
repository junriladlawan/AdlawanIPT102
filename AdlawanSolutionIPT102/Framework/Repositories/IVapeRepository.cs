using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repositories
{
    public interface IVapeRepository
    {
        IEnumerable<Vape> GetAll();
        IEnumerable<Vape> Search(string keyword);
        void Add(Vape vape);
        void Update(Vape vape);
        void Delete(string id);
    }
}