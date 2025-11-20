using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Software_QIU
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form formulario = new Form1();
            formulario.Show();
            Hide();


            string contraseña = textBox1.Text;

            if (contraseña == "12345")
            {
                MessageBox.Show("Completado");
            }
            else
            {
                MessageBox.Show("Algo esta incorrecto");


            }
        }
    }
}
