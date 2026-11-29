using Proyecto_dsw1.Models;
using Proyecto_dsw1.Repositories;

namespace Proyecto_dsw1.Controllers
{
    // Vistas: /Productos   |   API: api/productos
    public class ProductosController : CrudController<Producto>
    {
        public ProductosController(IRepository<Producto> repository)
            : base(repository)
        {
        }
    }
}
