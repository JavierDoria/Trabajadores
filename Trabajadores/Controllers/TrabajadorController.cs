using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Trabajadores.Data;
using Trabajadores.Models;

namespace Trabajadores.Controllers
{
    public class TrabajadorController : Controller
    {
        private readonly AppDbContext _context;

        public TrabajadorController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var lista = _context.Trabajadores
                .FromSqlRaw("EXEC sp_ListarTrabajadores")
                .ToList();

            return View(lista);
        }

        [HttpGet]
        public IActionResult Registrar()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RegistrarPost(Trabajador t)
        {
            if (!ModelState.IsValid)
            {
                return View("Registrar", t);
            }
            if (t.FotoArchivo != null && t.FotoArchivo.Length > 0)
                {
                    string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");

                    if (!Directory.Exists(carpeta))
                        Directory.CreateDirectory(carpeta);

                    string nombreArchivo = Guid.NewGuid() + Path.GetExtension(t.FotoArchivo.FileName);
                    string ruta = Path.Combine(carpeta, nombreArchivo);

                    using (var stream = new FileStream(ruta, FileMode.Create))
                    {
                        t.FotoArchivo.CopyTo(stream);
                    }

                    t.Foto = nombreArchivo;
                }
                else
                {
                    t.Foto = "";
                }

                _context.Database.ExecuteSqlRaw(
                    "EXEC sp_RegistrarTrabajador @Nombres,@Apellidos,@TipoDocumento,@NumeroDocumento,@Sexo,@FechaNacimiento,@Foto,@Direccion",
                    new SqlParameter("@Nombres", t.Nombres),
                    new SqlParameter("@Apellidos", t.Apellidos),
                    new SqlParameter("@TipoDocumento", t.TipoDocumento),
                    new SqlParameter("@NumeroDocumento", t.NumeroDocumento),
                    new SqlParameter("@Sexo", t.Sexo),
                    new SqlParameter("@FechaNacimiento", t.FechaNacimiento),
                    new SqlParameter("@Foto", t.Foto ?? ""),
                    new SqlParameter("@Direccion", t.Direccion)
                );

                return RedirectToAction(nameof(Index));
            }
        
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var trabajador = _context.Trabajadores
                .FromSqlRaw("EXEC sp_ListarTrabajadores")
                .AsEnumerable()
                .FirstOrDefault(x => x.IdTrabajador == id);

            if (trabajador == null)
                return NotFound();

            return View(trabajador);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Trabajador t)
        {
            if (!ModelState.IsValid)
                return View(t);

            var fotoActual = _context.Trabajadores
                .Where(x => x.IdTrabajador == t.IdTrabajador)
                .Select(x => x.Foto)
                .FirstOrDefault();

            if (t.FotoArchivo != null && t.FotoArchivo.Length > 0)
            {
                string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                string nuevoNombre = Guid.NewGuid() + Path.GetExtension(t.FotoArchivo.FileName);
                string ruta = Path.Combine(carpeta, nuevoNombre);

                using (var stream = new FileStream(ruta, FileMode.Create))
                {
                    t.FotoArchivo.CopyTo(stream);
                }
                t.Foto = nuevoNombre; 
            }
            else
            {
                t.Foto = fotoActual;
            }

            _context.Database.ExecuteSqlRaw(
                "EXEC sp_ActualizarTrabajador @IdTrabajador,@Nombres,@Apellidos,@TipoDocumento,@NumeroDocumento,@Sexo,@FechaNacimiento,@Foto,@Direccion",
                new SqlParameter("@IdTrabajador", t.IdTrabajador),
                new SqlParameter("@Nombres", t.Nombres),
                new SqlParameter("@Apellidos", t.Apellidos),
                new SqlParameter("@TipoDocumento", t.TipoDocumento),
                new SqlParameter("@NumeroDocumento", t.NumeroDocumento),
                new SqlParameter("@Sexo", t.Sexo),
                new SqlParameter("@FechaNacimiento", t.FechaNacimiento),
                new SqlParameter("@Foto", t.Foto ?? ""),
                new SqlParameter("@Direccion", t.Direccion)
            );

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_EliminarTrabajador @IdTrabajador",
                new SqlParameter("@IdTrabajador", id)
            );

            return RedirectToAction(nameof(Index));
        }
    }
}