using  Microsoft.AspNetCore.Mvc;
using LoginModel.Models;
using LoginModel.Data;
using LoginModel.Enum;
using LoginModel.Services;

namespace LoginModel.Controllers;

public class AccountController : Controller
{
    private readonly UsuarioService _usuarioService;

    public AccountController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }
    
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    /// <summary>
    /// Procesa la solicitud de inicio de sesión de un usuario, validando sus credenciales, 
    /// estatus en el sistema y restricciones de horario.
    /// </summary>
    /// <param name="model">Modelo de datos que contiene las credenciales proporcionadas por el usuario.</param>
    /// <returns>
    /// Un <see cref="IActionResult"/> que redirige al menú principal si el acceso es exitoso, 
    /// a la pantalla de cambio de contraseña si el estatus lo requiere, o recarga la vista con un mensaje de error.
    /// </returns>

    [HttpPost]
    public IActionResult Login(Login model)
    {

        var usuario = _usuarioService.obtenerUsuario(model.Usuario);
            
        
        if(usuario == null || usuario.contrasena != model.Contrasena) 
        {
            ViewBag.Error = "Usuario o contraseña incorrectos.";
            return View(model);
        }


       
        if(usuario.estatus == "BAJA")
        {
            ViewBag.Error = "Usuario dado de baja";
            return View(model);
        }

        if (usuario.estatus == "CAMBIAR_PASSWORD")
        {
            return RedirectToAction("CambiarContrasena");
        }
       

        TimeSpan horaActual = DateTime.Now.TimeOfDay;
        bool esHorarioValido = false;

        if (usuario.horaEntrada < usuario.horaSalida)
        {
            esHorarioValido = (horaActual >= usuario.horaEntrada && horaActual < usuario.horaSalida);
        }
        else
        {
            esHorarioValido = (horaActual >= usuario.horaEntrada || horaActual < usuario.horaSalida);

        }

        if (!esHorarioValido) 
        {
            ViewBag.Error = "Horario no permitido";
            return View(model);
        }


        return RedirectToAction("Menu");

    }

    public IActionResult Menu()
    {
        return View();
    }

    [HttpGet]
    public IActionResult CambiarContrasena()
    {
        return View();
    }

    [HttpPost]
    public IActionResult CambiarContrasena(string usuario, string contrasena, string nuevaContrasena)
    {

        return View();
    }
}