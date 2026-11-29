using Proyecto_dsw1.Models;
using Proyecto_dsw1.Repositories;

namespace Proyecto_dsw1.Controllers
{
    // Vistas: /Roles   |   API: api/roles
    public class RolesController : CrudController<Rol>
    {
        public RolesController(IRepository<Rol> repository)
            : base(repository)
        {
        }
    }
}
