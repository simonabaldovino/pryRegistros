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

       private struct RegCli
       {
            public Int32 Codigo;
            public String Nombre;
            public Decimal Deuda;
            public Decimal Limite;
       };

        private RegCli[] Clientes = new RegCli[10];
        
        private Int32 IND = 0;
        private void btnCargar_Click(object sender, EventArgs e)
        {
            if (IND < Clientes.Length)
            {
                Int32 i = 0;
                while (Clientes[i].Codigo != Convert.ToInt32(txtCodigo.Text) && i < IND) 
                {
                    i++; 
                }

                if (i == IND)   
                {
                    Clientes[IND].Codigo = Convert.ToInt32(txtCodigo.Text);
                    Clientes[IND].Nombre = txtNombre.Text;
                    Clientes[IND].Deuda = Convert.ToDecimal(txtDeuda.Text);
                    Clientes[IND].Limite = Convert.ToDecimal(txtLimite.Text);
                    IND++;
                    MessageBox.Show("Cliente cargado exitosamente");
                    txtCodigo.Text = "";
                    txtNombre.Text = "";
                    txtDeuda.Text = "";
                    txtLimite.Text = "";
                }
                
                else
                {
                    MessageBox.Show("Código existente");
                    txtCodigo.Text = "";
                }
            }

            else
            {
                MessageBox.Show("No es posible cargar mas clientes");
            }
            Listar();
        }
        private void btnListar_Click(object sender, EventArgs e)
        {
            Listar();
        }
        private void Listar()
        {
            Decimal total = 0;
            dgvClientes.Rows.Clear();
            for (Int32 i = 0; i < IND; i++)
            {
                dgvClientes.Rows.Add(Clientes[i].Codigo, Clientes[i].Nombre, Clientes[i].Limite, Clientes[i].Deuda);
                total = total + Clientes[i].Deuda;
            }
            lblTotalD.Text = total.ToString();
        }
        private void Form1_Load_1(object sender, EventArgs e)
        {
            btnCargar.Enabled = false;
            CargaDatosDePrueba();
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
        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            ControlarCajas();
        }
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            ControlarCajas();
        }
        private void txtDeuda_TextChanged(object sender, EventArgs e)
        {
            ControlarCajas();
        }
        private void txtLimite_TextChanged(object sender, EventArgs e)
        {
            ControlarCajas();
        }
      
        private void btnDeudores_Click_1(object sender, EventArgs e)
        {
            Decimal total = 0;
            dgvClientes.Rows.Clear();
            for (Int32 i = 0; i < IND; i++)
            {
                if (Clientes[i].Deuda > 0)
                {
                    dgvClientes.Rows.Add(Clientes[i].Codigo, Clientes[i].Nombre, Clientes[i].Limite, Clientes[i].Deuda);
                    total = total + Clientes[i].Deuda;
                }

            }
            lblTotalD.Text = total.ToString();
        }




        private void CargaDatosDePrueba() 
        {
            Clientes[IND].Codigo = 10;
            Clientes[IND].Nombre = "Nico";
            Clientes[IND].Deuda = 200;
            Clientes[IND].Limite = 1500;
            IND++;
            Clientes[IND].Codigo = 20;
            Clientes[IND].Nombre = "Ana";
            Clientes[IND].Deuda = 300;
            Clientes[IND].Limite = 4000;
            IND++;
            Clientes[IND].Codigo = 30;
            Clientes[IND].Nombre = "Diego";
            Clientes[IND].Deuda = 0;
            Clientes[IND].Limite = 3000;
            IND++;
            Clientes[IND].Codigo = 40;
            Clientes[IND].Nombre = "Seba";
            Clientes[IND].Deuda = 100;
            Clientes[IND].Limite = 2000;
            IND++;
        }

       
    }

}
