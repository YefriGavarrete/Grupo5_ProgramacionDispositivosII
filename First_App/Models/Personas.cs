using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace First_App.Models
{
    public class Personas
    {

        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; } = DateTime.Now;

        [Unique]
        public string Correo { get; set; } = string.Empty;
        [Unique]
        public string Telefono { get; set; } = string.Empty;


    }
}
