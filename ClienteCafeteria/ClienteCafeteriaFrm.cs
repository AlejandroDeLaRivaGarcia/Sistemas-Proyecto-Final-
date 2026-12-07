using ClienteCafeteria.Models;
using System.Net.Http.Json;

namespace ClienteCafeteria
{
    public partial class ClienteCafeteriaFrm : Form
    {
        // Cliente HTTP compartido para comunicarse con ServidorCafeteria
        private static readonly HttpClient cliente = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7047/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        // Evita operaciones simultáneas sobre el formulario y los grids
        private bool operacionEnCurso = false;

        public ClienteCafeteriaFrm()
        {
            InitializeComponent();
        }

        private void HabilitarBotones(bool habilitados)
        {
            btnRegistrar.Enabled = habilitados;
            btnActualizarCaja.Enabled = habilitados;
            btnEntregar.Enabled = habilitados;
            btnActualizarCocina.Enabled = habilitados;
            btnPreparar.Enabled = habilitados;
            btnListo.Enabled = habilitados;
            tlpBotonesCaja.Enabled = habilitados;
            tlpBotonesCocina.Enabled = habilitados;
        }

        private static HashSet<int> ObtenerIdsSeleccionados(DataGridView grid)
        {
            return grid.SelectedRows.Cast<DataGridViewRow>()
                .Select(fila => fila.DataBoundItem).OfType<Pedido>().Select(p => p.Id).ToHashSet();
        }

        private static void RestaurarSeleccion(DataGridView grid, HashSet<int> ids)
        {
            grid.ClearSelection();

            foreach (DataGridViewRow fila in grid.Rows)
            {
                if (fila.DataBoundItem is Pedido pedido && ids.Contains(pedido.Id))
                {
                    fila.Selected = true;
                }
            }
        }

