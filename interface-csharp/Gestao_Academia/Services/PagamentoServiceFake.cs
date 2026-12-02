using System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

// Dados de mentira: usados pelo preview do editor (e para testar sem o C).
public class PagamentoServiceFake : IPagamentoService
{
    private readonly List<PagamentoItem> _pagamentos = new()
    {
        new(1, 1, 2, 270.00, 2, true),
        new(2, 2, 1, 100.00, 1, false),
    };

    public int Registrar(int alunoId, int planoId, int forma, bool pago)
    {
        double[] valores = { 0, 100.00, 270.00, 510.00, 960.00 };

        if (alunoId <= 0)
            return Codigos.ERRO_NAO_ACHOU;
        if (planoId < 1 || planoId > 4 || forma < 1 || forma > 3)
            return Codigos.ERRO_INVALIDO;

        int id = _pagamentos.Count + 1;
        _pagamentos.Add(new PagamentoItem(id, alunoId, planoId, valores[planoId], forma, pago));
        return id;
    }

    public List<PagamentoItem> Listar() => new List<PagamentoItem>(_pagamentos);
}