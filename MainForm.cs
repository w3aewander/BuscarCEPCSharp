namespace CadClientesComCEP
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            var buscaCepCorreios = new BuscaCepCorreios();
            btnBuscarCep.Click += async (s, e) =>
            {
                string cep = txtCep.Text.Trim();
                if (!string.IsNullOrEmpty(cep))
                {
                    try
                    {
                        Endereco endereco = await buscaCepCorreios.BuscarCep(cep);
                        if (endereco != null)
                        {
   
                            txtLogroudouro.Text = endereco.Logradouro;
                            txtBairro.Text = endereco.Bairro;
                            txtCidade.Text = endereco.Localidade;
                            txtUf.Text = endereco.Estado;
                            
                        }
                        else
                        {
                            MessageBox.Show("Endereço não encontrado para o CEP informado.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erro ao buscar o CEP: {ex.Message}");
                    }
                }
                else
                {
                    MessageBox.Show("Por favor, insira um CEP válido.");
                }
            };
        }
    }
}
