using Atividade3.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Atividade4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> alunos = new List<Aluno>();

        [HttpGet("BuscarAlunos")]
        public async Task<ActionResult<List<Aluno>>> GetAlunos()
        {
            return Ok(alunos);
        }

        [HttpGet("BuscarAluno/{ra}")]
        public async Task<ActionResult<Aluno>> GetAlunoByRA(string ra)
        {
            var aluno = alunos.FirstOrDefault(a => a.RA == ra);
            if (aluno == null)
            {
                return NotFound($"Aluno com RA {ra} não encontrado.");
            }
            return Ok(aluno);
        }

        [HttpPost("AdicionarAluno")]
        public async Task<ActionResult> AddAluno([FromBody] Aluno novoAluno)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if(novoAluno is null)
            {
                return BadRequest("Dados do aluno não podem ser nulos.");
            }
            
            if(alunos.Any(a => a.RA == novoAluno.RA))
            {
                return Conflict($"Aluno com RA {novoAluno.RA} já existe.");
            }

            alunos.Add(novoAluno);
            return Ok($"O aluno com RA {novoAluno.RA} foi adicionado com sucesso.");
        }

        [HttpPut("EditaAluno")]
        public async Task<ActionResult> EditarAluno([FromBody] Aluno editarAluno, string ra)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var aluno = alunos.FirstOrDefault(a => a.RA == ra);
            if (aluno is null || aluno.RA != ra)
            {
                return BadRequest("Dados do aluno não podem ser nulos.");
            }
            aluno.RA = editarAluno.RA;
            aluno.Nome = editarAluno.Nome;
            aluno.CPF = editarAluno.CPF;
            aluno.Email = editarAluno.Email;
            aluno.Ativo = editarAluno.Ativo;

            return Ok($"Aluno com {ra} editado!");
        }

        [HttpDelete("DeletarAluno")]
        public async Task<ActionResult> DeletarAluno(string ra)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var aluno = alunos.FirstOrDefault(a => a.RA == ra);
            if (aluno is null || aluno.RA != ra)
            {
                return BadRequest("Dados do aluno não podem ser nulos.");
            }

            alunos.Remove(aluno);
            return NoContent();
        }
    }
}
