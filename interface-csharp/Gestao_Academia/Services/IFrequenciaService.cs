using System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

// O "contrato" da frequência (as mesmas 3 opções do menu do Kaynan).
public interface IFrequenciaService
{
    // 1 - Registrar entrada: Codigos.OK ou um código de erro
    int Registrar(int alunoId, int dia, int mes, int ano, int hora, int minuto);

    // 2 - Ver entradas de um aluno
    List<FrequenciaItem> ListarDoAluno(int alunoId);

    // 3 - Quantas vezes o aluno veio no mês (ou um código de erro)
    int ContarNoMes(int alunoId, int mes, int ano);
}