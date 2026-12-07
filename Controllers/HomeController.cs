using System.Diagnostics;
using Markdig;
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
            var materiales = _materialService.GetAllMaterials(false);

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
            //var material = _materialService.GetMaterial(id);
            var material = _materialService.GetMaterial(id, soloPublicados: true);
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

        /*
        public IActionResult Materiales()
        {
            //ViewData["Materiales"] = _materialService.GetAllMaterials();
            ViewData["Materiales"] = _materialService.GetAllMaterials(false);
            ViewData["Sugerencias"] = _materialService.GetAllMaterials(true);
            return View();
        }*/
        public IActionResult Materiales(bool sugeridos = false)
        {
            ViewData["Materiales"] = _materialService.GetAllMaterials(sugeridos);
            ViewData["Sugeridos"] = sugeridos;
            return View();
        }

        [HttpPost]
        public IActionResult EliminarMaterial(int id)
        {
            if (!_materialService.EliminarMaterial(id))
            {
                return NotFound();
            }

            return RedirectToAction("Materiales");
        }

        public IActionResult EditorMaterial(int id = 0)
        {
            var material = id == 0 ? new Material() : _materialService.GetMaterial(id);
            if (material == null)
            {
                return NotFound();
            }

            material.Contenido.TryAdd("enunciado", string.Empty);
            material.Contenido.TryAdd("procedimiento", string.Empty);
            ViewData["TiposContenido"] = _materialService.GetAllTiposContenido();
            ViewData["ContainerClass"] = "container-fluid";
            return View(material);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditorMaterial(Material material, bool aceptar = false)
        {
            material.is_suggested = false;

            if (material.Id != 0)
            {
                var actual = _materialService.GetMaterial(material.Id);
                if (actual is null)
                {
                    return NotFound();
                }

                material.is_suggested = actual.is_suggested;
            }

            if (aceptar && !material.is_suggested)
            {
                return Conflict("La sugerencia ya no está pendiente.");
            }

            var tipos = _materialService.GetAllTiposContenido();
            if (!tipos.Any(tipo => tipo.Id == material.TipoContenidoId))
            {
                ModelState.AddModelError("TipoContenidoId", "Selecciona un tipo de contenido.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["TiposContenido"] = tipos;
                ViewData["ContainerClass"] = "container-fluid";
                return View(material);
            }

            material.Titulo = material.Titulo.Trim();

            if (aceptar)
            {
                if (!_materialService.AceptarSugerencia(material))
                {
                    return Conflict("La sugerencia ya no está pendiente.");
                }

                return RedirectToAction(nameof(Materiales), new { sugeridos = true });
            }

            if (!_materialService.GuardarMaterial(material))
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Materiales));
        }

        [HttpPost]
        public IActionResult VistaPrevia(string? contenido)
        {
            var pipeline = new MarkdownPipelineBuilder().UseAdvancedExtensions().DisableHtml().Build();
            return Content(Markdown.ToHtml(contenido ?? string.Empty, pipeline), "text/html");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }



        //Para sugerencias
        [HttpGet]
        public IActionResult EditorPublico()
        {
            var material = new Material();
            material.Contenido.TryAdd("enunciado", string.Empty);
            material.Contenido.TryAdd("procedimiento", string.Empty);

            ViewData["TiposContenido"] = _materialService.GetAllTiposContenido();
            ViewData["ContainerClass"] = "container-fluid";
            return View(material);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditorPublico(
            [Bind("Titulo,TipoContenidoId,Contenido")] Material material)
        {
            var tipos = _materialService.GetAllTiposContenido();
            material.Titulo = material.Titulo?.Trim() ?? string.Empty;

            if (material.Titulo.Length == 0 || material.Titulo.Length > 200)
            {
                ModelState.AddModelError(nameof(material.Titulo),
                    "Escribe un título de hasta 200 caracteres.");
            }

            if (!tipos.Any(tipo => tipo.Id == material.TipoContenidoId))
            {
                ModelState.AddModelError(nameof(material.TipoContenidoId),
                    "Selecciona un tipo de contenido.");
            }

            material.Contenido.TryAdd("enunciado", string.Empty);
            material.Contenido.TryAdd("procedimiento", string.Empty);

            if (!ModelState.IsValid)
            {
                ViewData["TiposContenido"] = tipos;
                ViewData["ContainerClass"] = "container-fluid";
                return View(material);
            }

            _materialService.GuardarSugerencia(
                material.Titulo, material.TipoContenidoId, material.Contenido);

            TempData["Mensaje"] = "Tu sugerencia quedó pendiente de revisión.";
            return RedirectToAction(nameof(Index));
        }
    }
}
