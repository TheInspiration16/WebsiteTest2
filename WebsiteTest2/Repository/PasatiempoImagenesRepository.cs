using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Dapper;
using WebsiteTest2.Models;
namespace WebsiteTest2.Repository
{
    
    internal class PasatiempoImagenesRepository
    {
        private readonly string _connectionstring;
        public PasatiempoImagenesRepository(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public List<Models.PasatiempoImagenes> GetPasatiempoImagenes()
        {
            string sql = "SELECT * from PasatiempoImagenes ";
            using (var connection = new SqlConnection(_connectionstring))
            {
                return connection.Query<PasatiempoImagenes>(sql).ToList();
            }
        }
    }
}
