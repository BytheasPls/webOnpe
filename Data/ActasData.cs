using Microsoft.Data.SqlClient;
using System.Data;
using webOnpe.Models;

namespace webOnpe.Data
{
    public class ActasData
    {
        public ActaNumeroDTO? GetGrupoVotacion(string nroMesa)
        {
            ActaNumeroDTO? acta = null;

            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                SqlCommand cmd = new SqlCommand("usp_getGrupoVotacion", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@idGrupoVotacion", nroMesa);

                try
                {
                    if (cn.State == ConnectionState.Closed) cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            acta = new ActaNumeroDTO
                            {
                                Departamento = dr["Departamento"].ToString(),
                                Provincia = dr["Provincia"].ToString(),
                                Distrito = dr["Distrito"].ToString(),
                                RazonSocial = dr["RazonSocial"].ToString(),
                                Direccion = dr["Direccion"].ToString(),
                                idGrupoVotacion = dr["idGrupoVotacion"].ToString(),
                                nCopia = dr["nCopia"].ToString(),
                                idEstadoActa = Convert.ToInt32(dr["idEstadoActa"]),
                                ElectoresHabiles = Convert.ToInt32(dr["ElectoresHabiles"]),
                                TotalVotantes = Convert.ToInt32(dr["TotalVotantes"]),

                                Votos_PPK = Convert.ToInt32(dr["P1"]),
                                Votos_Keiko = Convert.ToInt32(dr["P2"]),

                                VotosBlancos = Convert.ToInt32(dr["VotosBlancos"]),
                                VotosNulos = Convert.ToInt32(dr["VotosNulos"]),
                                VotosImpugnados = Convert.ToInt32(dr["VotosImpugnados"])
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw;
                }
            }
            return acta;
        }
    }
}