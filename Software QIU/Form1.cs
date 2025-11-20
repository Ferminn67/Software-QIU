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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void sobreQIUToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form formulario = new Form7();
            formulario.Show();
            Show();
        }

        private void crearFacturaToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Form formulario = new Form2();
            formulario.Show();
            Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {


            Form formulario = new Form2();
            formulario.Show();
            Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Form formulario = new Form4();
            formulario.Show();
            Show();
        }

        private void contraseñaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new Form3();
            formulario.Show();
            Show();
        }

        private void ventanaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            
            
            Form formulario = new Form8();
            formulario.Show();
            Show();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Form formulario = new Form5();
            formulario.Show();
            Show();
        }

        private void entidadesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new Form5();
            formulario.Show();
            Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Form formulario = new Form6();
            formulario.Show();
            Show();
        }

        private void productoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form formulario = new Form6();
            formulario.Show();
            Show();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

            Form formulario = new Form7();
            formulario.Show();
            Show();
        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form formulario = new Form4();
            formulario.Show();
            Show();


        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {
       
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            Form formulario = new Empleado();
            formulario.Show();
            Show();
        }

        private void toolTip5_Popup(object sender, PopupEventArgs e)
        {

        }
    }
}
