using Microsoft.AspNetCore.Mvc;
using Proyecto_dsw1.Repositories;

namespace Proyecto_dsw1.Controllers
{
    /// <summary>
    /// Controlador genérico. Un solo controlador por entidad hace dos cosas:
    ///   1) VISTAS (HTML):  /Categorias, /Categorias/Create, /Categorias/Edit/5 ...
    ///   2) API REST (JSON): api/categorias  (GET, POST, PUT, DELETE)
    /// Las vistas llaman a la API con fetch (wwwroot/js/crud.js).
    /// </summary>
    public abstract class CrudController<T> : Controller
        where T : class, new()
    {
        protected readonly IRepository<T> _repository;

        protected CrudController(IRepository<T> repository)
        {
            _repository = repository;
        }

        // =====================================================
        //  VISTAS (devuelven HTML)
        // =====================================================

        // GET: /{Entidad}
        [HttpGet]
        public virtual IActionResult Index() => View();

        // GET: /{Entidad}/Create
        [HttpGet]
        public virtual IActionResult Create() => View(new T());

        // GET: /{Entidad}/Edit/5
        [HttpGet]
        public virtual IActionResult Edit(int id) => VistaConId(id);

        // GET: /{Entidad}/Details/5
        [HttpGet]
        public virtual IActionResult Details(int id) => VistaConId(id);

        // GET: /{Entidad}/Delete/5
        [HttpGet]
        public virtual IActionResult Delete(int id) => VistaConId(id);

        protected IActionResult VistaConId(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));

            var modelo = new T();
            typeof(T).GetProperty("Id")?.SetValue(modelo, id);
            return View(modelo);
        }

        // =====================================================
        //  API REST (devuelve JSON)
        //  [controller] se reemplaza por el nombre del controlador:
        //  CategoriasController -> api/categorias
        // =====================================================

        // GET: api/categorias
        [HttpGet("api/[controller]")]
        public virtual async Task<IActionResult> Listar()
        {
            var registros = await _repository.ListarAsync();
            return Ok(registros);
        }

        // GET: api/categorias/5
        [HttpGet("api/[controller]/{id:int}")]
        public virtual async Task<IActionResult> Buscar(int id)
        {
            var registro = await _repository.BuscarPorIdAsync(id);

            if (registro == null)
                return NotFound(new { mensaje = "Registro no encontrado" });

            return Ok(registro);
        }

        // POST: api/categorias
        [HttpPost("api/[controller]")]
        public virtual async Task<IActionResult> Registrar(
            [FromBody] T entidad)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var registro = await _repository.RegistrarAsync(entidad);

            return StatusCode(201, registro);
        }

        // PUT: api/categorias/5
        [HttpPut("api/[controller]/{id:int}")]
        public virtual async Task<IActionResult> Actualizar(
            int id, [FromBody] T entidad)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var existente = await _repository.BuscarPorIdAsync(id);

            if (existente == null)
                return NotFound(new { mensaje = "Registro no encontrado" });

            var propiedadId = typeof(T).GetProperty("Id");

            if (propiedadId == null)
                return BadRequest(new { mensaje = "La entidad no tiene una propiedad Id" });

            propiedadId.SetValue(entidad, id);

            var context = HttpContext.RequestServices
                .GetRequiredService<Proyecto_dsw1.Data.AppDbContext>();

            context.Entry(existente).CurrentValues.SetValues(entidad);
            await context.SaveChangesAsync();

            return Ok(new { mensaje = "Registro actualizado correctamente" });
        }

        // DELETE: api/categorias/5
        [HttpDelete("api/[controller]/{id:int}")]
        public virtual async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _repository.EliminarAsync(id);

            if (!eliminado)
                return NotFound(new { mensaje = "Registro no encontrado" });

            return Ok(new { mensaje = "Registro eliminado correctamente" });
        }
    }
}
