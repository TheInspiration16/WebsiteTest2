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
    public class AnimesSeriesRepository
    {   
        private readonly string _connectionstring;
        public AnimesSeriesRepository(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public List<Models.AnimesSeries> GetAnimesSeries()
        {
            string sql = "SELECT * from AnimesSeries ";
            using (var connection = new SqlConnection(_connectionstring))
            {
                return connection.Query<Models.AnimesSeries>(sql).ToList();
            }
        }

    }
}
