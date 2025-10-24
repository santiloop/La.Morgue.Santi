using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Santiproyecto
{
    public class Cliente
    {
        public string NombreCompleto { get; set; }
        public string CausaDeMuerte { get; set; }
        public int id { get; set; }
       public int FechaDeNacimiento { get; set; }

        public Cliente(
            string nombreCompleto, 
            string causaDeMuerte, 
            int id, 
            int fechaDeNacimiento)
        {
            NombreCompleto = nombreCompleto;
            CausaDeMuerte = causaDeMuerte;
            this.id = id;
            FechaDeNacimiento = fechaDeNacimiento;
        }

        public override string ToString()
        {
            return $"ID: {id}, Nombre Completo: {NombreCompleto}, Fecha de Nacimiento: {FechaDeNacimiento}, Causa de Muerte: {CausaDeMuerte}";
        }
    }
}
