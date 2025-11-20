using MySql.Data.MySqlClient;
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
    public partial class Empleado : Form
    {
        public Empleado()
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
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Times New Roman", 12, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Times New Roman", 10);
            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.DodgerBlue;


            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "idEmpleado", DataPropertyName = "idEmpleado", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "nombre", DataPropertyName = "nombre", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "apellido", DataPropertyName = "apellido", Width = 100 });
            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "puesto", DataPropertyName = "puesto", Width = 100 });
        }

        private void LoadData()
        {
            string connectionString = "server=localhost;port=3306;database=SoftwareQIU_BD;uid=SoftwareQIU;password=12345;";
            using (MySqlConnection conexion = new MySqlConnection(connectionString))
            {
                try
                {
                    conexion.Open();
                    string query = "SELECT idEmpleado, nombre, apellido, puesto FROM Empleado ";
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

                    string query = "INSERT INTO Empleado (nombre, apellido, puesto) " +
                                   "VALUES (@nombre, @apellido, @puesto)";

                    MySqlCommand comando = new MySqlCommand(query, conexion);
                    comando.Parameters.AddWithValue("@nombre", textBox1.Text);
                    comando.Parameters.AddWithValue("@apellido", textBox2.Text);
                    comando.Parameters.AddWithValue("@puesto", textBox3.Text);


                    comando.ExecuteNonQuery();


                    MessageBox.Show("Empleado registrado correctamente", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox3.Clear();
                    LoadData();

                }



                catch (Exception ex)
                {

                    MessageBox.Show("Error al registrar el Empleado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
