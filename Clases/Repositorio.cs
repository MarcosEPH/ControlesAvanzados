using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControlesAvanzados.Clases
{
    public static class Repositorio
    {
        public static List<Categoria> Categorias { get; set; } = new List<Categoria>
        {
            new Categoria { Id = 1, Nombre = "Entradas" },
            new Categoria { Id = 2, Nombre = "Principales" },
            new Categoria { Id = 3, Nombre = "Postres" },
            new Categoria { Id = 4, Nombre = "Bebidas" }
        };

        public static List<Platillo> Platillos { get; set; } = new List<Platillo>
        {
            new Platillo { Id = 1, Nombre = "Ensalada", Categoria = Categorias[0], Precio = 25 },
            new Platillo { Id = 2, Nombre = "Pollo asado", Categoria = Categorias[1], Precio = 50 },
            new Platillo { Id = 3, Nombre = "Pastel de chocolate", Categoria = Categorias[2], Precio = 30 },
            new Platillo { Id = 4, Nombre = "Jugo natural", Categoria = Categorias[3], Precio = 15 }
        };
    }
}