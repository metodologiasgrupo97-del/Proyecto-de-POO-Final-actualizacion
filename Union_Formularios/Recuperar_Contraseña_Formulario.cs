using System;
using System.Windows.Forms;
using Dominio;

namespace Union_Formularios
{
    public partial class Recuperar_Contraseña_Formulario : Form
    {
        public Recuperar_Contraseña_Formulario()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRecuperar.Text))
            {
                label2.Text = "Ingrese su usuario o correo.";
                return;
            }
            var usuario = new Dominio.Modelo_Dominio_Usuario();
            var resultado = usuario.Recuperar_Contraseña(txtRecuperar.Text.Trim());
            label2.Text = resultado;
        }
    }
}
