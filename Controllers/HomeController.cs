using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TAREA_N2_ZAPATA.Models; // ¡Esta línea es la clave!
using System.Collections.Generic;
using System.Linq;

namespace TAREA_N2_ZAPATA.Controllers;
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    // Datos simulados de TMDb
    private static List<Pelicula> _peliculas = new List<Pelicula>
    {
        new Pelicula { Titulo = "Duna", Categoria = "Ciencia Ficción", Raza = "Humano", Anio = 2021 },
        new Pelicula { Titulo = "Mad Max: Furia en la Carretera", Categoria = "Acción", Raza = "Humano", Anio = 2015 },
        new Pelicula { Titulo = "Vengadores: Endgame", Categoria = "Acción", Raza = "Humano", Anio = 2019 },
        new Pelicula { Titulo = "Spider-Man: A Través del Spider-Verso", Categoria = "Animación", Raza = "Mutante", Anio = 2023 },
        new Pelicula { Titulo = "El Viaje de Chihiro", Categoria = "Animación", Raza = "Espíritu", Anio = 2001 },
        new Pelicula { Titulo = "Toy Story", Categoria = "Animación", Raza = "Juguete", Anio = 1995 },
        new Pelicula { Titulo = "El Origen", Categoria = "Ciencia Ficción", Raza = "Humano", Anio = 2010 },
        new Pelicula { Titulo = "Interstellar", Categoria = "Ciencia Ficción", Raza = "Humano", Anio = 2014 },
        new Pelicula { Titulo = "Gladiator", Categoria = "Acción", Raza = "Humano", Anio = 2000 }
    };

    // 1. Muestra las categorías y, opcionalmente, las películas de una categoría.
    public IActionResult Index(string categoria)
    {
        ViewBag.Categorias = _peliculas.Select(p => p.Categoria).Distinct().ToList();

        if (!string.IsNullOrEmpty(categoria))
        {
            ViewBag.PeliculasFiltradas = _peliculas.Where(p => p.Categoria == categoria).ToList();
        }
        
        return View();
    }

    // 2. GET: Muestra el formulario para agregar una nueva película.
    [HttpGet]
    public IActionResult AgregarPelicula()
    {
        ViewBag.Categorias = _peliculas.Select(p => p.Categoria).Distinct().ToList();
        return View();
    }

    // 2. POST: Procesa el formulario para agregar la película (con validación).
    [HttpPost]
    public IActionResult AgregarPelicula(NuevaPeliculaViewModel model)
    {
        if (ModelState.IsValid)
        {
            // Aquí iría la lógica para procesar la sugerencia.
            // Redirigimos a la vista de agradecimiento.
            return RedirectToAction("Agradecimiento");
        }
        
        // Si el modelo no es válido, volvemos a mostrar el formulario con los errores
        ViewBag.Categorias = _peliculas.Select(p => p.Categoria).Distinct().ToList();
        return View(model);
    }

    // 3. Muestra el mensaje de agradecimiento.
    public IActionResult Agradecimiento()
    {
        return View();
    }

    // Acciones de tu plantilla por defecto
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