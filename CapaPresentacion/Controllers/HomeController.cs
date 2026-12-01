using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using CapaPresentacion.Models;

namespace CapaPresentacion.Controllers;

public class HomeController : Controller
{
    // V3 - Eliminar campo sin uso (SonarQube S4487): se quitó el ILogger que se
    // recibía en el constructor y ninguna acción utilizaba.

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
