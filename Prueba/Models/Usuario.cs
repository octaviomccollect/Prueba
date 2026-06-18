namespace LoginModel.Models;
using LoginModel.Enum;

public class Usuario 
{ 
    public int Id { get; set; }
    public string usuario { get; set; } = string.Empty;
    public string nombreUsuario { get; set; } = string.Empty;
    public string contrasena { get; set; } = string.Empty;
    public string estatus { get; set; } = string.Empty;
    public TimeSpan horaEntrada { get; set; }
    public TimeSpan horaSalida { get; set; }
}