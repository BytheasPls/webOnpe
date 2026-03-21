using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace webOnpe.Data
{
    public class Database
    {
        private static Database instancia;
        private static readonly object lockObject = new object();
        private readonly string conexionSQL = string.Empty;

        private Database()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuracion = builder.Build();
            conexionSQL = configuracion.GetConnectionString("DefaultConnection");
        }

        public static Database Instancia
        {
            get
            {
                if (instancia == null)
                {
                    lock (lockObject)
                    {
                        if (instancia == null)
                        {
                            instancia = new Database();
                        }
                    }
                }
                return instancia;
            }
        }

        public SqlConnection ObtenerConexion => new SqlConnection(conexionSQL);
    }
}
