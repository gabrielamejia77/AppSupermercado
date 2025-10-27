using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Supermercado
{
    public partial class FrmIngresar : Form
    {
        public FrmIngresar()
        {
            InitializeComponent();
        }

        private void butIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContraseña.Text.Trim();

            string query = $"SELECT * FROM usuarios_sistema WHERE usuario = '{usuario}' AND contrasena = '{contrasena}'";

            Datos datos = new Datos();
            DataSet ds = datos.GetAllData(query);

            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                MessageBox.Show("Bienvenido al sistema.");
                Supermercado menu = new Supermercado();
                menu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }

        }
    }
}
