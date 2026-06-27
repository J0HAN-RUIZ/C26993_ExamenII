using C26993_ExamenII.BL;
using C26993_ExamenII.Model;
using Microsoft.AspNetCore.Mvc;

namespace C26993_ExamenII.Controllers
{
    public class MembresiasController : Controller
    {
        private MembresiaBL _bl = new MembresiaBL();

        public IActionResult Index(string identificacion = "")
        {
            var lista = _bl.ObtenerTodas(identificacion);
            ViewBag.Identificacion = identificacion;
            return View(lista);
        }

        public IActionResult Detalle(int id)
        {
            var m = _bl.ObtenerPorId(id);
            return View(m);
        }

        public IActionResult Agregar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Agregar(Membresia m)
        {
            _bl.Agregar(m);
            return RedirectToAction("Index");
        }

        public IActionResult Editar(int id)
        {
            var m = _bl.ObtenerPorId(id);
            return View(m);
        }

        [HttpPost]
        public IActionResult Editar(int id, Membresia m)
        {
            m.Id = id;
            _bl.Editar(m);
            return RedirectToAction("Index");
        }

        public IActionResult Activas(string identificacion = "")
        {
            var lista = _bl.ObtenerActivas(identificacion);
            ViewBag.Identificacion = identificacion;
            return View(lista);
        }

        public IActionResult Vencidas(string identificacion = "")
        {
            var lista = _bl.ObtenerVencidas(identificacion);
            ViewBag.Identificacion = identificacion;
            return View(lista);
        }
    }
}