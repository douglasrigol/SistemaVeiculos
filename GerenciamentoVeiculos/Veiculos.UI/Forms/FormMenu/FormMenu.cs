using Veiculos.Dados;

namespace Veiculos.UI
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            try
            {
                Conexao conexao = new Conexao();
                using var conn = conexao.ObterConexao();
                conn.Open();
                MessageBox.Show("Conectou!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
