using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PrograFinal
{
    public partial class Form1 : Form
    {
        string cadena = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Calificaciones.mdf;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Escribe tu nombre y contraseña.");
                return;
            }

            try
            {
                string rol = null;

                using (SqlConnection con = new SqlConnection(cadena))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Rol FROM Usuarios WHERE Nombre=@Nombre AND Password=@Password", con))
                {
                    cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                    con.Open();
                    object resultado = cmd.ExecuteScalar();
                    if (resultado != null) rol = resultado.ToString();
                }

                if (rol == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Form destino;
                if (rol == "Maestro")
                    destino = new Maestros();
                else
                    destino = new Estudiantes();

                this.Hide();
                destino.FormClosed += (s, args) =>
                {
                    txtPassword.Clear();
                    this.Show();
                };
                destino.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar sesión: " + ex.Message);
            }
        }

        // ---------- EVENTOS VACÍOS (los usa el Diseñador, no los borres) ----------

        private void txtNombre_TextChanged(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
    }
}