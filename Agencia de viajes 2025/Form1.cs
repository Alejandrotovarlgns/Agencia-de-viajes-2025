namespace Agencia_de_viajes_2025
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            frmReservas reservas = new frmReservas(); // Crear instancia del formulario 
            reservas.Show();                     // Mostrar el formulario
        }

        private void btnDestino_Click(object sender, EventArgs e)
        {
            FrmDestinos destinos = new FrmDestinos(); // Crear instancia del formulario 
            destinos.Show();                     // Mostrar el formulario
        }

        private void btnOfertas_Click(object sender, EventArgs e)
        {
              // Mostrar el formulario
        }

        private void btnOfertas_Click_1(object sender, EventArgs e)
        {
            FrmOfertas ofertas = new FrmOfertas(); // Crear instancia del formulario 
            ofertas.Show();       
        }
    }
}
