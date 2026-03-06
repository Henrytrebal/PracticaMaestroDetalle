using System;
using System.Collections.Generic;

namespace Practica2MaestroDetalle.Models;

public partial class Paciente
{
    public int IdPaciente { get; set; }

    public string Nombre { get; set; } = null!;

    public string CodConsulta { get; set; } = null!;

    public DateTime FechaNacimiento { get; set; }

    public int IdPais { get; set; }

    public int IdGenero { get; set; }

    public string DetalleConsulta { get; set; } = null!;

    public virtual ICollection<EstudioMedico> EstudioMedicos { get; set; } = new List<EstudioMedico>();

    public virtual Genero IdGeneroNavigation { get; set; } = null!;

    public virtual Pai IdPaisNavigation { get; set; } = null!;
}
