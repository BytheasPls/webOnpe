using Microsoft.Data.SqlClient;
using System.Data;
using webOnpe.Models;

namespace webOnpe.Data
{
    public class ParticipacionData
    {
        public List<ParticipacionDTO> ListarVotos(int inicio, int fin)
        {
            var lista = new List<ParticipacionDTO>();
            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                SqlCommand cmd = new SqlCommand("usp_getVotos", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@inicio", inicio);
                cmd.Parameters.AddWithValue("@fin", fin);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ParticipacionDTO
                        {
                            NombreArea = dr["DPD"].ToString(),
                            ParticipacionTotal = Convert.ToInt32(dr["TV"]),
                            PorcParticipacion = dr["PTV"].ToString(),
                            AusentismoTotal = Convert.ToInt32(dr["TA"]),
                            PorcAusentismo = dr["PTA"].ToString(),
                            ElectoresHabiles = Convert.ToInt32(dr["EH"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<ParticipacionDTO> ObtenerDetallePorArea(string area)
        {
            var lista = new List<ParticipacionDTO>();
            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                SqlCommand cmd = new SqlCommand("usp_getVotosDetalle", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ambito", area);

                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ParticipacionDTO
                        {
                            NombreArea = dr["DPD"].ToString(),
                            ParticipacionTotal = Convert.ToInt32(dr["TV"]),
                            PorcParticipacion = dr["PTV"].ToString(),
                            AusentismoTotal = Convert.ToInt32(dr["TA"]),
                            PorcAusentismo = dr["PTA"].ToString(),
                            ElectoresHabiles = Convert.ToInt32(dr["EH"])
                        });
                    }
                }
            }
            return lista;
        }

        public ParticipacionDTO ObtenerResumenGeneral()
        {
            ParticipacionDTO resum = new ParticipacionDTO();
            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                string query = "SELECT * FROM vTotalVotos";
                SqlCommand cmd = new SqlCommand(query, cn);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        resum.ParticipacionTotal = Convert.ToInt32(dr["Total Asistentes"]);
                        resum.PorcParticipacion = dr["% Total Asistentes"].ToString();
                        resum.AusentismoTotal = Convert.ToInt32(dr["Total Ausentes"]);
                        resum.PorcAusentismo = dr["% Total Ausentes"].ToString();
                        resum.ElectoresHabiles = Convert.ToInt32(dr[4]);
                    }
                }
            }
            return resum;
        }

        public List<ParticipacionDTO> ListarVotosDepartamento(string departamento)
        {
            var lista = new List<ParticipacionDTO>();
            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                SqlCommand cmd = new SqlCommand("usp_getVotosDepartamento", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Departamento", departamento);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ParticipacionDTO
                        {
                            NombreArea = dr["DPD"].ToString(),
                            ParticipacionTotal = Convert.ToInt32(dr["TV"]),
                            PorcParticipacion = dr["PTV"].ToString(),
                            AusentismoTotal = Convert.ToInt32(dr["TA"]),
                            PorcAusentismo = dr["PTA"].ToString(),
                            ElectoresHabiles = Convert.ToInt32(dr["EH"])
                        });
                    }
                }
            }
            return lista;
        }

        public List<ParticipacionDTO> ListarVotosProvincia(string provincia)
        {
            var lista = new List<ParticipacionDTO>();
            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                SqlCommand cmd = new SqlCommand("usp_getVotosProvincia", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Provincia", provincia);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new ParticipacionDTO
                        {
                            NombreArea = dr["DPD"].ToString(),
                            ParticipacionTotal = Convert.ToInt32(dr["TV"]),
                            PorcParticipacion = dr["PTV"].ToString(),
                            AusentismoTotal = Convert.ToInt32(dr["TA"]),
                            PorcAusentismo = dr["PTA"].ToString(),
                            ElectoresHabiles = Convert.ToInt32(dr["EH"])
                        });
                    }
                }
            }
            return lista;
        }
        
        public ParticipacionDTO ObtenerVotosPorCiudad(string distrito)
        {
            ParticipacionDTO dto = null;
            using (SqlConnection cn = Database.Instancia.ObtenerConexion)
            {
                string query = @"SELECT TOP 1 
                            Distrito as DPD, 
                            SUM(TV) as TV, 
                            CONCAT(CAST((SUM(TV) * 100.0 / SUM(EH)) as decimal(8,3)), ' %') as PTV,
                            SUM(TA) as TA, 
                            CONCAT(CAST((SUM(TA) * 100.0 / SUM(EH)) as decimal(8,3)), ' %') as PTA,
                            SUM(EH) as EH 
                         FROM vListaVotantes 
                         WHERE Distrito = @dist 
                         GROUP BY Distrito";

                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@dist", distrito);
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        dto = new ParticipacionDTO
                        {
                            NombreArea = dr["DPD"].ToString(),
                            ParticipacionTotal = Convert.ToInt32(dr["TV"]),
                            PorcParticipacion = dr["PTV"].ToString(),
                            AusentismoTotal = Convert.ToInt32(dr["TA"]),
                            PorcAusentismo = dr["PTA"].ToString(),
                            ElectoresHabiles = Convert.ToInt32(dr["EH"])
                        };
                    }
                }
            }
            return dto;
        }


        public List<ParticipacionDTO> GetParticipacionNacional() => ObtenerDetallePorArea("Nacional");
        public List<ParticipacionDTO> GetParticipacionExtranjero() => ObtenerDetallePorArea("Extranjero");

        

    }
}