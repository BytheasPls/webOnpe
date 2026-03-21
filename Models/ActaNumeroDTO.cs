using System.ComponentModel.DataAnnotations;

namespace webOnpe.Models
{
    public class ActaNumeroDTO
    {
        [Required]
        public string? Departamento { get; set; }
        public string? Provincia { get; set; }
        public string? Distrito { get; set; }
        public string? RazonSocial { get; set; }
        public string? Direccion { get; set; }
        public string? idGrupoVotacion { get; set; }
        public string? nCopia { get; set; }
        public int idEstadoActa { get; set; }
        public int ElectoresHabiles { get; set; }
        public int TotalVotantes { get; set; }
        public int Votos_PPK { get; set; }
        public int Votos_Keiko { get; set; }
        public int VotosBlancos { get; set; }
        public int VotosNulos { get; set; }
        public int VotosImpugnados { get; set; }
    }
}
