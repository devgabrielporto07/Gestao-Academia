using System.Globalization;

namespace Gestao_Academia.Models;

// Um pagamento (igual a uma posição do vetor "pagamentos" do Daniel).
public record PagamentoItem(int Id, int AlunoId, int PlanoId, double Valor, int Forma, bool Pago)
{
    private static readonly CultureInfo Brasil = new("pt-BR");

    // Nomes preenchidos pela tela (o C guarda só os ids)
    public string AlunoNome { get; init; } = "";
    public string PlanoNome { get; init; } = "";

    // Textos prontos para a tabela (igual ao listar_pagamentos do Daniel)
    public string ValorTexto => Valor.ToString("C", Brasil);
    public string FormaTexto => Forma switch
    {
        1 => "Dinheiro",
        2 => "Pix",
        _ => "Cartão"
    };
    public string SituacaoTexto => Pago ? "Pago" : "Pendente";
}