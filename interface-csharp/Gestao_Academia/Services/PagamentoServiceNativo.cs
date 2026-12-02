using System.Collections.Generic;
using Gestao_Academia.Models;
using Gestao_Academia.Native;

namespace Gestao_Academia.Services;

// Usa o código C do Daniel (pagamentos.c).
public class PagamentoServiceNativo : IPagamentoService
{
    public int Registrar(int alunoId, int planoId, int forma, bool pago)
    {
        // o C usa 1 = pago e 0 = pendente
        return AcademiaNative.pagamento_registrar(alunoId, planoId, forma, pago ? 1 : 0);
    }

    // Igual ao listar_pagamentos do Daniel, mas em vez de printf monta uma lista
    public List<PagamentoItem> Listar()
    {
        var lista = new List<PagamentoItem>();
        int total = AcademiaNative.pagamento_total();

        for (int id = 1; id <= total; id++)
        {
            lista.Add(new PagamentoItem(
                id,
                AcademiaNative.pagamento_id_aluno(id),
                AcademiaNative.pagamento_id_plano(id),
                AcademiaNative.pagamento_valor(id),
                AcademiaNative.pagamento_forma(id),
                AcademiaNative.pagamento_pago(id) == 1));
        }

        return lista;
    }
}