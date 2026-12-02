namespace Gestao_Academia.Models;

public record AlunoPlanoItem(int Id, string Nome, bool TemPlano)
{
    public string StatusTexto => TemPlano ? "Com plano" : "Sem plano";
}