using Microsoft.AspNetCore.Mvc;
using PIMIV.Models;
using PIMIV.Services;

namespace PIMIV.Controllers
{
    public class ChamadosController : Controller
    {
        private readonly IChamadoService _service;

        public ChamadosController(IChamadoService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var chamados = _service.Listar();
            return View(chamados);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(Chamado chamado)
        {
            if (ModelState.IsValid)
            {
                _service.Criar(chamado);
                return RedirectToAction(nameof(Index));
            }
            return View(chamado);
        }
    }
}