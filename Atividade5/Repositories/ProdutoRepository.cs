using Atividade5.Models;

namespace Atividade5.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly List<Produto> _produtos;

        public ProdutoRepository(List<Produto> produtos)
        {
            _produtos = produtos;
        }

        public List<Produto> ObterProdutos()
        {
            return _produtos.ToList();
        }

        public Produto ObterProdutoPorId(int id)
        {
            return _produtos.Find(p => p.Id == id);
        }

        public void AdicionarProduto(Produto produto)
        {
            _produtos.Add(produto);
        }

        public bool AtualizarProduto(Produto produto)
        {
            var produtoAtualizar = ObterProdutoPorId(produto.Id);
            if(produtoAtualizar is null)
            {
                return false;
            }
            produtoAtualizar.Descricao = produto.Descricao;
            produtoAtualizar.CodigoProduto = produto.CodigoProduto;
            produtoAtualizar.Preco = produto.Preco;
            produtoAtualizar.Estoque = produto.Estoque;
            return true;
        }


        public bool RemoverProduto(int id)
        {
            var produtoRemover = ObterProdutoPorId(id);
            if (produtoRemover is null)
                return false;
            _produtos.Remove(produtoRemover);
            return true;
        }
    }
}
