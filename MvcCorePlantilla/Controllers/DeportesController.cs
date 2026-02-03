using Microsoft.AspNetCore.Mvc;
using MvcCorePlantilla.Models;
using MvcCorePlantilla.Repositories;

namespace MvcCorePlantilla.Controllers
{
    public class DeportesController : Controller
    {
        private RepositoryDeportes repo;

        public DeportesController()
        {
            this.repo = new RepositoryDeportes();
        }

        public IActionResult Index()
        {
            List<Usuario> usuarios = this.repo.GetListaUsuarios();
            ViewData["usuarios"] = usuarios;
            return View();
        }

        [HttpPost]
        public IActionResult Index(int idusuario)
        {
            List<Usuario> usuarios = this.repo.GetListaUsuarios();
            ViewData["usuarios"] = usuarios;

            Usuario user = this.repo.GetUsuarioById(idusuario);
            return View(user);
        }
    }
}
