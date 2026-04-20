namespace pryRegistros
{
    partial class frmClientesDeudores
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
            this.dgvListadoDeudores = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtCantidadClientes = new System.Windows.Forms.TextBox();
            this.txtPromedioDeuda = new System.Windows.Forms.TextBox();
            this.txtTotalDeuda = new System.Windows.Forms.TextBox();
            this.lblCantidadClientes = new System.Windows.Forms.Label();
            this.lblPromedioDeuda = new System.Windows.Forms.Label();
            this.lblTotalDeudas = new System.Windows.Forms.Label();
            this.gprListado.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListadoDeudores)).BeginInit();
            this.SuspendLayout();
            // 
            // gprListado
            // 
            this.gprListado.Controls.Add(this.dgvListadoDeudores);
            this.gprListado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gprListado.Location = new System.Drawing.Point(24, 25);
            this.gprListado.Name = "gprListado";
            this.gprListado.Size = new System.Drawing.Size(457, 342);
            this.gprListado.TabIndex = 8;
            this.gprListado.TabStop = false;
            this.gprListado.Text = "Consulta de datos";
            // 
            // dgvListadoDeudores
            // 
            this.dgvListadoDeudores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListadoDeudores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dgvListadoDeudores.Location = new System.Drawing.Point(26, 33);
            this.dgvListadoDeudores.Name = "dgvListadoDeudores";
            this.dgvListadoDeudores.RowHeadersWidth = 4;
            this.dgvListadoDeudores.Size = new System.Drawing.Size(407, 282);
            this.dgvListadoDeudores.TabIndex = 0;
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
            // txtCantidadClientes
            // 
            this.txtCantidadClientes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCantidadClientes.Location = new System.Drawing.Point(351, 435);
            this.txtCantidadClientes.Multiline = true;
            this.txtCantidadClientes.Name = "txtCantidadClientes";
            this.txtCantidadClientes.ReadOnly = true;
            this.txtCantidadClientes.Size = new System.Drawing.Size(128, 20);
            this.txtCantidadClientes.TabIndex = 14;
            // 
            // txtPromedioDeuda
            // 
            this.txtPromedioDeuda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPromedioDeuda.Location = new System.Drawing.Point(351, 475);
            this.txtPromedioDeuda.Multiline = true;
            this.txtPromedioDeuda.Name = "txtPromedioDeuda";
            this.txtPromedioDeuda.ReadOnly = true;
            this.txtPromedioDeuda.Size = new System.Drawing.Size(128, 20);
            this.txtPromedioDeuda.TabIndex = 13;
            // 
            // txtTotalDeuda
            // 
            this.txtTotalDeuda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalDeuda.Location = new System.Drawing.Point(351, 394);
            this.txtTotalDeuda.Multiline = true;
            this.txtTotalDeuda.Name = "txtTotalDeuda";
            this.txtTotalDeuda.ReadOnly = true;
            this.txtTotalDeuda.Size = new System.Drawing.Size(128, 20);
            this.txtTotalDeuda.TabIndex = 12;
            this.txtTotalDeuda.TextChanged += new System.EventHandler(this.txtTotalDeuda_TextChanged);
            // 
            // lblCantidadClientes
            // 
            this.lblCantidadClientes.AutoSize = true;
            this.lblCantidadClientes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidadClientes.Location = new System.Drawing.Point(204, 436);
            this.lblCantidadClientes.Name = "lblCantidadClientes";
            this.lblCantidadClientes.Size = new System.Drawing.Size(132, 16);
            this.lblCantidadClientes.TabIndex = 11;
            this.lblCantidadClientes.Text = "Cantidad de clientes:";
            // 
            // lblPromedioDeuda
            // 
            this.lblPromedioDeuda.AutoSize = true;
            this.lblPromedioDeuda.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPromedioDeuda.Location = new System.Drawing.Point(206, 479);
            this.lblPromedioDeuda.Name = "lblPromedioDeuda";
            this.lblPromedioDeuda.Size = new System.Drawing.Size(130, 16);
            this.lblPromedioDeuda.TabIndex = 10;
            this.lblPromedioDeuda.Text = "Promedio de deuda:";
            // 
            // lblTotalDeudas
            // 
            this.lblTotalDeudas.AutoSize = true;
            this.lblTotalDeudas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalDeudas.Location = new System.Drawing.Point(206, 398);
            this.lblTotalDeudas.Name = "lblTotalDeudas";
            this.lblTotalDeudas.Size = new System.Drawing.Size(102, 16);
            this.lblTotalDeudas.TabIndex = 9;
            this.lblTotalDeudas.Text = "Total de deuda:";
            // 
            // frmClientesDeudores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 519);
            this.Controls.Add(this.gprListado);
            this.Controls.Add(this.txtCantidadClientes);
            this.Controls.Add(this.txtPromedioDeuda);
            this.Controls.Add(this.txtTotalDeuda);
            this.Controls.Add(this.lblCantidadClientes);
            this.Controls.Add(this.lblPromedioDeuda);
            this.Controls.Add(this.lblTotalDeudas);
            this.MaximizeBox = false;
            this.Name = "frmClientesDeudores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clientes Deudores";
            this.Load += new System.EventHandler(this.frmClientesDeudores_Load);
            this.gprListado.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListadoDeudores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gprListado;
        private System.Windows.Forms.DataGridView dgvListadoDeudores;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.TextBox txtCantidadClientes;
        private System.Windows.Forms.TextBox txtPromedioDeuda;
        private System.Windows.Forms.TextBox txtTotalDeuda;
        private System.Windows.Forms.Label lblCantidadClientes;
        private System.Windows.Forms.Label lblPromedioDeuda;
        private System.Windows.Forms.Label lblTotalDeudas;
    }
}