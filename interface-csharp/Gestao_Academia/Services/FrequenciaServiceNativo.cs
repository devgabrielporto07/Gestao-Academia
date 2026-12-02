using System.Collections.Generic;
using Gestao_Academia.Models;
using Gestao_Academia.Native;

namespace Gestao_Academia.Services;

// Usa o código C do Kaynan (frequencia.c).
public class FrequenciaServiceNativo : IFrequenciaService
{
    public int Registrar(int alunoId, int dia, int mes, int ano, int hora, int minuto)
    {
        return AcademiaNative.frequencia_registrar(alunoId, dia, mes, ano, hora, minuto);
    }

    // Igual ao listar_entradas do Kaynan, mas em vez de printf monta uma lista
    public List<FrequenciaItem> ListarDoAluno(int alunoId)
    {
        var lista = new List<FrequenciaItem>();
        int total = AcademiaNative.frequencia_total();

        for (int posicao = 0; posicao < total; posicao++)
        {
            if (AcademiaNative.frequencia_id_aluno(posicao) != alunoId)
                continue;   // entrada de outro aluno: pula

            lista.Add(new FrequenciaItem(
                alunoId,
                AcademiaNative.frequencia_dia(posicao),
                AcademiaNative.frequencia_mes(posicao),
                AcademiaNative.frequencia_ano(posicao),
                AcademiaNative.frequencia_hora(posicao),
                AcademiaNative.frequencia_minuto(posicao)));
        }

        return lista;
    }

    public int ContarNoMes(int alunoId, int mes, int ano)
    {
        return AcademiaNative.frequencia_contar_no_mes(alunoId, mes, ano);
    }
}