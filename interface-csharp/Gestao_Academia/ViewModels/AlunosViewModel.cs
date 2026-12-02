using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gestao_Academia.Models;
using Gestao_Academia.Services;

namespace Gestao_Academia.ViewModels;

// Mesma lógica do menu do Alfredo:
// 1 Cadastrar | 2 Listar | 3 Buscar (ID ou CPF) | 4 Editar | 5 Remover
public partial class AlunosViewModel : ViewModelBase
{
    private readonly IAlunoService _service;
    private readonly PlanoAlunoService _planosDosAlunos;

    // ----- Formulário -----
    [ObservableProperty] public partial string Nome { get; set; } = "";
    [ObservableProperty] public partial string Cpf { get; set; } = "";
    [ObservableProperty] public partial string Telefone { get; set; } = "";

    // 0 = cadastrando um aluno novo | outro número = id do aluno sendo editado
    [ObservableProperty] public partial int IdEmEdicao { get; set; }
    [ObservableProperty] public partial string TituloFormulario { get; set; } = "Novo cadastro";
    [ObservableProperty] public partial string TextoBotaoSalvar { get; set; } = "Cadastrar aluno";

    // ----- Lista, busca e mensagens -----
    [ObservableProperty] public partial string Pesquisa { get; set; } = "";
    [ObservableProperty] public partial string Mensagem { get; set; } = "";
    [ObservableProperty] public partial bool ListaVazia { get; set; }
    [ObservableProperty] public partial AlunoItem? AlunoSelecionado { get; set; }

    public ObservableCollection<AlunoItem> Alunos { get; } = new();

    public AlunosViewModel(IAlunoService service, PlanoAlunoService planosDosAlunos)
    {
        _service = service;
        _planosDosAlunos = planosDosAlunos;
        Carregar();
    }

    // Construtor usado só pelo preview do editor
    public AlunosViewModel() : this(new AlunoServiceFake(), new PlanoAlunoService()) { }

    // 1 - Cadastrar  (ou salvar a edição, se estiver editando)
    [RelayCommand]
    private void Salvar()
    {
        // nome e CPF são obrigatórios (mesma regra do C do Alfredo)
        if (string.IsNullOrWhiteSpace(Nome) || string.IsNullOrWhiteSpace(Cpf))
        {
            Mensagem = TraduzirErro(Codigos.ERRO_INVALIDO);
            return;
        }

        // validação do formato
        if (!Formatador.CpfValido(Cpf))
        {
            Mensagem = "CPF invalido. Digite os 11 numeros (000.000.000-00).";
            return;
        }
        if (Telefone.Trim() != "" && !Formatador.TelefoneValido(Telefone))
        {
            Mensagem = "Telefone invalido. Digite o DDD e o numero, ex.: (83) 99999-0000.";
            return;
        }

        // sempre manda para o C no mesmo padrão (assim "11122233344" e "111.222.333-44"
        // contam como o mesmo CPF na conferência de CPF repetido do Alfredo)
        string cpf = Formatador.FormatarCpf(Cpf);
        string telefone = Formatador.FormatarTelefone(Telefone);

        if (IdEmEdicao == 0)
        {
            int resultado = _service.Cadastrar(Nome, cpf, telefone);
            if (resultado > 0)
            {
                Mensagem = $"Aluno cadastrado com sucesso! ID gerado: {resultado}";
                Limpar();
                Carregar();
            }
            else
            {
                Mensagem = TraduzirErro(resultado);
            }
        }
        else
        {
            int resultado = _service.Editar(IdEmEdicao, Nome, cpf, telefone);
            if (resultado == Codigos.OK)
            {
                Mensagem = "Dados do aluno atualizados com sucesso!";
                Limpar();
                Carregar();
            }
            else
            {
                Mensagem = TraduzirErro(resultado);
            }
        }
    }


    // 4 - Editar: leva o aluno selecionado para o formulário
    [RelayCommand]
    private void Editar()
    {
        if (AlunoSelecionado is null)
        {
            Mensagem = "Selecione um aluno na tabela para editar.";
            return;
        }

        IdEmEdicao = AlunoSelecionado.Id;
        Nome = AlunoSelecionado.Nome;
        Cpf = AlunoSelecionado.Cpf;
        Telefone = AlunoSelecionado.Telefone;
        TituloFormulario = $"Editando aluno (ID {IdEmEdicao})";
        TextoBotaoSalvar = "Salvar alterações";
        Mensagem = "";
    }

    // Limpa o formulário e volta para "Novo cadastro"
    [RelayCommand]
    private void Limpar()
    {
        Nome = "";
        Cpf = "";
        Telefone = "";
        IdEmEdicao = 0;
        TituloFormulario = "Novo cadastro";
        TextoBotaoSalvar = "Cadastrar aluno";
    }

    // 5 - Remover
    [RelayCommand]
    private void Remover()
    {
        if (AlunoSelecionado is null)
        {
            Mensagem = "Selecione um aluno na tabela para remover.";
            return;
        }

        int resultado = _service.Remover(AlunoSelecionado.Id);
        Mensagem = resultado == Codigos.OK ? "Aluno removido com sucesso!" : TraduzirErro(resultado);
        Limpar();
        Carregar();
    }

    // 3 - Buscar: roda sozinho toda vez que o texto da busca muda
    partial void OnPesquisaChanged(string value)
    {
        Carregar();
    }

    // 2 - Listar: busca os alunos no C e preenche a tabela
    private void Carregar()
    {
        Alunos.Clear();

        try
        {
            foreach (var aluno in _service.Listar())
            {
                if (!CombinaComBusca(aluno))
                    continue;

                // plano e situação vêm da tela de Planos
                var planos = _planosDosAlunos.PlanosDoAluno(aluno.Id);
                string plano = planos.Count == 0 ? "-" : string.Join(", ", planos.Select(p => p.Nome));
                string situacao = planos.Count == 0 ? "Sem plano" : "Com plano";

                Alunos.Add(aluno with { Plano = plano, Situacao = situacao });
            }
        }
        catch (Exception erro)
        {
            // Se o C falhar, mostra o erro em vez de fechar o programa
            Mensagem = "Erro ao ler os alunos do C: " + erro.Message;
        }

        ListaVazia = Alunos.Count == 0;
    }

    // Busca por ID ou CPF (como no menu do Alfredo) e também por nome
    private bool CombinaComBusca(AlunoItem aluno)
    {
        string busca = Pesquisa.Trim();
        if (busca == "")
            return true;

        if (int.TryParse(busca, out int id) && aluno.Id == id)
            return true;
            
        // CPF digitado sem pontos e traço também acha o aluno
        string digitos = Formatador.SomenteDigitos(busca);
        if (digitos.Length >= 3 && Formatador.SomenteDigitos(aluno.Cpf).Contains(digitos))
            return true;

        return aluno.Cpf.Contains(busca)
            || aluno.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase);
    }

    // Os mesmos códigos de erro do C do Alfredo
    private static string TraduzirErro(int codigo)
    {
        return codigo switch
        {
            Codigos.ERRO_INVALIDO  => "Erro: nome e CPF não podem ficar vazios.",
            Codigos.ERRO_NAO_ACHOU => "Aluno não encontrado!",
            Codigos.ERRO_DUPLICADO => "Erro: CPF já cadastrado em outro aluno.",
            Codigos.ERRO_LIMITE    => "Erro: limite de alunos atingido.",
            _                      => $"Erro desconhecido ({codigo})."
        };
    }
}