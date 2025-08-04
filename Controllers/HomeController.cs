using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VS_tareas.Models;

namespace VS_tareas.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // GET
    public IActionResult Index()
    {
        return View();
    }

    // POST
    [HttpPost]
    public IActionResult Index(JugadorModel jugador)
    {
        ViewBag.Mensaje = $"GRACIAS \"{jugador.Nombre.ToUpper()}\" POR HABERTE REGISTRADO A NUESTRO JUEGO DE LOL";
        return View(jugador);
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
