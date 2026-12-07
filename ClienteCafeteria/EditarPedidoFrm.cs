using ClienteCafeteria.Models;

namespace ClienteCafeteria
{
    public partial class EditarPedidoFrm : Form
    {
        private readonly bool edicionMultiple;

        public int? NuevaMesa { get; private set; }
        public string? NuevoProducto { get; private set; }
        public int? NuevaCantidad { get; private set; }

        public EditarPedidoFrm()
        {
            InitializeComponent();
        }

        public EditarPedidoFrm(IReadOnlyList<Pedido> pedidos, IEnumerable<string> productos) : this()
        {
            if (pedidos.Count == 0)
            {
                throw new ArgumentException("Se requiere al menos un pedido.", nameof(pedidos));
            }

            foreach (string producto in productos)
            {
                if (!string.IsNullOrWhiteSpace(producto) && !cmbProducto.Items.Contains(producto))
                {
                    cmbProducto.Items.Add(producto);
                }
            }

            Pedido primero = pedidos[0];
            if (!string.IsNullOrWhiteSpace(primero.Producto) && !cmbProducto.Items.Contains(primero.Producto))
            {
                cmbProducto.Items.Add(primero.Producto);
            }

            nudMesa.Value = Math.Clamp(primero.Mesa, (int)nudMesa.Minimum, (int)nudMesa.Maximum);
            nudCantidad.Value = Math.Clamp(primero.Cantidad, (int)nudCantidad.Minimum, (int)nudCantidad.Maximum);

            if (!string.IsNullOrWhiteSpace(primero.Producto))
            {
                cmbProducto.SelectedItem = primero.Producto;
            }
            else if (cmbProducto.Items.Count > 0)
            {
                cmbProducto.SelectedIndex = 0;
            }

            edicionMultiple = pedidos.Count > 1;

            if (edicionMultiple)
            {
                Text = $"Editar {pedidos.Count} pedidos";
                lblInfo.Text = $"Editando {pedidos.Count} pedidos seleccionados. Marca los campos que quieras cambiar:";
                chkMesa.Visible = true;
                chkProducto.Visible = true;
                chkCantidad.Visible = true;
                chkMesa.Checked = false;
                chkProducto.Checked = false;
                chkCantidad.Checked = false;
                ActualizarEstadoCampos();
            }
            else
            {
                Text = $"Editar pedido #{primero.Id}";
                lblInfo.Text = $"Editando pedido #{primero.Id} ({primero.Estado}):";
                chkMesa.Visible = false;
                chkProducto.Visible = false;
                chkCantidad.Visible = false;
                chkMesa.Checked = true;
                chkProducto.Checked = true;
                chkCantidad.Checked = true;
                ActualizarEstadoCampos();
            }
        }

        private void ActualizarEstadoCampos()
        {
            nudMesa.Enabled = chkMesa.Checked;
            cmbProducto.Enabled = chkProducto.Checked;
            nudCantidad.Enabled = chkCantidad.Checked;
        }

        private void chkCampo_CheckedChanged(object? sender, EventArgs e)
        {
            ActualizarEstadoCampos();
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (edicionMultiple && !chkMesa.Checked && !chkProducto.Checked && !chkCantidad.Checked)
            {
                MessageBox.Show(
                    "Marca al menos un campo para actualizar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (chkProducto.Checked && cmbProducto.SelectedItem == null)
            {
                MessageBox.Show(
                    "Debes seleccionar un producto.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            NuevaMesa = chkMesa.Checked ? (int)nudMesa.Value : null;
            NuevoProducto = chkProducto.Checked ? cmbProducto.SelectedItem!.ToString() : null;
            NuevaCantidad = chkCantidad.Checked ? (int)nudCantidad.Value : null;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
