namespace Evaluacion_1.Models
{
    public class Persona
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        public Persona() { }

        public Persona(string n, string a, string c, string t, string d)
        {
            Nombre = n;
            Apellido = a;
            Correo = c;
            Telefono = t;
            Direccion = d;
        }
    }
}