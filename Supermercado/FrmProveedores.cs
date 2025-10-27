using Microsoft.VisualBasic;
using Npgsql;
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


namespace Supermercado
{
    public partial class FrmProveedores : Form
    {
        public FrmProveedores()
        {
            InitializeComponent();
        }
        string conexion = "Host=localhost;Port=5432;Username=admin;Password=admin;Database=Proyecto;";
        private void BuscarProveedor(string texto)
        {
            string query = "SELECT * FROM empresas WHERE nombreempresa ILIKE @filtro";

            using (NpgsqlConnection con = new NpgsqlConnection("Host=localhost;Port=5432;Database=Proyecto;Username=admin;Password=admin"))
            using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@filtro", "%" + texto + "%");
                NpgsqlDataAdapter da = new NpgsqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvProveedores.DataSource = dt;
            }
        }


        private void editarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["id"].Value);
                string empresa = Interaction.InputBox("Nueva empresa:", "Editar", dgvProveedores.CurrentRow.Cells["empresa"].Value.ToString());

                using (NpgsqlConnection con = new NpgsqlConnection(conexion))
                {
                    con.Open();
                    string query = "UPDATE proveedores SET empresa = @empresa WHERE id = @id";
                    NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Proveedor actualizado.");
                CargarProveedores();
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor para editar.");
            }
        }

        private void agregarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                string empresa = Interaction.InputBox("Empresa:");
                string tipo_producto = Interaction.InputBox("Tipo de producto:");
                string direccion = Interaction.InputBox("Dirección:");
                string tel_princ = Interaction.InputBox("Teléfono principal:");
                string tel_sec = Interaction.InputBox("Teléfono secundario:");
                string email = Interaction.InputBox("Email:");

                using (NpgsqlConnection con = new NpgsqlConnection(conexion))
                {
                    con.Open();
                    string query = "INSERT INTO proveedores (empresa, tipo_producto, direccion, nro_tel_princ, nro_tel_sec, email) " +
                                   "VALUES (@empresa, @tipo_producto, @direccion, @nro_tel_princ, @nro_tel_sec, @email)";
                    NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@empresa", empresa);
                    cmd.Parameters.AddWithValue("@tipo_producto", tipo_producto);
                    cmd.Parameters.AddWithValue("@direccion", direccion);
                    cmd.Parameters.AddWithValue("@nro_tel_princ", tel_princ);
                    cmd.Parameters.AddWithValue("@nro_tel_sec", tel_sec);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Proveedor agregado correctamente.");
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar proveedor: " + ex.Message);
            }

        }

        private void eliminarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count > 0)
            {
                int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["id"].Value);
                DialogResult result = MessageBox.Show("¿Seguro que desea eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    using (NpgsqlConnection con = new NpgsqlConnection(conexion))
                    {
                        con.Open();
                        string query = "DELETE FROM proveedores WHERE id = @id";
                        NpgsqlCommand cmd = new NpgsqlCommand(query, con);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Proveedor eliminado.");
                    CargarProveedores();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un proveedor para eliminar.");
            }

        }

        private void CargarProveedores()
        {
            try
            {
                using (NpgsqlConnection con = new NpgsqlConnection(conexion))
                {
                    con.Open();
                    string query = "SELECT id, empresa, tipo_producto, direccion, nro_tel_princ, nro_tel_sec, email FROM proveedores";
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvProveedores.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }

        private void FrmProveedores_Load(object sender, EventArgs e)
        {
            CargarProveedores();
        }

        private void txtBuscador_TextChanged(object sender, EventArgs e)
        {
            BuscarProveedor(txtBuscador.Text);
        }
    }
}
