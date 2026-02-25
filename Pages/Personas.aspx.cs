using System;
using System.Collections.Generic;
using System.IO;
using Evaluacion_1.Models;

namespace Evaluacion_1.Pages
{
    public partial class Personas : System.Web.UI.Page
    {
        string ruta;

        protected void Page_Load(object sender, EventArgs e)
        {
            ruta = Server.MapPath("~/App_Data/personas.csv");

            if (!IsPostBack)
                CargarPersonas();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Persona p = new Persona(
                    txtNombre.Text,
                    txtApellido.Text,
                    txtCorreo.Text,
                    txtTelefono.Text,
                    txtDireccion.Text
                );

                using (StreamWriter sw = new StreamWriter(ruta, true))
                {
                    sw.WriteLine($"{p.Nombre},{p.Apellido},{p.Correo},{p.Telefono},{p.Direccion}");
                }

                Limpiar();
                CargarPersonas();
            }
            catch (Exception ex)
            {
                Response.Write("Error: " + ex.Message);
            }
        }

        void CargarPersonas()
        {
            if (!File.Exists(ruta)) return;

            List<Persona> lista = new List<Persona>();

            foreach (var linea in File.ReadAllLines(ruta))
            {
                var d = linea.Split(',');
                lista.Add(new Persona(d[0], d[1], d[2], d[3], d[4]));
            }

            gridPersonas.DataSource = lista;
            gridPersonas.DataBind();
        }

        void Limpiar()
        {
            txtNombre.Text = "";
            txtApellido.Text = "";
            txtCorreo.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
        }
    }
}