using static System.Net.Mime.MediaTypeNames;

namespace Santiproyecto
{
    public partial class frmmorgue : Form
    {
        public frmmorgue()

            private clientes clientes = new clientes();
        {
            InitializeComponent();
        DGV.DataSource = clientes.lista;

            private void bt.aceptar_click(object sender, EventArgs e)

            clientes cliente = new clientes(
                textnombre.text,
                textmuerte.text,
                Convert.toint32(textid.text),
                Convert.toint32(textfechas.text)
                );
    }
}
    }
}
