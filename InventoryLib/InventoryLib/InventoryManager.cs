using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryLib
{
    public class InventoryManager
    {
        public static List<Produto> produtos = new List<Produto>();

        //
        public static event Action ProdutoAdicionado, ProdutoRemovido;

        public static void AdicionarProduto(int Id, string Nome, int Quantia)
        {
            produtos.Add(new Produto {  Id = Id, Nome = Nome, Quantia = Quantia });

            //
            ProdutoAdicionado?.Invoke();
        }

        public static void RemoverProduto(int? Id, string Nome) 
        {
            for (int i = produtos.Count - 1; i >=0; i--)
            {
                if (produtos[i].Id == Id || produtos[i].Nome == Nome)
                    produtos.RemoveAt(i);
            }
            ProdutoRemovido?.Invoke();
        }

        public static List<Produto> ConsultarEstoque()
        {
            return produtos;
        }
    }
}
