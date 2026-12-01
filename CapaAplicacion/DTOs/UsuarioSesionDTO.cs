namespace CapaAplicacion.DTOs;

public class UsuarioSesionDto
{
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string UsuarioRol { get; set; } = string.Empty;
}
