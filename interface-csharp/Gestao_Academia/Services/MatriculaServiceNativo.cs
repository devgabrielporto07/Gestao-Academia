using System;
using System.Collections.Generic;
using System.Globalization;
using Gestao_Academia.Models;
using Gestao_Academia.Native;

namespace Gestao_Academia.Services;

// Usa o código C da Sara (matriculas.c).
public class MatriculaServiceNativo : IMatriculaService
{
    public int Criar(int alunoId, int planoId, DateTime inicio)
    {
        // o C espera a data como texto "AAAA-MM-DD"
        string data = inicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return AcademiaNative.matricula_criar(alunoId, planoId, data);
    }

    // Igual ao listar_matriculas da Sara, mas em vez de printf monta uma lista
    public List<MatriculaItem> Listar()
    {
        var lista = new List<MatriculaItem>();
        int total = AcademiaNative.matricula_total();

        for (int posicao = 0; posicao < total; posicao++)
        {
            lista.Add(new MatriculaItem(
                AcademiaNative.matricula_id(posicao),
                AcademiaNative.matricula_aluno_id(posicao),
                AcademiaNative.matricula_plano_id(posicao),
                AcademiaNative.Texto(AcademiaNative.matricula_data_inicio(posicao)),
                AcademiaNative.Texto(AcademiaNative.matricula_data_fim(posicao)),
                AcademiaNative.matricula_ativa(posicao) == 1));
        }

        return lista;
    }

    public int Cancelar(int matriculaId)
    {
        return AcademiaNative.matricula_cancelar(matriculaId);
    }

    public int AtivaDoAluno(int alunoId)
    {
        return AcademiaNative.matricula_ativa_aluno(alunoId);
    }
}