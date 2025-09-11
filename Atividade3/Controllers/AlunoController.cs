using Atividade3.Models;
using Atividade4.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Atividade4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunoController : ControllerBase
    {
        private readonly IAlunoService _alunoService;

        public AlunoController(IAlunoService alunoService)
        {
            _alunoService = alunoService;
        }

        [HttpGet("BuscarAlunos")]
        public ActionResult<List<Aluno>> BuscarAlunos()
        {
            var pessoas = _alunoService.BuscarAlunos();
            return Ok(pessoas);
        }

        [HttpGet("BuscarAluno/{ra}")]
        public ActionResult<Aluno> BuscarAlunosPorRa(string ra)
        {
            var aluno = _alunoService.BuscarAlunoPorRa(ra);
            if (aluno == null)
            {
                return NotFound($"Aluno com RA {ra} não encontrado.");
            }
            return Ok(aluno);
        }

        [HttpPost("AdicionarAluno")]
        public async Task<ActionResult> AdicionarAluno([FromBody] Aluno novoAluno)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if(novoAluno is null)
            {
                return BadRequest("Dados do aluno não podem ser nulos.");
            }
            
            _alunoService.AdicionarAluno(novoAluno);
            return Ok($"O aluno com RA {novoAluno.RA} foi adicionado com sucesso.");
        }

        [HttpPut("EditaAluno")]
        public async Task<ActionResult> EditarAluno([FromBody] Aluno editarAluno, string ra)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            if (editarAluno is null || editarAluno.RA != ra)
            {
                return BadRequest("Dados do aluno não podem ser nulos.");
            }
            
            _alunoService.EditarAluno(ra, editarAluno);
            return Ok($"Aluno com {ra} editado!");
        }

        [HttpDelete("DeletarAluno")]
        public async Task<ActionResult> DeletarAluno(string ra)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            
            if (ra is null)
            {
                return BadRequest("Dados do aluno não podem ser nulos.");
            }
            _alunoService.RemoverAluno(ra);
            return NoContent();
        }
    }
}
