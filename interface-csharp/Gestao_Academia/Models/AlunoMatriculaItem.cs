namespace Gestao_Academia.Models;

// Um aluno na lista de escolha da tela de Matrículas.
// TemMatricula = true  -> "Matrícula ativa" (verde)
// TemMatricula = false -> "Sem matrícula"  (vermelho)
public record AlunoMatriculaItem(int Id, string Nome, bool TemMatricula)
{
    public string StatusTexto => TemMatricula ? "Matrícula ativa" : "Sem matrícula";
}