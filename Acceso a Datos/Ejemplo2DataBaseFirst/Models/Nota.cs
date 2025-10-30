using System;
using System.Collections.Generic;

namespace Ejemplo2DataBaseFirst.Models;

public partial class Nota
{
    public int IdNota { get; set; }

    public int? NotaSalto { get; set; }

    public int? NotaCarrera { get; set; }

    public string? Dia { get; set; }

    public int? IdAlumno { get; set; }

    public virtual Alumno? IdAlumnoNavigation { get; set; }
}
