namespace Supermercado
{
    partial class Supermercado
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.butProveedores = new FontAwesome.Sharp.IconButton();
            this.butClientes = new FontAwesome.Sharp.IconButton();
            this.label = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.ttsFecha = new System.Windows.Forms.ToolStripStatusLabel();
            this.butProductos = new FontAwesome.Sharp.IconButton();
            this.butEmpleados = new FontAwesome.Sharp.IconButton();
            this.butFacturas = new FontAwesome.Sharp.IconButton();
            this.butVentas = new FontAwesome.Sharp.IconButton();
            this.timer = new System.Windows.Forms.Timer(this.components);
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // butProveedores
            // 
            this.butProveedores.BackColor = System.Drawing.Color.Transparent;
            this.butProveedores.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.butProveedores.FlatAppearance.BorderSize = 2;
            this.butProveedores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butProveedores.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butProveedores.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.butProveedores.IconChar = FontAwesome.Sharp.IconChar.Truck;
            this.butProveedores.IconColor = System.Drawing.Color.Black;
            this.butProveedores.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.butProveedores.IconSize = 100;
            this.butProveedores.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.butProveedores.Location = new System.Drawing.Point(843, 134);
            this.butProveedores.MaximumSize = new System.Drawing.Size(200, 371);
            this.butProveedores.MinimumSize = new System.Drawing.Size(167, 371);
            this.butProveedores.Name = "butProveedores";
            this.butProveedores.Size = new System.Drawing.Size(200, 371);
            this.butProveedores.TabIndex = 0;
            this.butProveedores.Text = "Proveedores";
            this.butProveedores.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.butProveedores.UseVisualStyleBackColor = false;
            this.butProveedores.Click += new System.EventHandler(this.butProveedores_Click);
            // 
            // butClientes
            // 
            this.butClientes.BackColor = System.Drawing.Color.Transparent;
            this.butClientes.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.butClientes.FlatAppearance.BorderSize = 2;
            this.butClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butClientes.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butClientes.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.butClientes.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.butClientes.IconColor = System.Drawing.Color.Black;
            this.butClientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.butClientes.IconSize = 80;
            this.butClientes.Location = new System.Drawing.Point(647, 134);
            this.butClientes.Name = "butClientes";
            this.butClientes.Size = new System.Drawing.Size(167, 203);
            this.butClientes.TabIndex = 1;
            this.butClientes.Text = "Clientes";
            this.butClientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.butClientes.UseVisualStyleBackColor = false;
            this.butClientes.Click += new System.EventHandler(this.butClientes_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Segoe UI Semibold", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label.Location = new System.Drawing.Point(46, 35);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(211, 50);
            this.label.TabIndex = 2;
            this.label.Text = "Bienvenido";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ttsFecha});
            this.statusStrip1.Location = new System.Drawing.Point(0, 578);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1087, 22);
            this.statusStrip1.TabIndex = 3;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // ttsFecha
            // 
            this.ttsFecha.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ttsFecha.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ttsFecha.Name = "ttsFecha";
            this.ttsFecha.Size = new System.Drawing.Size(0, 16);
            // 
            // butProductos
            // 
            this.butProductos.BackColor = System.Drawing.Color.Transparent;
            this.butProductos.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.butProductos.FlatAppearance.BorderSize = 2;
            this.butProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butProductos.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butProductos.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.butProductos.IconChar = FontAwesome.Sharp.IconChar.Box;
            this.butProductos.IconColor = System.Drawing.Color.Black;
            this.butProductos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.butProductos.IconSize = 80;
            this.butProductos.Location = new System.Drawing.Point(231, 134);
            this.butProductos.Name = "butProductos";
            this.butProductos.Size = new System.Drawing.Size(167, 203);
            this.butProductos.TabIndex = 4;
            this.butProductos.Text = "Productos";
            this.butProductos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.butProductos.UseVisualStyleBackColor = false;
            this.butProductos.Click += new System.EventHandler(this.butProductos_Click);
            // 
            // butEmpleados
            // 
            this.butEmpleados.BackColor = System.Drawing.Color.Transparent;
            this.butEmpleados.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.butEmpleados.FlatAppearance.BorderSize = 2;
            this.butEmpleados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butEmpleados.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butEmpleados.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.butEmpleados.IconChar = FontAwesome.Sharp.IconChar.UserTie;
            this.butEmpleados.IconColor = System.Drawing.Color.Black;
            this.butEmpleados.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.butEmpleados.IconSize = 80;
            this.butEmpleados.Location = new System.Drawing.Point(231, 375);
            this.butEmpleados.Name = "butEmpleados";
            this.butEmpleados.Size = new System.Drawing.Size(583, 130);
            this.butEmpleados.TabIndex = 5;
            this.butEmpleados.Text = "Empleados";
            this.butEmpleados.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.butEmpleados.UseVisualStyleBackColor = false;
            this.butEmpleados.Click += new System.EventHandler(this.butEmpleados_Click);
            // 
            // butFacturas
            // 
            this.butFacturas.BackColor = System.Drawing.Color.Transparent;
            this.butFacturas.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.butFacturas.FlatAppearance.BorderSize = 2;
            this.butFacturas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butFacturas.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butFacturas.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.butFacturas.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            this.butFacturas.IconColor = System.Drawing.Color.Black;
            this.butFacturas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.butFacturas.IconSize = 80;
            this.butFacturas.Location = new System.Drawing.Point(441, 134);
            this.butFacturas.Name = "butFacturas";
            this.butFacturas.Size = new System.Drawing.Size(167, 203);
            this.butFacturas.TabIndex = 6;
            this.butFacturas.Text = "Facturas";
            this.butFacturas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.butFacturas.UseVisualStyleBackColor = false;
            this.butFacturas.Click += new System.EventHandler(this.butFacturas_Click);
            // 
            // butVentas
            // 
            this.butVentas.BackColor = System.Drawing.Color.Transparent;
            this.butVentas.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.butVentas.FlatAppearance.BorderSize = 2;
            this.butVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.butVentas.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.butVentas.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.butVentas.IconChar = FontAwesome.Sharp.IconChar.ChartLine;
            this.butVentas.IconColor = System.Drawing.Color.Black;
            this.butVentas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.butVentas.IconSize = 100;
            this.butVentas.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.butVentas.Location = new System.Drawing.Point(22, 134);
            this.butVentas.Name = "butVentas";
            this.butVentas.Size = new System.Drawing.Size(167, 371);
            this.butVentas.TabIndex = 7;
            this.butVentas.Text = "Ventas";
            this.butVentas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.butVentas.UseVisualStyleBackColor = false;
            this.butVentas.Click += new System.EventHandler(this.butVentas_Click);
            // 
            // timer
            // 
            this.timer.Enabled = true;
            this.timer.Interval = 1000;
            this.timer.Tick += new System.EventHandler(this.timer_Tick);
            // 
            // Supermercado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1087, 600);
            this.Controls.Add(this.butVentas);
            this.Controls.Add(this.butFacturas);
            this.Controls.Add(this.butEmpleados);
            this.Controls.Add(this.butProductos);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.butClientes);
            this.Controls.Add(this.label);
            this.Controls.Add(this.butProveedores);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.MinimumSize = new System.Drawing.Size(1066, 585);
            this.Name = "Supermercado";
            this.Text = "Menu";
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconButton butProveedores;
        private FontAwesome.Sharp.IconButton butClientes;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private FontAwesome.Sharp.IconButton butProductos;
        private FontAwesome.Sharp.IconButton butEmpleados;
        private FontAwesome.Sharp.IconButton butFacturas;
        private FontAwesome.Sharp.IconButton butVentas;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ToolStripStatusLabel ttsFecha;
    }
}

