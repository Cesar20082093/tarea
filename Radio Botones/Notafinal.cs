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
    public partial class Notafinal : Form
    {
        public Notafinal()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double acumulativo = double.Parse(txtAcumulativo.Text);
            double examen = double.Parse(txtExamen.Text);
            double total = acumulativo + examen;
            string resul = "";
            string jornada = "";
            

            if (rbtPresencial.Checked)
            {
                jornada = "Presensial";
            }
            if (rbtDistancia.Checked)
            {
                jornada = "Distancia";
            }

            if (total >= 60)
            {
                resul = "Aprobado";
            }
            if (total < 60)
            {
                resul = "Reprobado";
            }


            MessageBox.Show("Nombre: " + txtNombre.Text +
                "\nJornada: " + jornada + "\nNota Final: "
                + total + "\nResultado: " + resul, "Salario total",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtAcumulativo.Text = "";
            txtExamen.Text = "";
            rbtPresencial.Checked = false;
            rbtDistancia.Checked = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
