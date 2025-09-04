using Atividade5.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Atividade5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private static List<Produto> produtos = new List<Produto>();

        [HttpGet("ObterProdutos")]
        public async Task<ActionResult<List<Produto>>> ObterProdutos()
        {
            return Ok(produtos);
        }

        [HttpGet("ObterProduto/{id}")]
        public async Task<ActionResult<Produto>> ObterProduto(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado." });
            }
            return Ok(produto);
        }

        [HttpPost("AdicionarProduto")]
        public async Task<ActionResult> AdicionarProduto([FromBody] Produto novoProduto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            produtos.Add(novoProduto);
            return Ok(new { message = "Produto adicionado com sucesso!" });
        }

        [HttpPut("AtualizarProduto/{id}")]
        public async Task<ActionResult> AtualizarProduto(int id, [FromBody] Produto produtoAtualizado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado." });
            }
            produto.Descricao = produtoAtualizado.Descricao;
            produto.Preco = produtoAtualizado.Preco;
            produto.Estoque = produtoAtualizado.Estoque;
            produto.CodigoProduto = produtoAtualizado.CodigoProduto;
            return Ok(new { message = "Produto atualizado com sucesso!" });
        }

        [HttpDelete("RemoverProduto/{id}")]
        public async Task<ActionResult> RemoverProduto(int id)
        {
            var produto = produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado." });
            }
            produtos.Remove(produto);
            return Ok(new { message = "Produto removido com sucesso!" });
        }
    }
}
