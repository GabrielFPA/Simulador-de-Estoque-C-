using InventoryLib;
using System.Numerics;

namespace InventoryApp
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bttnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(txtBoxId.Text);
                string nome = txtBoxName.Text;
                int qtd = Convert.ToInt32(txtBoxQtd.Text);

                if (string.IsNullOrEmpty(nome))
                {
                    MessageBox.Show("Insira um Nome para o Produto.");
                }

                var lista = InventoryManager.ConsultarEstoque();
                bool encontrado = false;

                foreach (var produto in lista)
                {
                    if (produto.Id == id && produto.Nome == nome)
                    {
                        produto.Quantia += qtd;
                        MessageBox.Show($"Estoque de '{nome}' atualizado.\nID: {id}\nQuantidade: {produto.Quantia - qtd} +{qtd}");
                        encontrado = true;
                        break;
                    }
                    // verifica se o ID já existe com outro nome
                    else if (produto.Id == id && produto.Nome != nome)
                    {
                        MessageBox.Show("Erro.\nO ID informado já está cadastrado mas com outro nome.");
                        return;
                    }
                    // verifica se o produto já existe com outro ID
                    else if (produto.Nome == nome && produto.Id != id)
                    {
                        MessageBox.Show("Erro.\nO produto já está cadastrado mas com outro ID.");
                        return;
                    }
                }

                if (!encontrado)
                {
                    InventoryManager.AdicionarProduto(id, nome, qtd);
                    MessageBox.Show($"Produto '{nome}' cadastrado.\nID: {id}\nQuantidade: {qtd}");
                }
            }
            catch (System.FormatException)
            {
                MessageBox.Show("Erro.\nO ID ou Quantidade do produto está inválido.");
            }
        }

        private void bttnConsult_Click(object sender, EventArgs e)
        {
            // Cria uma nova form 'Estoque'.
            Estoque formEstoque = new Estoque();

            // Exibe a form.
            formEstoque.Show();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
