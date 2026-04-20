namespace pryRegistros
{
    partial class frmListadoClientes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gprListado = new System.Windows.Forms.GroupBox();
            this.dgvListadoClientes = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalDeudas = new System.Windows.Forms.Label();
            this.lblPromedioDeuda = new System.Windows.Forms.Label();
            this.lblCantidadClientes = new System.Windows.Forms.Label();
            this.txtTotalDeuda = new System.Windows.Forms.TextBox();
            this.txtPromedioDeuda = new System.Windows.Forms.TextBox();
            this.txtCantidadClientes = new System.Windows.Forms.TextBox();
            this.gprListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListadoClientes)).BeginInit();
            this.SuspendLayout();
            // 
            // gprListado
            // 
            this.gprListado.Controls.Add(this.dgvListadoClientes);
            this.gprListado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gprListado.Location = new System.Drawing.Point(21, 23);
            this.gprListado.Name = "gprListado";
            this.gprListado.Size = new System.Drawing.Size(464, 246);
            this.gprListado.TabIndex = 0;
            this.gprListado.TabStop = false;
            this.gprListado.Text = "Consulta de datos";
            // 
            // dgvListadoClientes
            // 
            this.dgvListadoClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListadoClientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvListadoClientes.Location = new System.Drawing.Point(34, 35);
            this.dgvListadoClientes.Name = "dgvListadoClientes";
            this.dgvListadoClientes.RowHeadersWidth = 4;
            this.dgvListadoClientes.Size = new System.Drawing.Size(406, 187);
            this.dgvListadoClientes.TabIndex = 0;
            this.dgvListadoClientes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvListadoClientes_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Código";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Nombre y Apellido";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Límite de crédito";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Deuda";
            this.Column4.Name = "Column4";
            // 
            // lblTotalDeudas
            // 
            this.lblTotalDeudas.AutoSize = true;
            this.lblTotalDeudas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDeudas.Location = new System.Drawing.Point(205, 292);
            this.lblTotalDeudas.Name = "lblTotalDeudas";
            this.lblTotalDeudas.Size = new System.Drawing.Size(102, 16);
            this.lblTotalDeudas.TabIndex = 1;
            this.lblTotalDeudas.Text = "Total de deuda:";
            this.lblTotalDeudas.Click += new System.EventHandler(this.lblTotalDeudas_Click);
            // 
            // lblPromedioDeuda
            // 
            this.lblPromedioDeuda.AutoSize = true;
            this.lblPromedioDeuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPromedioDeuda.Location = new System.Drawing.Point(205, 373);
            this.lblPromedioDeuda.Name = "lblPromedioDeuda";
            this.lblPromedioDeuda.Size = new System.Drawing.Size(130, 16);
            this.lblPromedioDeuda.TabIndex = 3;
            this.lblPromedioDeuda.Text = "Promedio de deuda:";
            this.lblPromedioDeuda.Click += new System.EventHandler(this.lblPromedioDeuda_Click);
            // 
            // lblCantidadClientes
            // 
            this.lblCantidadClientes.AutoSize = true;
            this.lblCantidadClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadClientes.Location = new System.Drawing.Point(203, 330);
            this.lblCantidadClientes.Name = "lblCantidadClientes";
            this.lblCantidadClientes.Size = new System.Drawing.Size(132, 16);
            this.lblCantidadClientes.TabIndex = 4;
            this.lblCantidadClientes.Text = "Cantidad de clientes:";
            this.lblCantidadClientes.Click += new System.EventHandler(this.lblCantidadClientes_Click);
            // 
            // txtTotalDeuda
            // 
            this.txtTotalDeuda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalDeuda.Location = new System.Drawing.Point(350, 288);
            this.txtTotalDeuda.Multiline = true;
            this.txtTotalDeuda.Name = "txtTotalDeuda";
            this.txtTotalDeuda.ReadOnly = true;
            this.txtTotalDeuda.Size = new System.Drawing.Size(135, 20);
            this.txtTotalDeuda.TabIndex = 5;
            // 
            // txtPromedioDeuda
            // 
            this.txtPromedioDeuda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPromedioDeuda.Location = new System.Drawing.Point(350, 369);
            this.txtPromedioDeuda.Multiline = true;
            this.txtPromedioDeuda.Name = "txtPromedioDeuda";
            this.txtPromedioDeuda.ReadOnly = true;
            this.txtPromedioDeuda.Size = new System.Drawing.Size(135, 20);
            this.txtPromedioDeuda.TabIndex = 6;
            // 
            // txtCantidadClientes
            // 
            this.txtCantidadClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCantidadClientes.Location = new System.Drawing.Point(350, 329);
            this.txtCantidadClientes.Multiline = true;
            this.txtCantidadClientes.Name = "txtCantidadClientes";
            this.txtCantidadClientes.ReadOnly = true;
            this.txtCantidadClientes.Size = new System.Drawing.Size(135, 20);
            this.txtCantidadClientes.TabIndex = 7;
            // 
            // frmListadoClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(509, 413);
            this.Controls.Add(this.txtCantidadClientes);
            this.Controls.Add(this.txtPromedioDeuda);
            this.Controls.Add(this.txtTotalDeuda);
            this.Controls.Add(this.lblCantidadClientes);
            this.Controls.Add(this.lblPromedioDeuda);
            this.Controls.Add(this.lblTotalDeudas);
            this.Controls.Add(this.gprListado);
            this.MaximizeBox = false;
            this.Name = "frmListadoClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Listado de clientes ";
            this.gprListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListadoClientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gprListado;
        private System.Windows.Forms.DataGridView dgvListadoClientes;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.Label lblTotalDeudas;
        private System.Windows.Forms.Label lblPromedioDeuda;
        private System.Windows.Forms.Label lblCantidadClientes;
        private System.Windows.Forms.TextBox txtTotalDeuda;
        private System.Windows.Forms.TextBox txtPromedioDeuda;
        private System.Windows.Forms.TextBox txtCantidadClientes;
    }
}