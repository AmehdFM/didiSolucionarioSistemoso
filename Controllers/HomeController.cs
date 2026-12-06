using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SolucionarioSistemoso.Models;
using SolucionarioSistemoso.Services;

namespace SolucionarioSistemoso.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly MaterialService _materialService = new MaterialService();

        public HomeController(ILogger<HomeController> logger, MaterialService materialService)
        {
            _logger = logger;
            _materialService = materialService;
        }

        public IActionResult Index()
        {
            ViewData["Materiales"] = _materialService.GetAllMaterials();
            ViewData["Etiquetas"] = _materialService.GetAllEtiquetas();
            return View();
        }

        public IActionResult Material(int id)
        {
            var material = _materialService.GetMaterial(id);
            if (material == null)
            {
                return NotFound();
            }

            ViewData["Title"] = material.Titulo;

            return View(material);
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
