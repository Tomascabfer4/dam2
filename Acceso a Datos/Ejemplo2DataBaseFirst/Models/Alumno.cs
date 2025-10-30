using System;
using System.Collections.Generic;

namespace Ejemplo2DataBaseFirst.Models;

public partial class Alumno
{
    public int IdAlumno { get; set; }

    public string Nombre { get; set; } = null!;

    public int Edad { get; set; }

    public virtual ICollection<Nota> Nota { get; set; } = new List<Nota>();
}
