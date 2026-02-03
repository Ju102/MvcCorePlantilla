using Microsoft.AspNetCore.Mvc;
using MvcCorePlantilla.Models;
using MvcCorePlantilla.Repositories;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MvcCorePlantilla.Controllers
{
    public class HomeController : Controller
    {
        private RepositoryPlantilla repo;

        public HomeController()
        {
            this.repo = new RepositoryPlantilla();
        }

        public IActionResult Index()
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewData["funciones"] = funciones;

            return View();
        }

        [HttpPost]
        public IActionResult Index(string funcion)
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewData["funciones"] = funciones;

            ResumenPlantilla resumen = this.repo.GetInformacionFuncion(funcion);

            return View(resumen);
        }

        public IActionResult Insert()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Insert(int idempleado, string apellido, string funcion, string turno, int salario, int idsala, int idhospital)
        {
            await this.repo.UpsertTrabajadorAsync(idempleado, apellido, funcion, turno, salario, idsala, idhospital);
            return RedirectToAction("Index"); 
        }

        public IActionResult Update(int idempleado)
        {
            Trabajador trabajador = this.repo.GetTrabajadorById(idempleado);
            return View(trabajador);
        }

        [HttpPost]
        public async Task<IActionResult> Update(int idempleado, string apellido, string funcion, string turno, int salario, int idsala, int idhospital)
        {
            await this.repo.UpsertTrabajadorAsync(idempleado, apellido, funcion, turno, salario, idsala, idhospital);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int idempleado)
        {
            await this.repo.DeleteTrabajadorByIdAsync(idempleado);

            return RedirectToAction("Index");
        }
    }
}
