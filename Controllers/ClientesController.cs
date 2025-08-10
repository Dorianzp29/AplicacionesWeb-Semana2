using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tipo_Datos.Data;
using Tipo_Datos.Models.Entidades;

namespace Tipo_Datos.Controllers
{
    public class ClientesController : Controller
    {
        private readonly DatosDbContext _dbContext;
        public ClientesController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IActionResult> Index(string where)
        {
            var clientes = from c in _dbContext.Clientes
                           select c;

            if (!string.IsNullOrEmpty(where))
            {
                clientes = clientes.Where(c => c.Nombres.Contains(where) ||
                                                c.Email.Contains(where) ||
                                                c.Telefono.Contains(where) ||
                                                c.Direccion.Contains(where) ||
                                                c.Cedula_RUC.Contains(where));
            }

                return View(await clientes.ToListAsync());
        }

        public IActionResult Nuevo() {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> 
            Nuevo([Bind("Nombres,Email,Telefono,Direccion,Cedula_RUC," +
            "Create_At,Update_At,isDelete")] ClientesModel cliente)
        {
            if (ModelState.IsValid)
            {
                _dbContext.Add(cliente);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return  View(cliente);
        }


        public async Task<IActionResult> Editar(int id)
        {
            var cliente = await _dbContext.Clientes.FindAsync(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> 
            Editar(int id, 
            [Bind("Id,Nombres,Email,Telefono,Direccion,Cedula_RUC," +
            "Create_At,Update_At,isDelete")] ClientesModel cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _dbContext.Update(cliente);
                    await _dbContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_dbContext.Clientes.Any(c => c.Id == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Index");
            }
            return View(cliente);
        }
        public IActionResult Eliminar(int id)
        {
            var cliente = _dbContext.Clientes.Find(id);
            if (cliente == null)
            {
                return NotFound();
            }
            return View(cliente);
        }
        [HttpPost]
        public async Task<IActionResult> 
            Eliminar(int id, [Bind("Id,Nombres,Email,Telefono,Direccion,Cedula_RUC," +
            "Create_At,Update_At,isDelete")] ClientesModel cliente)
        {
            if (id != cliente.Id)
            {
                return NotFound();
            }
            var clienteToDelete = await _dbContext.Clientes.FindAsync(id);
            if (clienteToDelete == null)
            {
                return NotFound();
            }
            _dbContext.Clientes.Remove(clienteToDelete);
            await _dbContext.SaveChangesAsync();
            return RedirectToAction("Index");
        }




    }
}


