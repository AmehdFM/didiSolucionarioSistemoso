using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SolucionarioSistemoso.Data;
//Para qué se necesitan aquí?
using SolucionarioSistemoso.Models;

namespace SolucionarioSistemoso.Controllers;

public class MaterialesController : Controller
{
    private readonly AppDbContext _context;

    public MaterialesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("/Materiales")]
    public async Task<IActionResult> Index()
    {
        var materiales = await _context.Set<Material>()
            .AsNoTracking()
            .OrderBy(material => material.Titulo)
            .Select(material => new Material
            {
                Id = material.Id,
                Titulo = material.Titulo
            })
            .ToListAsync();

        return View(materiales);
    }

    [HttpGet("/Materiales/Details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var material = await _context.Set<Material>()
            .AsNoTracking()
            .FirstOrDefaultAsync(material => material.Id == id);

        if (material is null)
        {
            return NotFound();
        }

        return View(material);
    }

}
