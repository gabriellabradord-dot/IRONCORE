using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CafeC.Pages;

public class ErrorModel : PageModel
{
    public int Codigo { get; private set; } = StatusCodes.Status500InternalServerError;
    public string Titulo { get; private set; } = "Algo salió mal";
    public string Mensaje { get; private set; } = "Ocurrió un error inesperado mientras procesábamos tu solicitud.";
    public string? RequestId { get; private set; }
    public bool MostrarRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet(int? code)
    {
        Codigo = code ?? StatusCodes.Status500InternalServerError;
        Response.StatusCode = Codigo;
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;

        switch (Codigo)
        {
            case StatusCodes.Status404NotFound:
                Titulo = "Página no encontrada";
                Mensaje = "La dirección que buscas no existe o el registro fue eliminado. Revisa el enlace o vuelve al panel principal.";
                break;
            case StatusCodes.Status403Forbidden:
                Titulo = "Acceso denegado";
                Mensaje = "No tienes permisos para acceder a este recurso.";
                break;
            case StatusCodes.Status400BadRequest:
                Titulo = "Solicitud inválida";
                Mensaje = "La solicitud enviada no es válida. Verifica los datos e inténtalo nuevamente.";
                break;
            default:
                Titulo = "Error interno del servidor";
                Mensaje = "Estamos trabajando para resolver el problema. Inténtalo de nuevo en unos momentos.";
                break;
        }
    }
}
