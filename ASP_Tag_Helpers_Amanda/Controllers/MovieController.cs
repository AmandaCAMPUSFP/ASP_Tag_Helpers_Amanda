using Microsoft.AspNetCore.Mvc;
using ASP_Tag_Helpers_Amanda.Models; 
using System.Collections.Generic;
using System.Linq;

namespace ASP_Tag_Helpers_Amanda.Controllers
{
    public class MovieController : Controller
    {
        private static List<Movie> movieList = new List<Movie>();

        // GET: Listado
        public IActionResult Index()
        {
            return View(movieList);
        }

        // GET: Crear
        public IActionResult Create()
        {
            return View();
        }

        // POST: Crear
        [HttpPost]
        public IActionResult Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                movie.ID = movieList.Count > 0 ? movieList.Max(m => m.ID) + 1 : 1;
                movieList.Add(movie);
                return RedirectToAction("Index");
            }
            return View(movie);
        }
    }
}
