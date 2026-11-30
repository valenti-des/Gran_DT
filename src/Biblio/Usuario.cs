using System;

namespace Biblio;

public class Usuario
{
    public ushort idUsuario { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public DateOnly? fechaNac { get; set; } // Cambiado a DateOnly
    public string contrasena { get; set; } = string.Empty;
    public bool es_admin { get; set; } = false;

}

public class UsuarioCreacion
{
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public DateOnly? fechaNac { get; set; } // Cambiado a DateOnly
    public string contrasena { get; set; } = string.Empty;
  
}


public class UsuarioSalida
{
    public ushort idUsuario { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string apellido { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public DateOnly? fechaNac { get; set; } // Cambiado a DateOnly
}