using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebsiteTest2.Models;


namespace WebsiteTest2.Repositories
{
    public class YoutuberRepository
    {
        private readonly string _connectionString;

        public YoutuberRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Youtuber> GetYoutubers()
        {
            string sql = "SELECT * FROM Youtubers";

            using (var connection = new SqlConnection(_connectionString))
            {
                // Dapper ejecuta la consulta y mapea los resultados a una lista de objetos Youtuber.
                return connection.Query<Youtuber>(sql).ToList();
            }
        }
    }
}

