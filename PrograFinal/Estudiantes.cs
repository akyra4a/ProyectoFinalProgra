using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PrograFinal
{
    public partial class Estudiantes : Form
    {
        string cadena = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Calificaciones.mdf;Integrated Security=True";

        public Estudiantes()
        {
            InitializeComponent();
        }

        private void Estudiantes_Load(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            CargarDatos();
        }

        private void CargarDatos(string filtro = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Nombre, Materia, Nota1, Nota2, Nota3, Promedio FROM Notas " +
                    "WHERE Nombre LIKE '%' + @Nombre + '%' ORDER BY Nombre, Materia", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", filtro);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Escribe tu nombre para buscar.");
                return;
            }

            CargarDatos(txtNombre.Text.Trim());

            if (dataGridView1.Rows.Count == 0)
                MessageBox.Show("No se encontraron notas para ese nombre.");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            CargarDatos();
            txtNombre.Focus();
        }

        // ---------- EVENTOS VACÍOS (los usa el Diseñador, no los borres) ----------

        private void txtNombre_TextChanged(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}