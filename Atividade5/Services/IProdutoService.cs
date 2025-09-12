using Atividade5.Models;

namespace Atividade5.Services
{
    public interface IProdutoService
    {
        List<Produto> BuscarProdutos();
        Produto BuscarProdutoPorId(int id);
        void AdicionarProduto(Produto produto);
        bool AtualizarProduto(int id, Produto produto);
        bool DeletarProduto(int id);
    }
}
