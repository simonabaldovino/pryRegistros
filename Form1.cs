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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (Vector.IND < Vector.Clientes.Length)
            {
                Int32 i = 0;
                while (Vector.Clientes[i].Codigo != Convert.ToInt32(txtCodigo.Text) && i < Vector.IND)
                {
                    i++;
                }

                if (i == Vector.IND)
                {
                    Vector.Clientes[Vector.IND].Codigo = Convert.ToInt32(txtCodigo.Text);
                    Vector.Clientes[Vector.IND].Nombre = txtNombre.Text;
                    Vector.Clientes[Vector.IND].Deuda = Convert.ToDecimal(txtDeuda.Text);
                    Vector.Clientes[Vector.IND].Limite = Convert.ToDecimal(txtLimite.Text);
                    Vector.IND++;
                    MessageBox.Show("Cliente cargado exitosamente");
                    txtCodigo.Text = "";
                    txtNombre.Text = "";
                    txtDeuda.Text = "";
                    txtLimite.Text = "";
                }
                else
                {
                    MessageBox.Show("Código existente, ingrese otro");
                    txtCodigo.Text = "";
                }
            }
            else
            {
                MessageBox.Show("No es posible cargar mas clientes");
            }
            Listar();
        }


        private void Listar()
        {
            Decimal total = 0;
            dgvClientes.Rows.Clear();
            for (Int32 i = 0; i < Vector.IND; i++)
            {
                dgvClientes.Rows.Add(Vector.Clientes[i].Codigo, Vector.Clientes[i].Nombre, Vector.Clientes[i].Limite, Vector.Clientes[i].Deuda);
                total = total + Vector.Clientes[i].Deuda;
            }
            lblTotalD.Text = total.ToString();
        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            btnCargar.Enabled = false;
            Vector.precarga();
            Listar();
        }
        private void ControlarCajas()
        {
            if (txtCodigo.Text != "" && txtNombre.Text != "" && txtDeuda.Text != "" && txtLimite.Text != "")
            {
                btnCargar.Enabled = true;
            }
            else
            {
                btnCargar.Enabled = false;
            }
        }
    
        private void precarga()
        {
            Vector.Clientes[Vector.IND].Codigo = 10;
            Vector.Clientes[Vector.IND].Nombre = "Ana";
            Vector.Clientes[Vector.IND].Deuda = 1000;
            Vector.Clientes[Vector.IND].Limite = 10000;
            Vector.IND++;
            Vector.Clientes[Vector.IND].Codigo = 20;
            Vector.Clientes[Vector.IND].Nombre = "Diego";
            Vector.Clientes[Vector.IND].Deuda = 0;
            Vector.Clientes[Vector.IND].Limite = 20000;
            Vector.IND++;
            Vector.Clientes[Vector.IND].Codigo = 30;
            Vector.Clientes[Vector.IND].Nombre = "María";
            Vector.Clientes[Vector.IND].Deuda = 3000;
            Vector.Clientes[Vector.IND].Limite = 30000;
            Vector.IND++;
        }

        private void btnDeudores_Click(object sender, EventArgs e)
        {
            Decimal total = 0;
            dgvClientes.Rows.Clear();
            for (Int32 i = 0; i < Vector.IND; i++)
            {
                if(Vector.Clientes[i].Deuda > 0)
                {
                    dgvClientes.Rows.Add(Vector.Clientes[i].Codigo, Vector.Clientes[i].Nombre, Vector.Clientes[i].Limite, Vector.Clientes[i].Deuda);
                    total = total + Vector.Clientes[i].Deuda;
                }
                
            }
            lblTotalD.Text = total.ToString();
        }

        private void txtCodigo_TextChanged_1(object sender, EventArgs e)
        {
            ControlarCajas();
        }

        private void txtNombre_TextChanged_1(object sender, EventArgs e)
        {
            ControlarCajas();
        }

        private void txtDeuda_TextChanged_1(object sender, EventArgs e)
        {
            ControlarCajas();
        }

        private void txtLimite_TextChanged_1(object sender, EventArgs e)
        {
            ControlarCajas();
        }

        private void btnListar_Click_1(object sender, EventArgs e)
        {
            Listar();
        }

       
    }
}
