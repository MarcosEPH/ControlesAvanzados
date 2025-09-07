using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlesAvanzados.Clases
{
    public class Orden
    {
        public List<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();
        public decimal Total => Detalles.Sum(d => d.Subtotal);
    }
}