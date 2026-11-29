using Microsoft.AspNetCore.Mvc;

namespace Proyecto_dsw1.Controllers
{
    // Vista: /Panel  (menú principal del CRUD)
    public class PanelController : Controller
    {
        public IActionResult Index() => View();
    }
}
