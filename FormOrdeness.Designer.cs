namespace ControlesAvanzados
{
    partial class FormOrdenes
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            cbCategorias = new ComboBox();
            lbPlatillos = new ListBox();
            btnAgregar = new Button();
            btnEliminar = new Button();
            dgvPedido = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).BeginInit();
            SuspendLayout();
            // 
            // cbCategorias
            // 
            cbCategorias.BackColor = Color.IndianRed;
            cbCategorias.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCategorias.FormattingEnabled = true;
            cbCategorias.Location = new Point(12, 12);
            cbCategorias.Name = "cbCategorias";
            cbCategorias.Size = new Size(207, 28);
            cbCategorias.TabIndex = 0;
            // 
            // lbPlatillos
            // 
            lbPlatillos.BackColor = Color.IndianRed;
            lbPlatillos.FormattingEnabled = true;
            lbPlatillos.Location = new Point(13, 46);
            lbPlatillos.Name = "lbPlatillos";
            lbPlatillos.Size = new Size(206, 444);
            lbPlatillos.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.Coral;
            btnAgregar.ForeColor = Color.Gold;
            btnAgregar.Location = new Point(393, 428);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(112, 50);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Coral;
            btnEliminar.ForeColor = Color.Gold;
            btnEliminar.Location = new Point(511, 428);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(124, 50);
            btnEliminar.TabIndex = 3;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // dgvPedido
            // 
            dgvPedido.AllowUserToAddRows = false;
            dgvPedido.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedido.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedido.Location = new Point(225, 12);
            dgvPedido.Name = "dgvPedido";
            dgvPedido.ReadOnly = true;
            dgvPedido.RowHeadersWidth = 51;
            dgvPedido.Size = new Size(1074, 369);
            dgvPedido.TabIndex = 4;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = SystemColors.ButtonHighlight;
            lblTotal.Location = new Point(244, 395);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(87, 20);
            lblTotal.TabIndex = 5;
            lblTotal.Text = "Total: Q0.00";
            // 
            // FormOrdenes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(1311, 554);
            Controls.Add(lblTotal);
            Controls.Add(dgvPedido);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(lbPlatillos);
            Controls.Add(cbCategorias);
            Name = "FormOrdenes";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvPedido).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbCategorias;
        private ListBox lbPlatillos;
        private Button btnAgregar;
        private Button btnEliminar;
        private DataGridView dgvPedido;
        private Label lblTotal;
    }
}
