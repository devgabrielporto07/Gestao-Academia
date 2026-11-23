using System.Collections.Generic;
using Gestao_Academia.Models;
using Gestao_Academia.Native;

namespace Gestao_Academia.Services;

public class AlunoSericeNativo : IAlunoService
{
    public List<AlunoItem> Listar()
    {
        var lista = new List<AlunoItem>();
        int total = AcademiaNative.aluno_total();

        for (int id = 1; id <=  total; id++)
        {
            if(AcademiaNative.aluno_existe_e_ativo(id) == 0)
              continue;

            string nome = AcademiaNative.Texto(AcademiaNative.aluno_nome(id)).Trim();
            string cpf = AcademiaNative.Texto(AcademiaNative.aluno_cpf(id)).Trim();
            string telefone = AcademiaNative.Texto(AcademiaNative.aluno_telefone(id)).Trim();

            lista.Add(new AlunoItem(id, nome, cpf, telefone, "-", "Sem plano"));
        }

        return lista;
    }

    public int Cadastrar(string nome, string cpf , string telefone)
    {
        return AcademiaNative.aluno_cadastrar(nome.Trim(), cpf.Trim(), telefone.Trim());
    }

    public int Editar(int id, string nome, string cpf, string telefone)
    {
         return AcademiaNative.aluno_editar(id, nome.Trim(), cpf.Trim(), telefone.Trim());
    }
    
    public int Remover(int id)
    {
        return AcademiaNative.aluno_remover(id);
    }
}