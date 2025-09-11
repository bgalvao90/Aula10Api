using Atividade3.Models;

namespace Atividade4.Services
{
    public interface IAlunoService
    {
        List<Aluno> BuscarAlunos();
        Aluno BuscarAlunoPorRa(string ra);
        void AdicionarAluno(Aluno novoAluno);
        bool EditarAluno(string ra, Aluno alunoAtualizado);
        bool RemoverAluno(string ra);
    }
}
