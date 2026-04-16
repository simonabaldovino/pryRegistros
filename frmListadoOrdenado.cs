using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryRegistros
{
    public partial class frmListadoOrdenado : Form
    {
        public frmListadoOrdenado()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            switch (cboCampo.SelectedIndex)
            {
                case 0:
                    if (cboModo.SelectedIndex == 0)
                    {
                        Vector.OrdenarPorCodigoAscendente();
                    }
                    else
                    {
                        Vector.OrdenarPorCodigoDescendente();
                    }
                    break;
                case 1:
                    if (cboModo.SelectedIndex == 0)
                    {
                        Vector.OrdenarPorNombreAscendente();
                    }
                    else
                    {
                        Vector.OrdenarPorNombreDescendente();
                    }
                    break;
                case 2:
                    if (cboModo.SelectedIndex == 0)
                    {
                        Vector.OrdenarPorLimiteAscendente();
                    }
                    else
                    {
                        Vector.OrdenarPorLimiteDescendente();
                    }
                    break;
                case 3:
                    if (cboModo.SelectedIndex == 0)
                    {
                        Vector.OrdenarPorDeudaAscendente();
                    }
                    else
                    {
                        Vector.OrdenarPorDeudaDescendente();
                    }
                    break;
            }
        }
    }
}
