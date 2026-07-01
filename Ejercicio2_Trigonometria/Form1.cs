using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio2_Trigonometria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BTNprocesar_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(TXTadyacente.Text, out double adyacente))
            {
                MessageBox.Show("Por favor ingrese un valor numérico válido.",
                                 "Error de entrada",
                                 MessageBoxButtons.OK,
                                 MessageBoxIcon.Warning);
                return;
            }

            // Aproximaciones trigonométricas dadas en el enunciado
            double cos35 = 0.819; // coseno de 35°
            double tan35 = 0.700; // tangente de 35°

            // Cateto opuesto = adyacente * tan(35°)
            double opuesto = adyacente * tan35;

            // Hipotenusa = adyacente / cos(35°)
            double hipotenusa = adyacente / cos35;

            TXTopuesto.Text = opuesto.ToString("F2");
            TXThipotenusa.Text = hipotenusa.ToString("F2");
        }
    }
}
