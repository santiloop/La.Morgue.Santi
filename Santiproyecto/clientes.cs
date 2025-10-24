using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Santiproyecto
{
    public class clientes

    {
        public DataTable lista { get; set; }

        public clientes()
        {
            lista = new DataTable();
            lista.TableName = "clientes";
            lista.Columns.Add("NombreCompleto");
            lista.Columns.Add("CausaDeMuerte");
            lista.Columns.Add("id", typeof(int)); }

            private void leerarchivo()
        {
            if (System.IO.File.Exists("clientes.xml"))
            {
                lista.ReadXml("clientes.xml");
            }
        }

            public void insert (Cliente cliente)
            {
            lista.Rows.Add();
            int nuevorenglon = lista.Rows.Count - 1;
            lista.Rows[nuevorenglon]["NombreCompleto"] = cliente.NombreCompleto;
            lista.Rows[nuevorenglon]["CausaDeMuerte"] = cliente.CausaDeMuerte;
            lista.Rows[nuevorenglon]["id"] = cliente.id;
            lista.Rows[nuevorenglon]["FechaDeNacimiento"] = cliente.FechaDeNacimiento;
            lista.WriteXml("clientes.xml");

            
    }
    }
}
