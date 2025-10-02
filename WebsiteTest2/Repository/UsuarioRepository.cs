using System;
using System.Collections.Generic;
using WebsiteTest2.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace WebsiteTest2.Repository
{
    public class UsuarioRepository
    {
        private readonly string _connectionstring;
        public UsuarioRepository(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public List<Usuario> GetUsuarios()
        {
            string sql = "SELECT * from Usuario ";
            using (var connection = new SqlConnection(_connectionstring))
            {
                return connection.Query<Usuario>(sql).ToList();
            }
        }
    }
}
