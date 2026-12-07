namespace ClienteCafeteria
{
    partial class ClienteCafeteriaFrm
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
            components = new System.ComponentModel.Container();
            tlpPrincipal = new TableLayoutPanel();
            lblTitulo = new Label();
            tlpContenido = new TableLayoutPanel();
            grpSeccionCaja = new GroupBox();
            tlpCaja = new TableLayoutPanel();
            grpNuevoPedido = new GroupBox();
            tlpNuevoPedido = new TableLayoutPanel();
            lblMesa = new Label();
            lblProducto = new Label();
            lblCantidad = new Label();
            nudMesa = new NumericUpDown();
            cmbProducto = new ComboBox();
            nudCantidad = new NumericUpDown();
            btnRegistrar = new Button();
            chkVariosProductos = new CheckBox();
            clbProductos = new CheckedListBox();
            grpPedidosCaja = new GroupBox();
            tlpPedidosCaja = new TableLayoutPanel();
            dgvPedidosCaja = new DataGridView();
            tlpBotonesCaja = new TableLayoutPanel();
            btnActualizarCaja = new Button();
            btnEntregar = new Button();
            btnEditarCaja = new Button();
            btnBorrarCaja = new Button();
            grpSeccionCocina = new GroupBox();
            tlpCocina = new TableLayoutPanel();
            tlpContadores = new TableLayoutPanel();
            grpPendientes = new GroupBox();
            lblPendientes = new Label();
            grpPreparacion = new GroupBox();
            lblPreparacion = new Label();
            grpListos = new GroupBox();
            lblListos = new Label();
            grpPedidosCocina = new GroupBox();
            tlpPedidosCocina = new TableLayoutPanel();
            dgvPedidosCocina = new DataGridView();
            tlpBotonesCocina = new TableLayoutPanel();
            btnActualizarCocina = new Button();
            btnPreparar = new Button();
            btnListo = new Button();
            btnEditarCocina = new Button();
            btnBorrarCocina = new Button();
            tlpBarraEstado = new TableLayoutPanel();
            lblEstado = new Label();
            lblActualizacion = new Label();
            timerActualizacion = new System.Windows.Forms.Timer(components);
            tlpPrincipal.SuspendLayout();
            tlpContenido.SuspendLayout();
            grpSeccionCaja.SuspendLayout();
            tlpCaja.SuspendLayout();
            grpNuevoPedido.SuspendLayout();
            tlpNuevoPedido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMesa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            grpPedidosCaja.SuspendLayout();
            tlpPedidosCaja.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosCaja).BeginInit();
            tlpBotonesCaja.SuspendLayout();
            grpSeccionCocina.SuspendLayout();
            tlpCocina.SuspendLayout();
            tlpContadores.SuspendLayout();
            grpPendientes.SuspendLayout();
            grpPreparacion.SuspendLayout();
            grpListos.SuspendLayout();
            grpPedidosCocina.SuspendLayout();
            tlpPedidosCocina.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPedidosCocina).BeginInit();
            tlpBotonesCocina.SuspendLayout();
            tlpBarraEstado.SuspendLayout();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.ColumnCount = 1;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPrincipal.Controls.Add(lblTitulo, 0, 0);
            tlpPrincipal.Controls.Add(tlpContenido, 0, 1);
            tlpPrincipal.Controls.Add(tlpBarraEstado, 0, 2);
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Location = new Point(12, 12);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.RowCount = 3;
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpPrincipal.Size = new Size(1268, 656);
            tlpPrincipal.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.DarkSlateGray;
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Margin = new Padding(0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(1268, 58);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Cafetería - Sistema de Gestión de Pedidos";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpContenido
            // 
            tlpContenido.ColumnCount = 2;
            tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpContenido.Controls.Add(grpSeccionCaja, 0, 0);
            tlpContenido.Controls.Add(grpSeccionCocina, 1, 0);
            tlpContenido.Dock = DockStyle.Fill;
            tlpContenido.Location = new Point(0, 68);
            tlpContenido.Margin = new Padding(0, 10, 0, 6);
            tlpContenido.Name = "tlpContenido";
            tlpContenido.RowCount = 1;
            tlpContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContenido.Size = new Size(1268, 552);
            tlpContenido.TabIndex = 1;
            // 
            // grpSeccionCaja
            // 
            grpSeccionCaja.Controls.Add(tlpCaja);
            grpSeccionCaja.Dock = DockStyle.Fill;
            grpSeccionCaja.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpSeccionCaja.Location = new Point(0, 0);
            grpSeccionCaja.Margin = new Padding(0, 0, 6, 0);
            grpSeccionCaja.Name = "grpSeccionCaja";
            grpSeccionCaja.Padding = new Padding(10);
            grpSeccionCaja.Size = new Size(628, 552);
            grpSeccionCaja.TabIndex = 0;
            grpSeccionCaja.TabStop = false;
            grpSeccionCaja.Text = "Caja";
            // 
            // tlpCaja
            // 
            tlpCaja.ColumnCount = 1;
            tlpCaja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCaja.Controls.Add(grpNuevoPedido, 0, 0);
            tlpCaja.Controls.Add(grpPedidosCaja, 0, 1);
            tlpCaja.Dock = DockStyle.Fill;
            tlpCaja.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlpCaja.Location = new Point(10, 30);
            tlpCaja.Name = "tlpCaja";
            tlpCaja.RowCount = 2;
            tlpCaja.RowStyles.Add(new RowStyle(SizeType.Absolute, 215F));
            tlpCaja.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCaja.Size = new Size(608, 512);
            tlpCaja.TabIndex = 0;
            // 
            // grpNuevoPedido
            // 
            grpNuevoPedido.Controls.Add(tlpNuevoPedido);
            grpNuevoPedido.Dock = DockStyle.Fill;
            grpNuevoPedido.Location = new Point(0, 0);
            grpNuevoPedido.Margin = new Padding(0, 0, 0, 6);
            grpNuevoPedido.Name = "grpNuevoPedido";
            grpNuevoPedido.Padding = new Padding(8, 4, 8, 8);
            grpNuevoPedido.Size = new Size(608, 209);
            grpNuevoPedido.TabIndex = 0;
            grpNuevoPedido.TabStop = false;
            grpNuevoPedido.Text = "Registrar nuevo pedido";
            // 
            // tlpNuevoPedido
            // 
            tlpNuevoPedido.ColumnCount = 4;
            tlpNuevoPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpNuevoPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpNuevoPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            tlpNuevoPedido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            tlpNuevoPedido.Controls.Add(lblMesa, 0, 0);
            tlpNuevoPedido.Controls.Add(lblProducto, 1, 0);
            tlpNuevoPedido.Controls.Add(lblCantidad, 2, 0);
            tlpNuevoPedido.Controls.Add(nudMesa, 0, 1);
            tlpNuevoPedido.Controls.Add(cmbProducto, 1, 1);
            tlpNuevoPedido.Controls.Add(nudCantidad, 2, 1);
            tlpNuevoPedido.Controls.Add(btnRegistrar, 3, 1);
            tlpNuevoPedido.Controls.Add(chkVariosProductos, 0, 2);
            tlpNuevoPedido.Controls.Add(clbProductos, 0, 3);
            tlpNuevoPedido.Dock = DockStyle.Fill;
            tlpNuevoPedido.Location = new Point(8, 22);
            tlpNuevoPedido.Name = "tlpNuevoPedido";
            tlpNuevoPedido.RowCount = 4;
            tlpNuevoPedido.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpNuevoPedido.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpNuevoPedido.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpNuevoPedido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNuevoPedido.Size = new Size(592, 179);
            tlpNuevoPedido.TabIndex = 0;
            // 
            // lblMesa
            // 
            lblMesa.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblMesa.AutoSize = true;
            lblMesa.Location = new Point(3, 7);
            lblMesa.Name = "lblMesa";
            lblMesa.Size = new Size(42, 19);
            lblMesa.TabIndex = 0;
            lblMesa.Text = "Mesa";
            // 
            // lblProducto
            // 
            lblProducto.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(91, 7);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(65, 19);
            lblProducto.TabIndex = 1;
            lblProducto.Text = "Producto";
            // 
            // lblCantidad
            // 
            lblCantidad.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(339, 7);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(64, 19);
            lblCantidad.TabIndex = 2;
            lblCantidad.Text = "Cantidad";
            // 
            // nudMesa
            // 
            nudMesa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudMesa.Location = new Point(3, 35);
            nudMesa.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudMesa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMesa.Name = "nudMesa";
            nudMesa.Size = new Size(82, 25);
            nudMesa.TabIndex = 3;
            nudMesa.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbProducto
            // 
            cmbProducto.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Items.AddRange(new object[] { "Café solo", "Café con leche", "Café cortado", "Té", "Chocolate", "Tostada", "Bocadillo", "Croissant", "Zumo de naranja", "Agua" });
            cmbProducto.Location = new Point(91, 35);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(242, 25);
            cmbProducto.TabIndex = 4;
            // 
            // nudCantidad
            // 
            nudCantidad.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudCantidad.Location = new Point(339, 35);
            nudCantidad.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(88, 25);
            nudCantidad.TabIndex = 5;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.SeaGreen;
            btnRegistrar.Dock = DockStyle.Fill;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.ForeColor = Color.White;
            btnRegistrar.Location = new Point(436, 29);
            btnRegistrar.Margin = new Padding(6, 3, 3, 3);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(153, 38);
            btnRegistrar.TabIndex = 6;
            btnRegistrar.Text = "Registrar pedido";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // chkVariosProductos
            // 
            chkVariosProductos.Anchor = AnchorStyles.Left;
            chkVariosProductos.AutoSize = true;
            tlpNuevoPedido.SetColumnSpan(chkVariosProductos, 4);
            chkVariosProductos.Location = new Point(3, 73);
            chkVariosProductos.Name = "chkVariosProductos";
            chkVariosProductos.Size = new Size(201, 22);
            chkVariosProductos.TabIndex = 7;
            chkVariosProductos.Text = "Seleccionar varios productos";
            chkVariosProductos.UseVisualStyleBackColor = true;
            chkVariosProductos.CheckedChanged += chkVariosProductos_CheckedChanged;
            // 
            // clbProductos
            // 
            clbProductos.CheckOnClick = true;
            tlpNuevoPedido.SetColumnSpan(clbProductos, 4);
            clbProductos.ColumnWidth = 175;
            clbProductos.Dock = DockStyle.Fill;
            clbProductos.Enabled = false;
            clbProductos.FormattingEnabled = true;
            clbProductos.Items.AddRange(new object[] { "Café solo", "Café con leche", "Café cortado", "Té", "Chocolate", "Tostada", "Bocadillo", "Croissant", "Zumo de naranja", "Agua" });
            clbProductos.Location = new Point(3, 101);
            clbProductos.MultiColumn = true;
            clbProductos.Name = "clbProductos";
            clbProductos.Size = new Size(586, 75);
            clbProductos.TabIndex = 8;
            // 
            // grpPedidosCaja
            // 
            grpPedidosCaja.Controls.Add(tlpPedidosCaja);
            grpPedidosCaja.Dock = DockStyle.Fill;
            grpPedidosCaja.Location = new Point(0, 219);
            grpPedidosCaja.Margin = new Padding(0, 4, 0, 0);
            grpPedidosCaja.Name = "grpPedidosCaja";
            grpPedidosCaja.Padding = new Padding(8, 4, 8, 8);
            grpPedidosCaja.Size = new Size(608, 293);
            grpPedidosCaja.TabIndex = 1;
            grpPedidosCaja.TabStop = false;
            grpPedidosCaja.Text = "Pedidos registrados";
            // 
            // tlpPedidosCaja
            // 
            tlpPedidosCaja.ColumnCount = 1;
            tlpPedidosCaja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPedidosCaja.Controls.Add(dgvPedidosCaja, 0, 0);
            tlpPedidosCaja.Controls.Add(tlpBotonesCaja, 0, 1);
            tlpPedidosCaja.Dock = DockStyle.Fill;
            tlpPedidosCaja.Location = new Point(8, 22);
            tlpPedidosCaja.Name = "tlpPedidosCaja";
            tlpPedidosCaja.RowCount = 2;
            tlpPedidosCaja.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPedidosCaja.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpPedidosCaja.Size = new Size(592, 263);
            tlpPedidosCaja.TabIndex = 0;
            // 
            // dgvPedidosCaja
            // 
            dgvPedidosCaja.AllowUserToAddRows = false;
            dgvPedidosCaja.AllowUserToDeleteRows = false;
            dgvPedidosCaja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidosCaja.BackgroundColor = Color.White;
            dgvPedidosCaja.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidosCaja.Dock = DockStyle.Fill;
            dgvPedidosCaja.Location = new Point(0, 0);
            dgvPedidosCaja.Margin = new Padding(0, 0, 0, 6);
            dgvPedidosCaja.Name = "dgvPedidosCaja";
            dgvPedidosCaja.ReadOnly = true;
            dgvPedidosCaja.RowHeadersVisible = false;
            dgvPedidosCaja.RowHeadersWidth = 62;
            dgvPedidosCaja.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidosCaja.Size = new Size(592, 209);
            dgvPedidosCaja.TabIndex = 0;
            // 
            // tlpBotonesCaja
            // 
            tlpBotonesCaja.ColumnCount = 4;
            tlpBotonesCaja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpBotonesCaja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpBotonesCaja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpBotonesCaja.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpBotonesCaja.Controls.Add(btnActualizarCaja, 0, 0);
            tlpBotonesCaja.Controls.Add(btnEntregar, 1, 0);
            tlpBotonesCaja.Controls.Add(btnEditarCaja, 2, 0);
            tlpBotonesCaja.Controls.Add(btnBorrarCaja, 3, 0);
            tlpBotonesCaja.Dock = DockStyle.Fill;
            tlpBotonesCaja.Location = new Point(0, 215);
            tlpBotonesCaja.Margin = new Padding(0);
            tlpBotonesCaja.Name = "tlpBotonesCaja";
            tlpBotonesCaja.RowCount = 1;
            tlpBotonesCaja.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBotonesCaja.Size = new Size(592, 48);
            tlpBotonesCaja.TabIndex = 1;
            // 
            // btnActualizarCaja
            // 
            btnActualizarCaja.BackColor = Color.FromArgb(192, 192, 0);
            btnActualizarCaja.Dock = DockStyle.Fill;
            btnActualizarCaja.Location = new Point(0, 3);
            btnActualizarCaja.Margin = new Padding(0, 3, 6, 3);
            btnActualizarCaja.Name = "btnActualizarCaja";
            btnActualizarCaja.Size = new Size(142, 42);
            btnActualizarCaja.TabIndex = 0;
            btnActualizarCaja.Text = "Actualizar pedidos";
            btnActualizarCaja.UseVisualStyleBackColor = false;
            btnActualizarCaja.Click += btnActualizar_Click;
            // 
            // btnEntregar
            // 
            btnEntregar.BackColor = Color.DarkSlateGray;
            btnEntregar.Dock = DockStyle.Fill;
            btnEntregar.FlatStyle = FlatStyle.Flat;
            btnEntregar.ForeColor = Color.White;
            btnEntregar.Location = new Point(154, 3);
            btnEntregar.Margin = new Padding(6, 3, 0, 3);
            btnEntregar.Name = "btnEntregar";
            btnEntregar.Size = new Size(142, 42);
            btnEntregar.TabIndex = 1;
            btnEntregar.Text = "Marcar como entregado";
            btnEntregar.UseVisualStyleBackColor = false;
            btnEntregar.Click += btnEntregar_Click;
            // 
            // btnEditarCaja
            // 
            btnEditarCaja.BackColor = Color.DodgerBlue;
            btnEditarCaja.Dock = DockStyle.Fill;
            btnEditarCaja.Location = new Point(299, 3);
            btnEditarCaja.Name = "btnEditarCaja";
            btnEditarCaja.Size = new Size(142, 42);
            btnEditarCaja.TabIndex = 2;
            btnEditarCaja.Text = "Editar";
            btnEditarCaja.UseVisualStyleBackColor = false;
            btnEditarCaja.Click += btnEditarCaja_Click;
            // 
            // btnBorrarCaja
            // 
            btnBorrarCaja.BackColor = Color.Red;
            btnBorrarCaja.Dock = DockStyle.Fill;
            btnBorrarCaja.Location = new Point(447, 3);
            btnBorrarCaja.Name = "btnBorrarCaja";
            btnBorrarCaja.Size = new Size(142, 42);
            btnBorrarCaja.TabIndex = 3;
            btnBorrarCaja.Text = "Borrar";
            btnBorrarCaja.UseVisualStyleBackColor = false;
            btnBorrarCaja.Click += btnBorrarCaja_Click;
            // 
            // grpSeccionCocina
            // 
            grpSeccionCocina.Controls.Add(tlpCocina);
            grpSeccionCocina.Dock = DockStyle.Fill;
            grpSeccionCocina.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpSeccionCocina.Location = new Point(640, 0);
            grpSeccionCocina.Margin = new Padding(6, 0, 0, 0);
            grpSeccionCocina.Name = "grpSeccionCocina";
            grpSeccionCocina.Padding = new Padding(10);
            grpSeccionCocina.Size = new Size(628, 552);
            grpSeccionCocina.TabIndex = 1;
            grpSeccionCocina.TabStop = false;
            grpSeccionCocina.Text = "Cocina";
            // 
            // tlpCocina
            // 
            tlpCocina.ColumnCount = 1;
            tlpCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCocina.Controls.Add(tlpContadores, 0, 0);
            tlpCocina.Controls.Add(grpPedidosCocina, 0, 1);
            tlpCocina.Dock = DockStyle.Fill;
            tlpCocina.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlpCocina.Location = new Point(10, 30);
            tlpCocina.Name = "tlpCocina";
            tlpCocina.RowCount = 2;
            tlpCocina.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
            tlpCocina.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCocina.Size = new Size(608, 512);
            tlpCocina.TabIndex = 0;
            // 
            // tlpContadores
            // 
            tlpContadores.ColumnCount = 3;
            tlpContadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpContadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpContadores.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333F));
            tlpContadores.Controls.Add(grpPendientes, 0, 0);
            tlpContadores.Controls.Add(grpPreparacion, 1, 0);
            tlpContadores.Controls.Add(grpListos, 2, 0);
            tlpContadores.Dock = DockStyle.Fill;
            tlpContadores.Location = new Point(0, 0);
            tlpContadores.Margin = new Padding(0, 0, 0, 6);
            tlpContadores.Name = "tlpContadores";
            tlpContadores.RowCount = 1;
            tlpContadores.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContadores.Size = new Size(608, 112);
            tlpContadores.TabIndex = 0;
            // 
            // grpPendientes
            // 
            grpPendientes.BackColor = Color.White;
            grpPendientes.Controls.Add(lblPendientes);
            grpPendientes.Dock = DockStyle.Fill;
            grpPendientes.ForeColor = Color.DarkGoldenrod;
            grpPendientes.Location = new Point(0, 0);
            grpPendientes.Margin = new Padding(0, 0, 6, 0);
            grpPendientes.Name = "grpPendientes";
            grpPendientes.Size = new Size(196, 112);
            grpPendientes.TabIndex = 0;
            grpPendientes.TabStop = false;
            grpPendientes.Text = "Pendientes";
            // 
            // lblPendientes
            // 
            lblPendientes.Dock = DockStyle.Fill;
            lblPendientes.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendientes.Location = new Point(3, 21);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(190, 88);
            lblPendientes.TabIndex = 0;
            lblPendientes.Text = "0";
            lblPendientes.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpPreparacion
            // 
            grpPreparacion.BackColor = Color.White;
            grpPreparacion.Controls.Add(lblPreparacion);
            grpPreparacion.Dock = DockStyle.Fill;
            grpPreparacion.ForeColor = Color.SteelBlue;
            grpPreparacion.Location = new Point(205, 0);
            grpPreparacion.Margin = new Padding(3, 0, 3, 0);
            grpPreparacion.Name = "grpPreparacion";
            grpPreparacion.Size = new Size(196, 112);
            grpPreparacion.TabIndex = 1;
            grpPreparacion.TabStop = false;
            grpPreparacion.Text = "En preparación";
            // 
            // lblPreparacion
            // 
            lblPreparacion.Dock = DockStyle.Fill;
            lblPreparacion.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPreparacion.Location = new Point(3, 21);
            lblPreparacion.Name = "lblPreparacion";
            lblPreparacion.Size = new Size(190, 88);
            lblPreparacion.TabIndex = 0;
            lblPreparacion.Text = "0";
            lblPreparacion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpListos
            // 
            grpListos.BackColor = Color.White;
            grpListos.Controls.Add(lblListos);
            grpListos.Dock = DockStyle.Fill;
            grpListos.ForeColor = Color.SeaGreen;
            grpListos.Location = new Point(410, 0);
            grpListos.Margin = new Padding(6, 0, 0, 0);
            grpListos.Name = "grpListos";
            grpListos.Size = new Size(198, 112);
            grpListos.TabIndex = 2;
            grpListos.TabStop = false;
            grpListos.Text = "Listos";
            // 
            // lblListos
            // 
            lblListos.Dock = DockStyle.Fill;
            lblListos.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblListos.Location = new Point(3, 21);
            lblListos.Name = "lblListos";
            lblListos.Size = new Size(192, 88);
            lblListos.TabIndex = 0;
            lblListos.Text = "0";
            lblListos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpPedidosCocina
            // 
            grpPedidosCocina.Controls.Add(tlpPedidosCocina);
            grpPedidosCocina.Dock = DockStyle.Fill;
            grpPedidosCocina.Location = new Point(0, 122);
            grpPedidosCocina.Margin = new Padding(0, 4, 0, 0);
            grpPedidosCocina.Name = "grpPedidosCocina";
            grpPedidosCocina.Padding = new Padding(8, 4, 8, 8);
            grpPedidosCocina.Size = new Size(608, 390);
            grpPedidosCocina.TabIndex = 1;
            grpPedidosCocina.TabStop = false;
            grpPedidosCocina.Text = "Pedidos de cocina";
            // 
            // tlpPedidosCocina
            // 
            tlpPedidosCocina.ColumnCount = 1;
            tlpPedidosCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPedidosCocina.Controls.Add(dgvPedidosCocina, 0, 0);
            tlpPedidosCocina.Controls.Add(tlpBotonesCocina, 0, 1);
            tlpPedidosCocina.Dock = DockStyle.Fill;
            tlpPedidosCocina.Location = new Point(8, 22);
            tlpPedidosCocina.Name = "tlpPedidosCocina";
            tlpPedidosCocina.RowCount = 2;
            tlpPedidosCocina.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPedidosCocina.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpPedidosCocina.Size = new Size(592, 360);
            tlpPedidosCocina.TabIndex = 0;
            // 
            // dgvPedidosCocina
            // 
            dgvPedidosCocina.AllowUserToAddRows = false;
            dgvPedidosCocina.AllowUserToDeleteRows = false;
            dgvPedidosCocina.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPedidosCocina.BackgroundColor = Color.White;
            dgvPedidosCocina.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedidosCocina.Dock = DockStyle.Fill;
            dgvPedidosCocina.Location = new Point(0, 0);
            dgvPedidosCocina.Margin = new Padding(0, 0, 0, 6);
            dgvPedidosCocina.Name = "dgvPedidosCocina";
            dgvPedidosCocina.ReadOnly = true;
            dgvPedidosCocina.RowHeadersVisible = false;
            dgvPedidosCocina.RowHeadersWidth = 62;
            dgvPedidosCocina.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPedidosCocina.Size = new Size(592, 306);
            dgvPedidosCocina.TabIndex = 0;
            // 
            // tlpBotonesCocina
            // 
            tlpBotonesCocina.ColumnCount = 5;
            tlpBotonesCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpBotonesCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpBotonesCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpBotonesCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpBotonesCocina.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpBotonesCocina.Controls.Add(btnActualizarCocina, 0, 0);
            tlpBotonesCocina.Controls.Add(btnPreparar, 1, 0);
            tlpBotonesCocina.Controls.Add(btnListo, 2, 0);
            tlpBotonesCocina.Controls.Add(btnEditarCocina, 3, 0);
            tlpBotonesCocina.Controls.Add(btnBorrarCocina, 4, 0);
            tlpBotonesCocina.Dock = DockStyle.Fill;
            tlpBotonesCocina.Location = new Point(0, 312);
            tlpBotonesCocina.Margin = new Padding(0);
            tlpBotonesCocina.Name = "tlpBotonesCocina";
            tlpBotonesCocina.RowCount = 1;
            tlpBotonesCocina.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBotonesCocina.Size = new Size(592, 48);
            tlpBotonesCocina.TabIndex = 1;
            // 
            // btnActualizarCocina
            // 
            btnActualizarCocina.BackColor = Color.FromArgb(192, 192, 0);
            btnActualizarCocina.Dock = DockStyle.Fill;
            btnActualizarCocina.Location = new Point(0, 3);
            btnActualizarCocina.Margin = new Padding(0, 3, 6, 3);
            btnActualizarCocina.Name = "btnActualizarCocina";
            btnActualizarCocina.Size = new Size(112, 42);
            btnActualizarCocina.TabIndex = 0;
            btnActualizarCocina.Text = "Actualizar pedidos";
            btnActualizarCocina.UseVisualStyleBackColor = false;
            btnActualizarCocina.Click += btnActualizar_Click;
            // 
            // btnPreparar
            // 
            btnPreparar.BackColor = Color.DarkGoldenrod;
            btnPreparar.Dock = DockStyle.Fill;
            btnPreparar.FlatStyle = FlatStyle.Flat;
            btnPreparar.ForeColor = Color.White;
            btnPreparar.Location = new Point(121, 3);
            btnPreparar.Margin = new Padding(3, 3, 6, 3);
            btnPreparar.Name = "btnPreparar";
            btnPreparar.Size = new Size(109, 42);
            btnPreparar.TabIndex = 1;
            btnPreparar.Text = "Comenzar preparación";
            btnPreparar.UseVisualStyleBackColor = false;
            btnPreparar.Click += btnPreparar_Click;
            // 
            // btnListo
            // 
            btnListo.BackColor = Color.SeaGreen;
            btnListo.Dock = DockStyle.Fill;
            btnListo.FlatStyle = FlatStyle.Flat;
            btnListo.ForeColor = Color.White;
            btnListo.Location = new Point(239, 3);
            btnListo.Margin = new Padding(3, 3, 0, 3);
            btnListo.Name = "btnListo";
            btnListo.Size = new Size(115, 42);
            btnListo.TabIndex = 2;
            btnListo.Text = "Marcar como listo";
            btnListo.UseVisualStyleBackColor = false;
            btnListo.Click += btnListo_Click;
            // 
            // btnEditarCocina
            // 
            btnEditarCocina.BackColor = Color.DodgerBlue;
            btnEditarCocina.Dock = DockStyle.Fill;
            btnEditarCocina.Location = new Point(357, 3);
            btnEditarCocina.Name = "btnEditarCocina";
            btnEditarCocina.Size = new Size(112, 42);
            btnEditarCocina.TabIndex = 3;
            btnEditarCocina.Text = "Editar";
            btnEditarCocina.UseVisualStyleBackColor = false;
            btnEditarCocina.Click += btnEditarCocina_Click;
            // 
            // btnBorrarCocina
            // 
            btnBorrarCocina.BackColor = Color.Red;
            btnBorrarCocina.Dock = DockStyle.Fill;
            btnBorrarCocina.Location = new Point(475, 3);
            btnBorrarCocina.Name = "btnBorrarCocina";
            btnBorrarCocina.Size = new Size(114, 42);
            btnBorrarCocina.TabIndex = 4;
            btnBorrarCocina.Text = "Borrar";
            btnBorrarCocina.UseVisualStyleBackColor = false;
            btnBorrarCocina.Click += btnBorrarCocina_Click;
            // 
            // tlpBarraEstado
            // 
            tlpBarraEstado.ColumnCount = 2;
            tlpBarraEstado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBarraEstado.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpBarraEstado.Controls.Add(lblEstado, 0, 0);
            tlpBarraEstado.Controls.Add(lblActualizacion, 1, 0);
            tlpBarraEstado.Dock = DockStyle.Fill;
            tlpBarraEstado.Location = new Point(0, 626);
            tlpBarraEstado.Margin = new Padding(0);
            tlpBarraEstado.Name = "tlpBarraEstado";
            tlpBarraEstado.RowCount = 1;
            tlpBarraEstado.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBarraEstado.Size = new Size(1268, 30);
            tlpBarraEstado.TabIndex = 2;
            // 
            // lblEstado
            // 
            lblEstado.Dock = DockStyle.Fill;
            lblEstado.ForeColor = Color.Gray;
            lblEstado.Location = new Point(0, 0);
            lblEstado.Margin = new Padding(0);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(634, 30);
            lblEstado.TabIndex = 0;
            lblEstado.Text = "Estado: sin conectar";
            lblEstado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblActualizacion
            // 
            lblActualizacion.Dock = DockStyle.Fill;
            lblActualizacion.ForeColor = Color.DimGray;
            lblActualizacion.Location = new Point(634, 0);
            lblActualizacion.Margin = new Padding(0);
            lblActualizacion.Name = "lblActualizacion";
            lblActualizacion.Size = new Size(634, 30);
            lblActualizacion.TabIndex = 1;
            lblActualizacion.Text = "Actualización automática: 5 segundos";
            lblActualizacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // timerActualizacion
            // 
            timerActualizacion.Interval = 5000;
            timerActualizacion.Tick += timerActualizacion_Tick;
            // 
            // ClienteCafeteriaFrm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1292, 680);
            Controls.Add(tlpPrincipal);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(1040, 580);
            Name = "ClienteCafeteriaFrm";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cafeteria";
            Load += ClienteCafeteriaFrm_Load;
            tlpPrincipal.ResumeLayout(false);
            tlpContenido.ResumeLayout(false);
            grpSeccionCaja.ResumeLayout(false);
            tlpCaja.ResumeLayout(false);
            grpNuevoPedido.ResumeLayout(false);
            tlpNuevoPedido.ResumeLayout(false);
            tlpNuevoPedido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMesa).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            grpPedidosCaja.ResumeLayout(false);
            tlpPedidosCaja.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidosCaja).EndInit();
            tlpBotonesCaja.ResumeLayout(false);
            grpSeccionCocina.ResumeLayout(false);
            tlpCocina.ResumeLayout(false);
            tlpContadores.ResumeLayout(false);
            grpPendientes.ResumeLayout(false);
            grpPreparacion.ResumeLayout(false);
            grpListos.ResumeLayout(false);
            grpPedidosCocina.ResumeLayout(false);
            tlpPedidosCocina.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPedidosCocina).EndInit();
            tlpBotonesCocina.ResumeLayout(false);
            tlpBarraEstado.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private Label lblTitulo;
        private TableLayoutPanel tlpContenido;
        private GroupBox grpSeccionCaja;
        private TableLayoutPanel tlpCaja;
        private GroupBox grpNuevoPedido;
        private TableLayoutPanel tlpNuevoPedido;
        private Label lblMesa;
        private Label lblProducto;
        private Label lblCantidad;
        private NumericUpDown nudMesa;
        private ComboBox cmbProducto;
        private NumericUpDown nudCantidad;
        private Button btnRegistrar;
        private CheckBox chkVariosProductos;
        private CheckedListBox clbProductos;
        private GroupBox grpPedidosCaja;
        private TableLayoutPanel tlpPedidosCaja;
        private DataGridView dgvPedidosCaja;
        private TableLayoutPanel tlpBotonesCaja;
        private Button btnActualizarCaja;
        private Button btnEntregar;
        private Button btnEditarCaja;
        private Button btnBorrarCaja;
        private GroupBox grpSeccionCocina;
        private TableLayoutPanel tlpCocina;
        private TableLayoutPanel tlpContadores;
        private GroupBox grpPendientes;
        private Label lblPendientes;
        private GroupBox grpPreparacion;
        private Label lblPreparacion;
        private GroupBox grpListos;
        private Label lblListos;
        private GroupBox grpPedidosCocina;
        private TableLayoutPanel tlpPedidosCocina;
        private DataGridView dgvPedidosCocina;
        private TableLayoutPanel tlpBotonesCocina;
        private Button btnActualizarCocina;
        private Button btnPreparar;
        private Button btnListo;
        private Button btnEditarCocina;
        private Button btnBorrarCocina;
        private TableLayoutPanel tlpBarraEstado;
        private Label lblEstado;
        private Label lblActualizacion;
        private System.Windows.Forms.Timer timerActualizacion;
    }
}
