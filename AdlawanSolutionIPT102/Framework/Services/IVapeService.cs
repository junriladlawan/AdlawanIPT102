using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using System.Collections.Generic;

namespace Framework.Services
{
    public interface IVapeService
    {
        IEnumerable<Vape> GetVapes();
        IEnumerable<Vape> SearchVapes(string keyword);
        void CreateVape(Vape vape);
        void EditVape(Vape vape);
        void RemoveVape(string id);
    }
}