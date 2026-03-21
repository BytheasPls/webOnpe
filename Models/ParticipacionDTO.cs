namespace webOnpe.Models
{
    public class ParticipacionDTO
    {
        public string? NombreArea { get; set; }
        public int? ElectoresHabiles { get; set; }
        public int? ParticipacionTotal { get; set; }
        public int? AusentismoTotal { get; set; }
        public string? PorcParticipacion { get; set; }
        public string? PorcAusentismo { get; set; }
    }
}
