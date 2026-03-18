using Microsoft.AspNetCore.Mvc;
using NugetPokemonMMT.Models;
using NugetPokemonMMT.Repositories;

namespace PruebaNugetPokemon.Controllers
{
    public class PokemonController : Controller
    {
        private RepositoryPokemon repo;

        public PokemonController(RepositoryPokemon repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            List<Pokemon> pokemones = repo.GetPokemones();
            return View(pokemones);
        }

        public IActionResult FindName()
        {
            return View();
        }

        public IActionResult FindPts()
        {
            return View();
        }

        [HttpPost]
        public IActionResult FindName(string name)
        {
            List<Pokemon> pokemones = repo.FindPokemonesByName(name);
            return View(pokemones);
        }

        [HttpPost]
        public IActionResult FindPts(int pts)
        {
            List<Pokemon> pokemones = repo.FindPokemonesByPts(pts);
            return View(pokemones);
        }
    }
}
