using Atividade3.Models;

namespace Atividade4.Repositories
{
    public class AlunoRepository : IAlunoRepository
    {
        private readonly List<Aluno> _alunos = new List<Aluno>();

        public AlunoRepository(List<Aluno> alunos)
        {
            _alunos = alunos;
        }

        public List<Aluno> ObterAlunos()
        {
            return _alunos;
        }
        public Aluno ObterAlunoPorRa(string ra)
        {
            return _alunos.FirstOrDefault(a => a.RA == ra);
        }

        public void AdicionarAluno(Aluno novoAluno)
        {
            _alunos.Add(novoAluno);
        }

        public bool AtualizarAluno(Aluno alunoAtualizado)
        {
            var alunoExistente = ObterAlunoPorRa(alunoAtualizado.RA);
            if (alunoExistente == null)
            {
                return false;
            }
            alunoExistente.Nome = alunoAtualizado.Nome;
            alunoExistente.Email = alunoAtualizado.Email;
            alunoExistente.CPF = alunoAtualizado.CPF;
            alunoExistente.Ativo = alunoAtualizado.Ativo;
            return true;
        }

        public bool RemoverAluno(string ra)
        {
            var aluno = ObterAlunoPorRa(ra);
            if (aluno == null)
            {
                return false;
            }
            _alunos.Remove(aluno);
            return true;
        }
    }
}
