using ControlesAvanzados.Clases;

namespace ControlesAvanzados
{


    public partial class FormOrdenes : Form
    {
        private Orden orden = new Orden();

        public FormOrdenes()
        {
            InitializeComponent();

            dgvPedido.AutoGenerateColumns = false;
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Platillo", HeaderText = "Platillo" });
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Cantidad", HeaderText = "Cantidad" });
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Precio", HeaderText = "Precio" });
            dgvPedido.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Subtotal", HeaderText = "Subtotal" });

     
            cbCategorias.SelectedIndexChanged += CbCategorias_SelectedIndexChanged;
            btnAgregar.Click += BtnAgregar_Click;
            btnEliminar.Click += BtnEliminar_Click;

            CargarCategorias();
            RefrescarPedido();
        }

        private void CargarCategorias()
        {
            cbCategorias.DataSource = null;
            cbCategorias.DataSource = Repositorio.Categorias.ToList();
            cbCategorias.DisplayMember = "Nombre";
            cbCategorias.ValueMember = "Id";
        }

        private void CbCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCategorias.SelectedItem is Categoria cat)
            {
                lbPlatillos.DataSource = null;
                lbPlatillos.DataSource = Repositorio.Platillos.Where(p => p.Categoria.Id == cat.Id).ToList();
                lbPlatillos.DisplayMember = "Nombre";
            }
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            if (lbPlatillos.SelectedItem is Platillo platillo)
            {
                var detalle = orden.Detalles.FirstOrDefault(d => d.Platillo.Id == platillo.Id);
                if (detalle != null)
                {
                    detalle.Cantidad++;
                }
                else
                {
                    orden.Detalles.Add(new DetalleOrden { Platillo = platillo, Cantidad = 1 });
                }
                RefrescarPedido();
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvPedido.CurrentRow != null)
            {
                var cellValue = dgvPedido.CurrentRow.Cells[0].Value;
                string? nombrePlatillo = cellValue as string;
                if (!string.IsNullOrEmpty(nombrePlatillo))
                {
                    var detalle = orden.Detalles.FirstOrDefault(d => d.Platillo.Nombre == nombrePlatillo);
                    if (detalle != null)
                    {
                        orden.Detalles.Remove(detalle);
                        RefrescarPedido();
                    }
                }
            }
        }

        private void RefrescarPedido()
        {
            dgvPedido.DataSource = null;
            dgvPedido.DataSource = orden.Detalles.Select(d => new
            {
                Platillo = d.Platillo.Nombre,
                d.Cantidad,
                Precio = d.Precio,
                Subtotal = d.Subtotal
            }).ToList();

            lblTotal.Text = $"Total: Q{orden.Total:0.00}";
        }
    }
}