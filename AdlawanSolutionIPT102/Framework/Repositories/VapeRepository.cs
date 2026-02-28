using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class VapeRepository : IVapeRepository
    {
        private readonly AppDbContext _context;

        public VapeRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Vape> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Vape>(
                "GetAllVapes",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Vape> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Vape>(
                "SearchVapes",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Vape vape)
        {
            using var connection = _context.CreateConnection();

            connection.Execute(
                "AddNewVape", 
                new
                {
                    VapeCode = vape.VapeCode,
                    VapeTitle = vape.VapeTitle,
                    VapeCredit = vape.VapeCredit
                },
                commandType: CommandType.StoredProcedure
            );
        }
        public void Update(Vape vape)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateVape",
                vape,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(string id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteVape",
                new { VapeId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}