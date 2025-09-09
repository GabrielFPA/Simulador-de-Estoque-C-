using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InventoryLib;

namespace InventoryApp
{
    public partial class Estoque : Form
    {
        public Estoque()
        {
            InitializeComponent();
            listProducts.FullRowSelect = true;
            listProducts.GridLines = true;
        }

        private void Estoque_Load(object sender, EventArgs e)
        {
            CarregarProdutosListView();
            InventoryManager.ProdutoAdicionado += CarregarProdutosListView;
            InventoryManager.ProdutoRemovido += CarregarProdutosListView;
        }

        private void bttnMenos_Click(object sender, EventArgs e)
        {
            var item = listProducts.SelectedItems[0];

            int quantidade = Convert.ToInt32(item.SubItems[2].Text);
            quantidade--;

            // Atualiza a quantidade na ListView
            item.SubItems[2].Text = quantidade.ToString();

            txtQtd.Text = quantidade.ToString();
        }

        private void btnnMais_Click(object sender, EventArgs e)
        {
            var item = listProducts.SelectedItems[0];

            int quantidade = Convert.ToInt32(item.SubItems[2].Text);
            quantidade++;

            // Atualiza a quantidade na ListView
            item.SubItems[2].Text = quantidade.ToString();

            txtQtd.Text = quantidade.ToString();
        }

        private void bttnSave_Click(object sender, EventArgs e)
        {
            if (listProducts.SelectedItems.Count > 0)
            {
                var item = listProducts.SelectedItems[0];

                int id = Convert.ToInt32(item.SubItems[0].Text);
                string nome = item.SubItems[1].Text;
                int novaQtd = Convert.ToInt32(item.SubItems[2].Text);

                Produto produtoEncontrado = null;

                foreach (var p in InventoryManager.ConsultarEstoque())
                {
                    if (p.Id == id && p.Nome == nome)
                    {
                        produtoEncontrado = p;
                        break; // achou o produto, não precisa continuar
                    }
                }

                if (produtoEncontrado != null)
                {
                    produtoEncontrado.Quantia = novaQtd;
                }
            }
        }

        private void bttnRemove_Click(object sender, EventArgs e)
        {
            if (listProducts.SelectedItems.Count > 0)
            {
                var item = listProducts.SelectedItems[0];
                InventoryManager.RemoverProduto(Convert.ToInt32(item.SubItems[0].Text), item.SubItems[1].Text);
                MessageBox.Show($"Produto '{item.SubItems[1].Text}' removido do estoque.");
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listProducts.SelectedItems.Count > 0)
            {
                var item = listProducts.SelectedItems[0]; // pega o item selecionado
                txtQtd.Text = item.SubItems[2].Text; // mostra a quantidade na TextBox
            }
        }

        private void CarregarProdutosListView()
        {
            listProducts.Items.Clear();

            List<Produto> estoque = InventoryManager.ConsultarEstoque();

            foreach (var produto in estoque)
            {
                ListViewItem item = new ListViewItem(produto.Id.ToString());
                item.SubItems.Add(produto.Nome);
                item.SubItems.Add(produto.Quantia.ToString());

                listProducts.Items.Add(item);
            }
        }

        private void txtQtd_TextChanged(object sender, EventArgs e)
        {

        }

        private void bttnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
