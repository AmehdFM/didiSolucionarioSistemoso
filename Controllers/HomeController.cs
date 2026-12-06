using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SolucionarioSistemoso.Models;
using SolucionarioSistemoso.Services;

namespace SolucionarioSistemoso.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MaterialService _materialService;
        private readonly AuthService _authService;

        public HomeController(ILogger<HomeController> logger, MaterialService materialService, AuthService authService)
        {
            _logger = logger;
            _materialService = materialService;
            _authService = authService;
        }

        /*
        public IActionResult Index()
        {
            ViewData["Materiales"] = _materialService.GetAllMaterials();
            ViewData["Etiquetas"] = _materialService.GetAllEtiquetas();
            return View();
        }*/

        public IActionResult Index(string? busqueda)
        {
            var texto = busqueda?.Trim() ?? string.Empty;
            var materiales = _materialService.GetAllMaterials();

            if (texto.Length > 0)
            {
                materiales = materiales
                    .Where(material => material.Titulo.Contains(
                        texto, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewData["Materiales"] = materiales;
            ViewData["Etiquetas"] = _materialService.GetAllEtiquetas();
            ViewData["Busqueda"] = texto;

            return View();
        }

        public IActionResult Material(int id, string? busqueda)
        {
            var material = _materialService.GetMaterial(id);
            if (material == null)
            {
                return NotFound();
            }

            ViewData["Title"] = material.Titulo;

            ViewData["Busqueda"] = busqueda;
            return View(material);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string correo, string contrasena)
        {
            var usuario = _authService.IniciarSesion(correo, contrasena);
            if (usuario == null)
            {
                ViewData["Error"] = "Correo o contraseña incorrectos.";
                return View();
            }

            return RedirectToAction("Materiales");
        }

        public IActionResult Materiales()
        {
            ViewData["Materiales"] = _materialService.GetAllMaterials();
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
}
