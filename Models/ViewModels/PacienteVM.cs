namespace Practica2MaestroDetalle.Models.ViewModels
{
    public class PacienteVM
    {
        public string Nombre { get; set; } = null!;

        public string CodConsulta { get; set; } = null!;

        public DateTime FechaNacimiento { get; set; }

        public int IdPais { get; set; }

        public int IdGenero { get; set; }

        public string DetalleConsulta { get; set; } = null!;

        public virtual ICollection<EstudioMedico> Estudios { get; set; } = new List<EstudioMedico>();

    }

    public class EstudioMedico
    {
        public int IdPaciente { get; set; }

        public string EstudioRealizados { get; set; } = null!;

        public DateTime Fecha { get; set; }

        public int? IdResultado { get; set; }

    }
}
