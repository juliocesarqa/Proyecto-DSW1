
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_dsw1.Data;
using Proyecto_dsw1.DTOs;
using Proyecto_dsw1.Models;

namespace Proyecto_dsw1.Controllers
{
    /// <summary>
    /// Un solo controlador para Usuarios:
    ///   VISTAS (HTML): /Usuarios, /Usuarios/Create, /Usuarios/Edit/5 ...
    ///   API (JSON):    api/usuarios, api/usuarios/registrar ...
    /// </summary>
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        // =====================================================
        //  VISTAS (devuelven HTML)
        // =====================================================

        // GET: /Usuarios
        [HttpGet]
        public IActionResult Index() => View();

        // GET: /Usuarios/Create   (usa RegistrarUsuarioDto)
        [HttpGet]
        public IActionResult Create()
            => View(new RegistrarUsuarioDto { fechaNacimiento = DateTime.Today.AddYears(-18) });

        // GET: /Usuarios/Edit/5   (usa ActualizarUsuarioDto: la clave es opcional)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            return View(new ActualizarUsuarioDto { Id = id });
        }

        // GET: /Usuarios/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            return View(new Usuario { Id = id });
        }

        // GET: /Usuarios/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));
            return View(new Usuario { Id = id });
        }

        // =====================================================
        //  API REST (devuelve JSON)
        // =====================================================

        // GET: api/usuarios  (no devuelve la contraseña)
        [HttpGet("api/usuarios")]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _context.Usuarios
                .AsNoTracking()
                .Select(u => new
                {
                    u.Id,
                    u.nombre,
                    u.correo,
                    u.documentoIdentidad,
                    u.fechaNacimiento,
                    u.RolId,
                    u.fechaRegistro
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // GET: api/usuarios/5
        [HttpGet("api/usuarios/{id:int}")]
        public async Task<IActionResult> Buscar(int id)
        {
            var usuario = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.nombre,
                    u.correo,
                    u.documentoIdentidad,
                    u.fechaNacimiento,
                    u.RolId,
                    u.fechaRegistro
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            return Ok(usuario);
        }

        // PUT: api/usuarios/5
        [HttpPut("api/usuarios/{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id, [FromBody] ActualizarUsuarioDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            if (dto.fechaNacimiento.Date > DateTime.Today)
                return BadRequest(new { mensaje = "La fecha de nacimiento no es válida" });

            var correo = dto.correo.Trim().ToLowerInvariant();

            bool correoEnUso = await _context.Usuarios
                .AnyAsync(u => u.correo == correo && u.Id != id);

            if (correoEnUso)
                return Conflict(new { mensaje = "El correo ya está registrado por otro usuario" });

            usuario.nombre = dto.nombre.Trim();
            usuario.correo = correo;
            usuario.documentoIdentidad = dto.documentoIdentidad.Trim();
            usuario.fechaNacimiento = dto.fechaNacimiento;
            usuario.RolId = dto.RolId;

            if (!string.IsNullOrWhiteSpace(dto.clave))
                usuario.clave = _passwordHasher.HashPassword(usuario, dto.clave);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario actualizado correctamente" });
        }

        // DELETE: api/usuarios/5
        [HttpDelete("api/usuarios/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);

            if (usuario == null)
                return NotFound(new { mensaje = "Usuario no encontrado" });

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Usuario eliminado correctamente" });
        }

        // POST: api/usuarios/login
        [HttpPost("api/usuarios/login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var correo = dto.correo.Trim().ToLowerInvariant();

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.correo == correo);

            if (usuario == null)
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos" });

            PasswordVerificationResult resultado;
            try
            {
                resultado = _passwordHasher.VerifyHashedPassword(
                    usuario, usuario.clave, dto.clave);
            }
            catch (FormatException)
            {
                // La clave guardada no es un hash válido (registro antiguo)
                resultado = PasswordVerificationResult.Failed;
            }

            if (resultado == PasswordVerificationResult.Failed)
                return Unauthorized(new { mensaje = "Correo o contraseña incorrectos" });

            return Ok(new
            {
                mensaje = "Inicio de sesión correcto",
                usuario.Id,
                usuario.nombre,
                usuario.RolId
            });
        }

        // POST: api/usuarios/registrar
        [HttpPost("api/usuarios/registrar")]
        public async Task<IActionResult> Registrar(
            [FromBody] RegistrarUsuarioDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (dto.fechaNacimiento.Date > DateTime.Today)
                return BadRequest(new
                {
                    mensaje = "La fecha de nacimiento no es válida"
                });

            var correo = dto.correo.Trim().ToLowerInvariant();

            bool existe = await _context.Usuarios
                .AnyAsync(u => u.correo == correo);

            if (existe)
                return Conflict(new
                {
                    mensaje = "El correo ya está registrado"
                });

            var usuario = new Usuario
            {
                nombre = dto.nombre.Trim(),
                correo = correo,
                documentoIdentidad = dto.documentoIdentidad.Trim(),
                fechaNacimiento = dto.fechaNacimiento,
                RolId = 2,
                fechaRegistro = DateTime.Now
            };

            usuario.clave = _passwordHasher.HashPassword(
                usuario, dto.clave);

            _context.Usuarios.Add(usuario);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new
                {
                    mensaje = "Error al guardar en la base de datos: "
                              + (ex.InnerException?.Message ?? ex.Message)
                });
            }

            return StatusCode(201, new
            {
                mensaje = "Usuario registrado correctamente",
                usuario.Id,
                usuario.nombre,
                usuario.correo,
                usuario.RolId
            });
        }
    }
}
