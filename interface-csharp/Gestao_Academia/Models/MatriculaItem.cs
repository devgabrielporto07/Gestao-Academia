using System;
using System.Globalization;

namespace Gestao_Academia.Models;

// Uma matrícula (igual a uma posição do vetor "matriculas" da Sara).
// As datas ficam como texto "AAAA-MM-DD", do mesmo jeito que o C guarda.
public record MatriculaItem(int Id, int AlunoId, int PlanoId, string DataInicio, string DataFim, bool Ativa)
{
    // Nomes preenchidos pela tela (o C guarda só os ids)
    public string AlunoNome { get; init; } = "";
    public string PlanoNome { get; init; } = "";

    // Textos prontos para a tabela: "2026-11-13" vira "13/11/2026"
    public string InicioTexto => FormatarData(DataInicio);
    public string FimTexto => FormatarData(DataFim);
    public string StatusTexto => Ativa ? "Ativa" : "Cancelada";

    private static string FormatarData(string data)
    {
        if (DateTime.TryParseExact(data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return d.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        return data;
    }
}