using Atividade3.Models;
using Atividade4.Repositories;

namespace Atividade4.Services
{
    public class AlunosService : IAlunoService
    {
        private readonly IAlunoRepository _alunoRepository;
        public AlunosService(IAlunoRepository alunoRepository)
        {
            _alunoRepository = alunoRepository;
        }
        public List<Aluno> BuscarAlunos()
        {
            var alunos = _alunoRepository.ObterAlunos();
            if(alunos is null)
            {
                throw new Exception("Nenhum aluno encontrado.");
            }
            return alunos;
        }
        public Aluno BuscarAlunoPorRa(string ra)
        {
            var aluno = _alunoRepository.ObterAlunoPorRa(ra);
            if(aluno is null)
            {
                throw new Exception($"Aluno com RA {ra} não encontrado.");
            }
            return aluno;
        }
        public void AdicionarAluno(Aluno novoAluno)
        {
            var alunoExistente = _alunoRepository.ObterAlunoPorRa(novoAluno.RA);
            if(alunoExistente is not null)
            {
                throw new Exception($"Aluno com RA {novoAluno.RA} já existe.");
            }
            _alunoRepository.AdicionarAluno(novoAluno);
        }
        public bool EditarAluno(string ra, Aluno alunoAtualizado)
        {
            var alunoExistente = _alunoRepository.ObterAlunoPorRa(ra);
            if(ra != alunoAtualizado.RA)
                throw new Exception("O RA do aluno atualizado deve ser igual ao RA fornecido.");

            if (ra is null || alunoExistente is null)
                throw new Exception($"Aluno com RA {ra} não encontrado.");

            return _alunoRepository.AtualizarAluno(alunoAtualizado);
        }
        public bool RemoverAluno(string ra)
        {
            var alunoExistente = _alunoRepository.ObterAlunoPorRa(ra);
            if (alunoExistente is null)
                throw new Exception($"Aluno com RA {ra} não encontrado.");

            return _alunoRepository.RemoverAluno(ra);
        }
    }
}
