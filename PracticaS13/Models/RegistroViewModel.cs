using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace PracticaS13.Models
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Por favor seleccione una compra.")]
        public long? Id_Compra {  get; set; }

        [Required(ErrorMessage = "Ingrese el monto del abono.")]
        [RegularExpression(
             @"^[0-9]+(?:[.,][0-9]{1,2})?$",
            ErrorMessage = "Por favor ingrese un monto con un máximo de dos decimales.")]
        public string Abono {  get; set; }
    }
}