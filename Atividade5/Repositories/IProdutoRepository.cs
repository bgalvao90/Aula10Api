using Atividade5.Models;

namespace Atividade5.Repositories
{
    public interface IProdutoRepository
    {
        List<Produto> ObterProdutos();
        Produto ObterProdutoPorId(int id);
        void AdicionarProduto(Produto produto);
        bool AtualizarProduto(Produto produto);
        bool RemoverProduto(int id);
    }
}