        // Consulta los pedidos del servidor (GET) y actualiza Caja y Cocina
        private async Task CargarPedidosAsync(bool mostrarErrores = true)
        {
            try
            {
                lblEstado.Text = "Estado: Consultando servidor...";
                lblEstado.ForeColor = Color.Orange;

                List<Pedido>? pedidos =
                    await cliente.GetFromJsonAsync<List<Pedido>>("api/pedidos");

                pedidos ??= new List<Pedido>();

                List<Pedido> pedidosCaja = pedidos
                    .OrderBy(p => p.Id)
                    .ToList();

                List<Pedido> pedidosCocina = pedidosCaja
                    .Where(p => p.Estado != "Entregado")
                    .ToList();

                HashSet<int> idCajaSeleccionado = ObtenerIdsSeleccionados(dgvPedidosCaja);
                HashSet<int> idCocinaSeleccionado = ObtenerIdsSeleccionados(dgvPedidosCocina);

                dgvPedidosCaja.DataSource = pedidosCaja;
                RestaurarSeleccion(dgvPedidosCaja, idCajaSeleccionado);

                dgvPedidosCocina.DataSource = pedidosCocina;
                RestaurarSeleccion(dgvPedidosCocina, idCocinaSeleccionado);

                lblPendientes.Text = pedidosCocina
                    .Count(p => p.Estado == "Pendiente")
                    .ToString();

                lblPreparacion.Text = pedidosCocina
                    .Count(p => p.Estado == "En preparación")
                    .ToString();

                lblListos.Text = pedidosCocina
                    .Count(p => p.Estado == "Listo")
                    .ToString();

                lblEstado.Text = "Estado: Conectado al servidor";
                lblEstado.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Estado: Error de conexión";
                lblEstado.ForeColor = Color.Red;

                if (mostrarErrores)
                {
                    MessageBox.Show(
                        ex.Message,
                        "Error al consultar pedidos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private async Task ActualizarPedidosAsync(bool mostrarErrores = true)
        {
            if (operacionEnCurso)
            {
                return;
            }

            operacionEnCurso = true;
            HabilitarBotones(false);

            try
            {
                await CargarPedidosAsync(mostrarErrores);
            }
            finally
            {
                operacionEnCurso = false;
                HabilitarBotones(true);
            }
        }

        private async void ClienteCafeteriaFrm_Load(object? sender, EventArgs e)
        {
            if (cmbProducto.Items.Count > 0)
            {
                cmbProducto.SelectedIndex = 0;
            }

            lblActualizacion.Text = "Actualización automática: 5 segundos";

            await ActualizarPedidosAsync(false);
            timerActualizacion.Start();
        }

        private async void timerActualizacion_Tick(object? sender, EventArgs e)
        {
            await ActualizarPedidosAsync(false);
        }

        private async void btnActualizar_Click(object? sender, EventArgs e)
        {
            await ActualizarPedidosAsync();
        }

        // Alternar entre selección simple (ComboBox) y selección múltiple (CheckedListBox)
        private void chkVariosProductos_CheckedChanged(object? sender, EventArgs e)
        {
            bool varios = chkVariosProductos.Checked;
            cmbProducto.Enabled = !varios;
            clbProductos.Enabled = varios;
        }

        private static async Task<(string producto, bool correcto, string error)> EnviarPedidoAsync(
            int mesa,
            string producto,
            int cantidad)
        {
            try
            {
                CrearPedidoRequest solicitud = new CrearPedidoRequest
                {
                    Mesa = mesa,
                    Producto = producto,
                    Cantidad = cantidad
                };

                using HttpResponseMessage respuesta =
                    await cliente.PostAsJsonAsync("api/pedidos", solicitud);

                string error = respuesta.IsSuccessStatusCode
                    ? ""
                    : await respuesta.Content.ReadAsStringAsync();

                return (producto, respuesta.IsSuccessStatusCode, error);
            }
            catch (Exception ex)
            {
                return (producto, false, ex.Message);
            }
        }

        // Registrar uno o varios pedidos desde Caja (POST)
        private async void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (operacionEnCurso)
            {
                return;
            }

            List<string> productosSeleccionados;

            if (chkVariosProductos.Checked)
            {
                productosSeleccionados = clbProductos.CheckedItems
                    .Cast<object>()
                    .Select(p => p.ToString() ?? "")
                    .Where(p => !string.IsNullOrWhiteSpace(p))
                    .ToList();

                if (productosSeleccionados.Count == 0)
                {
                    MessageBox.Show(
                        "Debes seleccionar al menos un producto.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }
            else
            {
                if (cmbProducto.SelectedItem == null)
                {
                    MessageBox.Show(
                        "Debes seleccionar un producto.",
                        "Aviso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                productosSeleccionados = new List<string>
                {
                    cmbProducto.SelectedItem.ToString()!
                };
            }

            int mesa = (int)nudMesa.Value;
            int cantidad = (int)nudCantidad.Value;

            operacionEnCurso = true;
            HabilitarBotones(false);

            try
            {
                lblEstado.Text = productosSeleccionados.Count == 1
                    ? "Estado: Enviando pedido..."
                    : $"Estado: Enviando {productosSeleccionados.Count} pedidos...";
                lblEstado.ForeColor = Color.Orange;

                var resultados = await Task.WhenAll(
                    productosSeleccionados.Select(p => EnviarPedidoAsync(mesa, p, cantidad)));

                int correctos = resultados.Count(r => r.correcto);
                int errores = resultados.Length - correctos;

                if (chkVariosProductos.Checked)
                {
                    foreach (var resultado in resultados.Where(r => r.correcto))
                    {
                        int indice = clbProductos.Items.IndexOf(resultado.producto);
                        if (indice >= 0)
                        {
                            clbProductos.SetItemChecked(indice, false);
                        }
                    }
                }

                if (errores == 0)
                {
                    lblEstado.Text = "Estado: Conectado al servidor";
                    lblEstado.ForeColor = Color.Green;

                    string mensaje = correctos == 1
                        ? "Pedido registrado correctamente."
                        : $"Se han registrado {correctos} pedidos.";

                    MessageBox.Show(
                        mensaje,
                        "Pedido registrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    nudCantidad.Value = 1;
                }
                else
                {
                    lblEstado.Text = "Estado: Pedido rechazado";
                    lblEstado.ForeColor = Color.Red;

                    string detalles = string.Join(
                        Environment.NewLine,
                        resultados
                            .Where(r => !r.correcto)
                            .Select(r => $"{r.producto}: {r.error}"));

                    string mensajeError = resultados.Length == 1
                        ? resultados[0].error
                        : $"Enviados: {correctos}\nFallidos: {errores}\n\n{detalles}";

                    MessageBox.Show(
                        mensajeError,
                        "Error al registrar pedido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

                await CargarPedidosAsync();
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Estado: Error de comunicación";
                lblEstado.ForeColor = Color.Red;

                MessageBox.Show(
                    ex.Message,
                    "Error de comunicación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                operacionEnCurso = false;
                HabilitarBotones(true);
            }
        }

        private async void btnEditarCaja_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCaja, borrar: false);
        }

        private async void btnBorrarCaja_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCaja, borrar: true);
        }

        private async void btnEditarCocina_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCocina, borrar: false);
        }

        private async void btnBorrarCocina_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCocina, borrar: true);
        }

        private async Task GestionarPedidosAsync(DataGridView grid, bool borrar, string? estado = null)
        {
            if (operacionEnCurso)
            {
                return;
            }

            List<Pedido> pedidos = grid.SelectedRows.Cast<DataGridViewRow>()
                .Select(fila => fila.DataBoundItem).OfType<Pedido>().OrderBy(p => p.Id).ToList();
            if (pedidos.Count == 0)
            {
                MessageBox.Show(this, "Selecciona al menos un pedido.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            operacionEnCurso = true;
            HabilitarBotones(false);

            try
            {
                var solicitud = new ActualizarPedidoRequest
                {
                    Ids = pedidos.Select(p => p.Id).ToArray(),
                    Estado = estado
                };

                using var peticion = new HttpRequestMessage(HttpMethod.Patch, "api/pedidos/lote");

                if (borrar || estado == "Entregado")
                {
                    string accion = borrar ? "Borrar" : "Entregar";
                    string ids = string.Join(", ", solicitud.Ids);
                    if (MessageBox.Show(this, $"¿{accion} los pedidos seleccionados ({ids})?",
                        "Confirmar operación", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                        MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    {
                        return;
                    }
                }

                if (borrar)
                {
                    peticion.Method = HttpMethod.Delete;
                    peticion.Content = JsonContent.Create(solicitud.Ids);
                }
                else
                {
                    if (estado == null)
                    {
                        using var editor = new EditarPedidoFrm(pedidos, cmbProducto.Items.Cast<string>());
                        if (editor.ShowDialog(this) != DialogResult.OK)
                        {
                            return;
                        }

                        solicitud.Mesa = editor.NuevaMesa;
                        solicitud.Producto = editor.NuevoProducto;
                        solicitud.Cantidad = editor.NuevaCantidad;
                    }

                    peticion.Content = JsonContent.Create(solicitud);
                }

                using HttpResponseMessage respuesta = await cliente.SendAsync(peticion);
                if (!respuesta.IsSuccessStatusCode)
                {
                    string error = await respuesta.Content.ReadAsStringAsync();
                    MessageBox.Show(this, error, "Error al gestionar pedidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    string resultado = borrar ? "borrados" : "actualizados";
                    MessageBox.Show(this, $"Pedidos {resultado}: {pedidos.Count}.", "Pedidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                await CargarPedidosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error de comunicación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                operacionEnCurso = false;
                HabilitarBotones(true);
            }
        }

        private async void btnEntregar_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCaja, borrar: false, estado: "Entregado");
        }

        private async void btnPreparar_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCocina, borrar: false, estado: "En preparación");
        }

        private async void btnListo_Click(object? sender, EventArgs e)
        {
            await GestionarPedidosAsync(dgvPedidosCocina, borrar: false, estado: "Listo");
        }
    }
}
