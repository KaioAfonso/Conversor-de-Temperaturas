using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conversor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double valor1, resFah, resKel;
            valor1 = double.Parse(txtCelcio.Text);
  
            resFah = (valor1 * 9 / 5) + 32;
            resKel = valor1  + 273.15;
            RespCelToFahrenheit.Text = resFah.ToString("F2");
            RespCelToKelvin.Text = resKel.ToString("F2");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double valor2, resFahToCel, resFahToKel;
            valor2 = double.Parse(txtFah.Text);

            resFahToCel = (valor2 - 32) * 5 / 9;
            resFahToKel = (valor2  - 32) * 5 / 9 + 273.15;
            respFahToCelsius.Text = resFahToCel.ToString("F2");
            respFahToKelvin.Text = resFahToKel.ToString("F2");
        }

       

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            double valor3, resKelToCel, resKelToFah;
            valor3 = double.Parse(txtKels.Text);

            resKelToCel = valor3  - 273.15;
            resKelToFah = (valor3 - 273.15) * 9 / 5 + 32;
            respKelToCelsius.Text = resKelToCel.ToString("F2");
            respKelToFahrenheits.Text = resKelToFah.ToString("F2");
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
