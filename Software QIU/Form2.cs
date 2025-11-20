using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Software_QIU.Form2;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Software_QIU
{

    public partial class Form2 : Form
    {
        private List<Producto> productos = new List<Producto>();

        public Form2()
        {
            InitializeComponent();


        }
        private void InstalledPrintersCombo()
        {
            // Add list of installed printers found to the combo box.
            // The pkInstalledPrinters string will be used to provide the display string.
            String pkInstalledPrinters;
            for (int i = 0; i < PrinterSettings.InstalledPrinters.Count; i++)
            {
                pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                comboBox1.Items.Add(pkInstalledPrinters);

            }
            comboBox1.Text = "PDFLite";
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
          
      

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Obtener los valores de los TextBoxes
            string nombreProducto = textBox1.Text;
            string descripcion = textBox2.Text;
            int cantidad = Convert.ToInt32(textBox3.Text);
            decimal precio = Convert.ToDecimal(textBox4.Text);

            // Agregar una nueva fila al DataGridView
            if (textBox1.Text != string.Empty && textBox2.Text != string.Empty && textBox3.Text != string.Empty && textBox4.Text != string.)


        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

       
    }




