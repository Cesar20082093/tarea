using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Radio_Botones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtCliente.Text == "" || txtMonto.Text == "")
            {
                MessageBox.Show("Debe completar todos los" +
                    "campos", "Calcular salarios",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            double monto = double.Parse(txtMonto.Text);
            double des = 0;
            string tipo = "";


            if (rbtSinDes.Checked)
            {
                tipo = "Ninguno";
                des = monto;
            }
            if (rbt10.Checked)
            {
                tipo = "10%";
                des = monto * 0.10;
            }
            if (rbt20.Checked)
            {
                tipo = "20%";
                des = monto * 0.20;
            }
            else
            {
                MessageBox.Show("Seleccione el tipo" +
                    "de descuento", "Descuentos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            double total = monto - des;
            MessageBox.Show("El empleado: " + txtCliente.Text + "\nMonto original:" +
                monto + "\nEl descuento es de: " + tipo + "\nTotal a pagar: "
                + total + "Lempiras", "\nTotal a Pagar",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtMonto_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCliente.Text = "";
            txtMonto.Text = "";
            rbtSinDes.Checked = false;
            rbt10.Checked = false;
            rbt20.Checked = false;
            txtCliente.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
