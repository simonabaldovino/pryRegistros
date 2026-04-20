using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryRegistros
{
    public partial class frmListadoClientes : Form
    {
        public frmListadoClientes()
        {
            InitializeComponent();
        }

        private void ListadoClientes()
        {
            Decimal total = 0;
            dgvListadoClientes.Rows.Clear();
            for (Int32 i = 0; i < Vector.IND; i++)
            {
                dgvListadoClientes.Rows.Add(Vector.Clientes[i].Codigo, Vector.Clientes[i].Nombre, Vector.Clientes[i].Limite, Vector.Clientes[i].Deuda);
                total = total + Vector.Clientes[i].Deuda;
            }
            txtTotalDeuda.Text = total.ToString();
        }
      

        private void frmListadoClientes_Load(object sender, EventArgs e)
        {
            Vector.precarga();
            ListadoClientes();
        }

    }
}
