using Dapper;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using WebsiteTest2.Models;

namespace WebsiteTest2.Repositories
{
    public class PasatiempoRepository
    {
        private readonly string _connectionString;

        public PasatiempoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Pasatiempos> GetPasatiempos()
        {
            // La consulta con JOIN que combina ambas tablas
            var sql = @"
                SELECT P.*, PI.* 
                FROM Pasatiempos P 
                INNER JOIN PasatiempoImagenes PI ON P.PasatiempoID = PI.PasatiempoID;";
                    

            using (var connection = new SqlConnection(_connectionString))
            {
                // Un diccionario para almacenar los pasatiempos únicos
                var pasatiempoDictionary = new Dictionary<int, Pasatiempos>();

                // Dapper Query<T1, T2, ...> permite mapear múltiples objetos
                var pasatiempos = connection.Query<Pasatiempos, PasatiempoImagenes, Pasatiempos>(
                    sql,
                    // La función de mapeo que une los pasatiempos y las imágenes
                    (pasatiempo, pasatiempoImagen) => {
                        Pasatiempos pasatiempoEntry;

                        // Si el pasatiempo no está en el diccionario, lo agrega
                        if (!pasatiempoDictionary.TryGetValue(pasatiempo.PasatiempoID, out pasatiempoEntry))
                        {
                            pasatiempoEntry = pasatiempo;
                            pasatiempoDictionary.Add(pasatiempoEntry.PasatiempoID, pasatiempoEntry);
                        }

                        // Agrega la imagen a la lista del pasatiempo correspondiente
                        pasatiempoEntry.PasatiempoImagenes.Add(pasatiempoImagen);

                        return pasatiempoEntry;
                    },
                    splitOn: "ImagenID" // Dapper usa esta columna para saber dónde "dividir" los objetos
                ).Distinct().ToList();

                return pasatiempos;
            }
        }
    }
}