using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using WebsiteTest2.Models;

namespace WebsiteTest2.Repository
{
    internal class GenealogiaRepository
    {
        private readonly string _connectionString;
        public GenealogiaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Genealogia> GetGenealogias()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                var sql = "SELECT GenealogiaId, Nombre, Parentesco, ImagenUrl FROM Genealogia";
                return connection.Query<Genealogia>(sql).ToList();
            }
        }
    }
}
