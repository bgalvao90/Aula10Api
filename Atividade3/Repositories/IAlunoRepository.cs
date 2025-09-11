using Atividade3.Models;

namespace Atividade4.Repositories
{
    public interface IAlunoRepository
    {
        List<Aluno> ObterAlunos();
        Aluno ObterAlunoPorRa(string ra);
        void AdicionarAluno(Aluno novoAluno);
        bool AtualizarAluno(Aluno alunoAtualizado);
        bool RemoverAluno(string ra);
    }
}
