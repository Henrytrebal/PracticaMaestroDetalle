using System;
using System.Collections.Generic;

namespace Practica2MaestroDetalle.Models;

public partial class EstudioMedico
{
    public int IdEstudio { get; set; }

    public int IdPaciente { get; set; }

    public string EstudioRealizados { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public int? IdResultado { get; set; }

    public virtual Paciente IdPacienteNavigation { get; set; } = null!;

    public virtual Resultado? IdResultadoNavigation { get; set; }
}
