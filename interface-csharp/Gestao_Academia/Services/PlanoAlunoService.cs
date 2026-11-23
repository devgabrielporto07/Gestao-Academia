using System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

public class PlanoAlunoService
{
    private readonly Dictionary<int, List<PlanoItem>> _planosPorAluno = new();

    public List<PlanoItem> PlanosDoAluno(int alunoId)
    {
       if(_planosPorAluno.ContainsKey(alunoId))
           return new List<PlanoItem>(_planosPorAluno[alunoId]);

        return new List<PlanoItem>(); 
    } 

    public bool TemPlano(int alunoId)
    {
        return PlanosDoAluno(alunoId).Count > 0;
    }

    public int Adicionar(int alunoId, PlanoItem plano)
    {
        if(!_planosPorAluno.ContainsKey(alunoId))
          _planosPorAluno[alunoId]  = new List<PlanoItem>();

        foreach(var p in _planosPorAluno[alunoId])
        {
            if(p.Id == plano.Id)
               return Codigos.ERRO_DUPLICADO;
        }

        _planosPorAluno[alunoId].Add(plano);
        return Codigos.OK;
    }
}