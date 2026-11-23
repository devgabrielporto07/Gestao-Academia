using System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

public class AlunoServiceFake : IAlunoService
{
    private readonly  List<AlunoItem> _alunos = new()
    {
      new(1, "João Pereira",  "111.222.313-31", "(83) 9913-2314", "-",   "Sem Plano"),
      new(2, "Ana Lima",      "443.441.133-20","(83) 9242-5636", "-",   "Sem Plano"),
      new(3, "Carlos lima",   "313.459.531-01", "(83) 9842-5632", "-",  "Sem Plano"),
    };

    private int _proximoId = 4;

    public List<AlunoItem> Listar()
    {
        return new List<AlunoItem>(_alunos);
    }

    public int Cadastrar(string nome, string cpf, string telefone)
    {
        if(string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(cpf))
        return Codigos.ERRO_INVALIDO;
        {
            foreach (var aluno in _alunos)
            {
                if(aluno.Cpf == cpf.Trim())
                        return Codigos.ERRO_DUPLICADO;
            }

            var novo = new AlunoItem(_proximoId, nome.Trim(), cpf.Trim(), telefone.Trim(),
                                 "-", "Sem matrícula");
        _alunos.Add(novo);
        _proximoId++;
        return novo.Id;
        }
    }

    public int Editar(int id, string nome, string cpf, string Telefone)
    {
        if(string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(cpf))
           return Codigos.ERRO_INVALIDO;

        int posicao = _alunos.FindIndex(a => a.Id == id);
        if (posicao < 0)
            return Codigos.ERRO_NAO_ACHOU;

        foreach(var aluno in _alunos)
             if (aluno.Id != id  && aluno.Cpf == cpf.Trim())
                 return Codigos.ERRO_DUPLICADO;

        _alunos[posicao] = _alunos[posicao] with {Nome = nome.Trim(), Cpf = cpf.Trim(), Telefone = Telefone.Trim() };
           return Codigos.OK;
    }

    public int Remover(int id)
    {
        int removidos = _alunos.RemoveAll(aluno => aluno.Id == id);
        return removidos > 0 ? Codigos.OK : Codigos.ERRO_NAO_ACHOU;
    }
}