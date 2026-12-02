using System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

// O "contrato" dos pagamentos (as mesmas opções do menu do Daniel).
public interface IPagamentoService
{
    // 1 - Registrar pagamento: id do pagamento novo, ou um código de erro (negativo)
    int Registrar(int alunoId, int planoId, int forma, bool pago);

    // 2 - Listar pagamentos
    List<PagamentoItem> Listar();
}