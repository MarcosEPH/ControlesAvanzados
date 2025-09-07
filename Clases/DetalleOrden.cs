using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlesAvanzados.Clases
{
    public class DetalleOrden
    {
        public Platillo Platillo { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio => Platillo.Precio;
        public decimal Subtotal => Cantidad * Precio;
    }
}