using  System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

public class FrequenciaServiceFake : IFrequenciaService
{
    private readonly List<FrequenciaItem> _entradas = new()
    {
        new(1, 20, 11, 2026, 7, 15),
        new(1, 21, 11, 2026, 18, 30),
    };

    public int Registrar(int alunoId, int dia, int mes, int ano, int hora, int minuto)
    {
        if(alunoId <= 0 || dia < 1 || dia > 31 || mes < 1 || mes > 12 || hora < 0 || hora > 23 || minuto < 0 || minuto > 59 )
             return Codigos.ERRO_INVALIDO;

        foreach ( var e in  _entradas)
              if  (e.Aluno == alunoId && e.Dia == dia && e.Mes == mes && e.Ano == ano)
              return Codigos.ERRO_DUPLICADO;

        _entradas.Add(new FrequenciaItem(alunoId, dia, mes, ano, hora, minuto));
            return Codigos.OK;
    }
        public List<FrequenciaItem> ListarDoAluno(int alunoId)
    {
        return _entradas.FindAll(e => e.Aluno == alunoId);
    }

    public int ContarNoMes(int alunoId, int mes, int ano)
    {
        return _entradas.FindAll(e => e.Aluno == alunoId && e.Mes == mes && e.Ano == ano).Count;
    }
}