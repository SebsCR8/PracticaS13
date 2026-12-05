using System.Linq;
using System.Web.Mvc;
using PracticaS13.Models;

namespace PracticaS13.Controllers
{
    // Módulo de Consulta.
    // Muestra todas las compras de la tabla Principal sin importar su estado.
    public class ConsultaController : Controller
    {
        // GET: Consulta
        public ActionResult Index()
        {
            using (var contexto = new PracticaS13Entities())
            {
                // Orden: 1) Pendiente, 2) Cancelado, 3) cualquier otro estado.
                // Dentro de cada estado se ordena por el código de compra.
                var compras = contexto.Principal
                    .OrderBy(p => p.Estado == "Pendiente" ? 0
                                : p.Estado == "Cancelado" ? 1
                                : 2)
                    .ThenBy(p => p.Id_Compra)
                    .ToList();

                return View(compras);
            }
        }
    }
}
