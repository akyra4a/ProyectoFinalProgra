using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PrograFinal
{
    public partial class Maestros : Form
    {
        string cadena = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Calificaciones.mdf;Integrated Security=True";
        int idSeleccionado = 0;

        public Maestros()
        {
            InitializeComponent();
        }

        private void Maestros_Load(object sender, EventArgs e)
        {
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.CellClick += dataGridView1_CellClick;

            CargarDatos();
        }

        // ---------- MÉTODOS AUXILIARES ----------

        private void CargarDatos(string filtro = "")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Notas WHERE Nombre LIKE '%' + @Nombre + '%' ORDER BY Id DESC", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", filtro);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;

                    if (dataGridView1.Columns.Contains("Id"))
                        dataGridView1.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtMateria.Clear();
            txtNota1.Clear();
            txtNota2.Clear();
            txtNota3.Clear();
            idSeleccionado = 0;
            txtNombre.Focus();
        }

        private bool ValidarCampos(out decimal n1, out decimal n2, out decimal n3)
        {
            n1 = n2 = n3 = 0;

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtMateria.Text))
            {
                MessageBox.Show("Escribe el nombre y la materia.");
                return false;
            }

            if (!decimal.TryParse(txtNota1.Text, out n1) ||
                !decimal.TryParse(txtNota2.Text, out n2) ||
                !decimal.TryParse(txtNota3.Text, out n3))
            {
                MessageBox.Show("Las notas deben ser números.");
                return false;
            }

            if (n1 < 0 || n1 > 10 || n2 < 0 || n2 > 10 || n3 < 0 || n3 > 10)
            {
                MessageBox.Show("Las notas deben estar entre 0 y 10.");
                return false;
            }

            return true;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtMateria.Text = fila.Cells["Materia"].Value.ToString();
            txtNota1.Text = fila.Cells["Nota1"].Value.ToString();
            txtNota2.Text = fila.Cells["Nota2"].Value.ToString();
            txtNota3.Text = fila.Cells["Nota3"].Value.ToString();
        }

        // ---------- BOTONES ----------

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out decimal n1, out decimal n2, out decimal n3)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Notas (Nombre, Materia, Nota1, Nota2, Nota3) " +
                    "VALUES (@Nombre, @Materia, @Nota1, @Nota2, @Nota3)", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Materia", txtMateria.Text.Trim());
                    cmd.Parameters.AddWithValue("@Nota1", n1);
                    cmd.Parameters.AddWithValue("@Nota2", n2);
                    cmd.Parameters.AddWithValue("@Nota3", n3);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Guardado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un registro de la tabla.");
                return;
            }

            if (!ValidarCampos(out decimal n1, out decimal n2, out decimal n3)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Notas SET Nombre=@Nombre, Materia=@Materia, " +
                    "Nota1=@Nota1, Nota2=@Nota2, Nota3=@Nota3 WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Materia", txtMateria.Text.Trim());
                    cmd.Parameters.AddWithValue("@Nota1", n1);
                    cmd.Parameters.AddWithValue("@Nota2", n2);
                    cmd.Parameters.AddWithValue("@Nota3", n3);
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Actualizado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar: " + ex.Message);
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un registro de la tabla.");
                return;
            }

            if (MessageBox.Show("¿Seguro que quieres borrar este registro?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Notas WHERE Id=@Id", con))
                {
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Borrado correctamente.");
                LimpiarCampos();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al borrar: " + ex.Message);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarDatos(txtBusqueda.Text.Trim());
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBusqueda.Clear();
            LimpiarCampos();
            CargarDatos();
        }

        // ---------- EVENTOS VACÍOS (los usa el Diseñador, no los borres) ----------

        private void txtNombre_TextChanged(object sender, EventArgs e) { }
        private void txtMateria_TextChanged(object sender, EventArgs e) { }
        private void txtNota1_TextChanged(object sender, EventArgs e) { }
        private void txtNota2_TextChanged(object sender, EventArgs e) { }
        private void txtNota3_TextChanged(object sender, EventArgs e) { }
        private void txtBusqueda_TextChanged(object sender, EventArgs e) { }
    }
}