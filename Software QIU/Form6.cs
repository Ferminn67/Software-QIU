using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Software_QIU
{

    public partial class Form6 : Form

    {
        public Form6()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadData();

        }


        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("calibri", 12, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("calibri", 10);
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "idProducto", DataPropertyName = "idProducto", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "nombre", DataPropertyName = "nombre", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "descripcion", DataPropertyName = "descripcion", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "precio", DataPropertyName = "precio", Width = 100 });
        }

        private void LoadData()
        {
            string connectionString = "server=localhost;port=3306;database=SoftwareQIU_BD;uid=SoftwareQIU;password=12345;";
            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = "SELECT idProducto, nombre, descripcion, precio FROM Producto ";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conexion);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar los datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = "server=localhost;port=3306;database=SoftwareQIU_BD;uid=SoftwareQIU;password=12345;";


            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {

                    conexion.Open();

                    string query = "INSERT INTO Producto  (nombre, descripcion, precio) " +
                                   "VALUES (@nombre, @descripcion, @precio)";

                    MySqlCommand comando = new MySqlCommand(query, conexion);
                    comando.Parameters.AddWithValue("@nombre", textBox6.Text);
                    comando.Parameters.AddWithValue("@descripcion", textBox1.Text);
                    comando.Parameters.AddWithValue("@precio", textBox2.Text);


                    comando.ExecuteNonQuery();


                    MessageBox.Show("Producto  registrado correctamente", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox6.Clear();
                    textBox1.Clear();
                    textBox2.Clear();
                    LoadData();

                }



                catch (Exception ex)
                {

                    MessageBox.Show("Error al registrar el Producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }




        }
    }
}
