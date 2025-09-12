using Atividade5.Models;
using Atividade5.Repositories;

namespace Atividade5.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public List<Produto> BuscarProdutos()
        {
            var produtos = _produtoRepository.ObterProdutos();
            if (produtos is null || produtos.Count() == 0)
                throw new Exception("Não existe produtos cadastrados");

            return(produtos);
        }

        public Produto BuscarProdutoPorId(int id)
        {
            var produto = _produtoRepository.ObterProdutoPorId(id);
            if (produto is null)
                throw new Exception($"Produto com ID: {id} não encontrado");

            return (produto);
        }

        public void AdicionarProduto(Produto produto)
        {
            var produtoExistente = _produtoRepository.ObterProdutoPorId(produto.Id);
            if (produto != null)
                throw new Exception("Produto já cadastrado!");

            _produtoRepository.AdicionarProduto(produto);
        }

        public bool AtualizarProduto(int id, Produto produto)
        {
            if (id == 0 || produto is null)
                throw new Exception("Produto não encontrado!");

            if(id != produto.Id)
                throw new Exception("O ID do produto atualizado deve ser igual ao ID fornecido.");

            return _produtoRepository.AtualizarProduto(produto);
        }

        public bool DeletarProduto(int id)
        {
            if (id == 0)
                throw new Exception("Produto não encontrado!");

            return _produtoRepository.RemoverProduto(id);
        }
    }
}
