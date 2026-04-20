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
    public partial class frmClientesDeudores : Form
    {
        public frmClientesDeudores()
        {
            InitializeComponent();
        }

        private void txtTotalDeuda_TextChanged(object sender, EventArgs e)
        {

        }

        private void ClientesDeudores()
        {
            Decimal total = 0;
            dgvListadoDeudores.Rows.Clear();
            for (Int32 i = 0; i < Vector.IND; i++)
            {
                if (Vector.Clientes[i].Deuda > 0)
                {
                    dgvListadoDeudores.Rows.Add(Vector.Clientes[i].Codigo, Vector.Clientes[i].Nombre, Vector.Clientes[i].Limite, Vector.Clientes[i].Deuda);
                    total = total + Vector.Clientes[i].Deuda;
                }

            }
            txtTotalDeuda.Text = total.ToString();
        }

     

        private void frmClientesDeudores_Load(object sender, EventArgs e)
        {
            Vector.precarga();
            ClientesDeudores();
        }
    }
}
