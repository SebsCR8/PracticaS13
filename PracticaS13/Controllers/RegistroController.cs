using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using PracticaS13.Models;

namespace PracticaS13.Controllers
{
    public class RegistroController : Controller
    {
        private readonly PracticaS13Entities db = new PracticaS13Entities();

        [HttpGet]
        public ActionResult Index()
        {
            CargarCompras();
            return View(new RegistroViewModel());
        }

        [HttpGet]
        public ActionResult ObtenerSaldo(long idCompra)
        {
            var compra = db.Principal
                .Where(p => p.Id_Compra == idCompra && p.Estado == "Pendiente")
                .Select(p => new { saldo = p.Saldo })
                .FirstOrDefault();

            if (compra == null)
            {
                return HttpNotFound();
            }

            return Json(compra, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                CargarCompras(modelo.Id_Compra);
                return View(modelo);
            }

            decimal monto;
            bool montoValido = decimal.TryParse(
                modelo.Abono.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out monto);

            if (!montoValido || monto <= 0 || monto > 9999999999999999.99m)
            {
                ModelState.AddModelError("Abono", "Ingrese un monto válido mayor que cero.");
                CargarCompras(modelo.Id_Compra);
                return View(modelo);
            }

            using (var transaccion = db.Database.BeginTransaction(IsolationLevel.Serializable))
            {
                var compra = db.Principal.FirstOrDefault(p => p.Id_Compra == modelo.Id_Compra.Value);

                if (compra == null || compra.Estado != "Pendiente")
                {
                    ModelState.AddModelError("Id_Compra", "La compra ya no está pendiente o no existe.");
                }
                else if (monto > compra.Saldo)
                {
                    ModelState.AddModelError("Abono", "El abono no puede ser mayor que el saldo disponible.");
                }
                else
                {
                    var abono = db.Abonos.Create();
                    abono.Id_Compra = compra.Id_Compra;
                    abono.Monto = monto;
                    abono.Fecha = DateTime.Now;
                    db.Abonos.Add(abono);

                    compra.Saldo -= monto;
                    if (compra.Saldo == 0m)
                    {
                        compra.Estado = "Cancelado";
                    }

                    db.SaveChanges();
                    transaccion.Commit();

                    return RedirectToAction("Index", "Consulta");
                }
            }

            CargarCompras(modelo.Id_Compra);
            return View(modelo);
        }

        private void CargarCompras(long? idSeleccionado = null)
        {
            var compras = db.Principal
                .Where(p => p.Estado == "Pendiente")
                .OrderBy(p => p.Descripcion)
                .Select(p => new { p.Id_Compra, p.Descripcion })
                .ToList();

            ViewBag.Compras = new SelectList(compras, "Id_Compra", "Descripcion", idSeleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}