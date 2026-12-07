namespace ClienteCafeteria
{
    partial class EditarPedidoFrm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblInfo = new Label();
            chkMesa = new CheckBox();
            lblMesa = new Label();
            nudMesa = new NumericUpDown();
            chkProducto = new CheckBox();
            lblProducto = new Label();
            cmbProducto = new ComboBox();
            chkCantidad = new CheckBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMesa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblInfo
            // 
            lblInfo.Location = new Point(20, 18);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(440, 42);
            lblInfo.TabIndex = 0;
            lblInfo.Text = "Editar pedido:";
            // 
            // chkMesa
            // 
            chkMesa.AutoSize = true;
            chkMesa.Location = new Point(20, 74);
            chkMesa.Name = "chkMesa";
            chkMesa.Size = new Size(20, 19);
            chkMesa.TabIndex = 1;
            chkMesa.UseVisualStyleBackColor = true;
            chkMesa.CheckedChanged += chkCampo_CheckedChanged;
            // 
            // lblMesa
            // 
            lblMesa.AutoSize = true;
            lblMesa.Location = new Point(48, 72);
            lblMesa.Name = "lblMesa";
            lblMesa.Size = new Size(44, 23);
            lblMesa.TabIndex = 2;
            lblMesa.Text = "Mesa";
            // 
            // nudMesa
            // 
            nudMesa.Location = new Point(160, 69);
            nudMesa.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudMesa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMesa.Name = "nudMesa";
            nudMesa.Size = new Size(300, 30);
            nudMesa.TabIndex = 3;
            nudMesa.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // chkProducto
            // 
            chkProducto.AutoSize = true;
            chkProducto.Location = new Point(20, 121);
            chkProducto.Name = "chkProducto";
            chkProducto.Size = new Size(20, 19);
            chkProducto.TabIndex = 4;
            chkProducto.UseVisualStyleBackColor = true;
            chkProducto.CheckedChanged += chkCampo_CheckedChanged;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(48, 119);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(73, 23);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Producto";
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(160, 116);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(300, 31);
            cmbProducto.TabIndex = 6;
            // 
            // chkCantidad
            // 
            chkCantidad.AutoSize = true;
            chkCantidad.Location = new Point(20, 168);
            chkCantidad.Name = "chkCantidad";
            chkCantidad.Size = new Size(20, 19);
            chkCantidad.TabIndex = 7;
            chkCantidad.UseVisualStyleBackColor = true;
            chkCantidad.CheckedChanged += chkCampo_CheckedChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(48, 166);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(71, 23);
            lblCantidad.TabIndex = 8;
            lblCantidad.Text = "Cantidad";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(160, 163);
            nudCantidad.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(300, 30);
            nudCantidad.TabIndex = 9;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.SeaGreen;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(280, 220);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(180, 40);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar cambios";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Location = new Point(20, 220);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(140, 40);
            btnCancelar.TabIndex = 11;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // EditarPedidoFrm
            // 
            AcceptButton = btnGuardar;
            AutoScaleDimensions = new SizeF(8F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            CancelButton = btnCancelar;
            ClientSize = new Size(482, 282);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(chkCantidad);
            Controls.Add(cmbProducto);
            Controls.Add(lblProducto);
            Controls.Add(chkProducto);
            Controls.Add(nudMesa);
            Controls.Add(lblMesa);
            Controls.Add(chkMesa);
            Controls.Add(lblInfo);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EditarPedidoFrm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Editar pedido";
            ((System.ComponentModel.ISupportInitialize)nudMesa).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInfo;
        private CheckBox chkMesa;
        private Label lblMesa;
        private NumericUpDown nudMesa;
        private CheckBox chkProducto;
        private Label lblProducto;
        private ComboBox cmbProducto;
        private CheckBox chkCantidad;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Button btnGuardar;
        private Button btnCancelar;
    }
}
