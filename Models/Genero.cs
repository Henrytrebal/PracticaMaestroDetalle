using System;
using System.Collections.Generic;

namespace Practica2MaestroDetalle.Models;

public partial class Genero
{
    public int IdGenero { get; set; }

    public string Sexo { get; set; } = null!;

    public virtual ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
}
