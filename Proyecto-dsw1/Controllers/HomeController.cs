using Microsoft.AspNetCore.Mvc;
using Proyecto_dsw1.Models;
using System.Diagnostics;

namespace Proyecto_dsw1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Registro()
        {
            return View();
        }

        public IActionResult Contacto()
        {
            return View();
        }

        // Los enlaces "Productos" de la tienda llegan aquí: se envía al CRUD (/Productos)
        public IActionResult Productos()
        {
            return RedirectToAction("Index", "Productos");
        }

        



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
