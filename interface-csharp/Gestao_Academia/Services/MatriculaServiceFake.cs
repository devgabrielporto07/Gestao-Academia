using System;
using System.Collections.Generic;
using System.Globalization;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

// Dados de mentira: usados pelo preview do editor (e para testar sem o C).
public class MatriculaServiceFake : IMatriculaService
{
    private readonly List<MatriculaItem> _matriculas = new()
    {
        new(1, 1, 2, "2026-11-13", "2027-02-13", true),
        new(2, 2, 4, "2026-01-31", "2027-01-31", false),
    };

    public int Criar(int alunoId, int planoId, DateTime inicio)
    {
        if (alunoId <= 0)
            return Codigos.ERRO_NAO_ACHOU;
        if (planoId < 1 || planoId > 4)
            return Codigos.ERRO_INVALIDO;
        if (AtivaDoAluno(alunoId) != -1)
            return Codigos.ERRO_DUPLICADO;

        int[] meses = { 0, 1, 3, 6, 12 };
        int id = _matriculas.Count + 1;
        string fim = inicio.AddMonths(meses[planoId]).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        _matriculas.Add(new MatriculaItem(id, alunoId, planoId, inicio.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), fim, true));
        return id;
    }

    public List<MatriculaItem> Listar() => new List<MatriculaItem>(_matriculas);

    public int Cancelar(int matriculaId)
    {
        int posicao = _matriculas.FindIndex(m => m.Id == matriculaId);
        if (posicao < 0)
            return Codigos.ERRO_NAO_ACHOU;
        if (!_matriculas[posicao].Ativa)
            return Codigos.ERRO_INVALIDO;

        _matriculas[posicao] = _matriculas[posicao] with { Ativa = false };
        return Codigos.OK;
    }

    public int AtivaDoAluno(int alunoId)
    {
        foreach (var m in _matriculas)
            if (m.AlunoId == alunoId && m.Ativa)
                return m.Id;

        return -1;
    }
}