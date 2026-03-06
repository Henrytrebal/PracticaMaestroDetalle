using System;
using System.Collections.Generic;

namespace Practica2MaestroDetalle.Models;

public partial class Pai
{
    public int IdPais { get; set; }

    public string Pais { get; set; } = null!;

    public virtual ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
}
