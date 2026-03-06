using System;
using System.Collections.Generic;

namespace Practica2MaestroDetalle.Models;

public partial class Resultado
{
    public int IdResultado { get; set; }

    public string? Resultado1 { get; set; }

    public virtual ICollection<EstudioMedico> EstudioMedicos { get; set; } = new List<EstudioMedico>();
}
