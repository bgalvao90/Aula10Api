using Atividade5.Models;
using Atividade5.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Atividade5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpGet("ObterProdutos")]
        public ActionResult<List<Produto>> ObterProdutos()
        {
            var produtos = _produtoService.BuscarProdutos();
            return Ok(produtos);
        }

        [HttpGet("ObterProduto/{id}")]
        public ActionResult<Produto> ObterProduto(int id)
        {
            var produto = _produtoService.BuscarProdutoPorId(id);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado." });
            }
            return Ok(produto);
        }

        [HttpPost("AdicionarProduto")]
        public ActionResult AdicionarProduto([FromBody] Produto novoProduto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _produtoService.AdicionarProduto(novoProduto);
            return Ok(new { message = "Produto adicionado com sucesso!" });
        }

        [HttpPut("AtualizarProduto/{id}")]
        public ActionResult AtualizarProduto(int id, [FromBody] Produto produtoAtualizado)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var produto = _produtoService.AtualizarProduto(id, produtoAtualizado);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado." });
            }
           
            return Ok(new { message = "Produto atualizado com sucesso!" });
        }

        [HttpDelete("RemoverProduto/{id}")]
        public ActionResult RemoverProduto(int id)
        {
            var produto = _produtoService.DeletarProduto(id);
            if (produto == null)
            {
                return NotFound(new { message = "Produto não encontrado." });
            }
            return Ok(new { message = "Produto removido com sucesso!" });
        }
    }
}
