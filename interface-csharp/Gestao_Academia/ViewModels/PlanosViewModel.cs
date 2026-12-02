using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gestao_Academia.Models;
using Gestao_Academia.Services;

namespace Gestao_Academia.ViewModels;

// Tela de Planos:
// - esquerda: alunos (verde = com plano, vermelho = sem plano)
// - direita: planos do Porto + os planos do aluno clicado
public partial class PlanosViewModel : ViewModelBase
{
    private readonly IPlanoService _planoService;
    private readonly IAlunoService _alunoService;
    private readonly PlanoAlunoService _planosDosAlunos;

    public ObservableCollection<AlunoPlanoItem> Alunos { get; } = new();
    public ObservableCollection<PlanoItem> Planos { get; } = new();
    public ObservableCollection<PlanoItem> PlanosDoAluno { get; } = new();

    [ObservableProperty] public partial AlunoPlanoItem? AlunoSelecionado { get; set; }
    [ObservableProperty] public partial PlanoItem? PlanoSelecionado { get; set; }
    [ObservableProperty] public partial string Mensagem { get; set; } = "";
    [ObservableProperty] public partial string TituloDoAluno { get; set; } = "Clique em um aluno da lista";
    [ObservableProperty] public partial string AvisoDoAluno { get; set; } = "";

    public PlanosViewModel(IPlanoService planoService, IAlunoService alunoService, PlanoAlunoService planosDosAlunos)
    {
        _planoService = planoService;
        _alunoService = alunoService;
        _planosDosAlunos = planosDosAlunos;

        try
        {
            foreach (var plano in _planoService.Listar())
                Planos.Add(plano);
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao ler os planos do C: " + erro.Message;
        }

        CarregarAlunos();
    }

    // Construtor usado só pelo preview do editor
    public PlanosViewModel() : this(new PlanoServiceFake(), new AlunoServiceFake(), new PlanoAlunoService()) { }

    // Roda sozinho quando você clica em um aluno da lista
    partial void OnAlunoSelecionadoChanged(AlunoPlanoItem? value)
    {
        MostrarPlanosDoAluno();
    }

    // Botão "Escolher plano para o aluno"
    [RelayCommand]
    private void Escolher()
    {
        if (AlunoSelecionado is null)
        {
            Mensagem = "Escolha Invalida: clique em um aluno na lista.";
            return;
        }
        if (PlanoSelecionado is null)
        {
            Mensagem = "Escolha Invalida: selecione um plano na tabela.";
            return;
        }

        string nomeAluno = AlunoSelecionado.Nome;
        string nomePlano = PlanoSelecionado.Nome;
        int idAluno = AlunoSelecionado.Id;

        int resultado = _planosDosAlunos.Adicionar(idAluno, PlanoSelecionado);
        if (resultado == Codigos.ERRO_DUPLICADO)
        {
            Mensagem = $"{nomeAluno} já possui o plano {nomePlano}.";
            return;
        }

        Mensagem = $"Plano {nomePlano} cadastrado com SUCESSO para {nomeAluno}!!";

        // recarrega a lista (a caixa do aluno fica verde) e seleciona ele de novo
        CarregarAlunos();
        AlunoSelecionado = Alunos.FirstOrDefault(a => a.Id == idAluno);
    }

    // Monta a lista de alunos com a cor de cada um
    private void CarregarAlunos()
    {
        Alunos.Clear();

        try
        {
            foreach (var aluno in _alunoService.Listar())
            {
                bool temPlano = _planosDosAlunos.TemPlano(aluno.Id);
                Alunos.Add(new AlunoPlanoItem(aluno.Id, aluno.Nome, temPlano));
            }
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao ler os alunos do C: " + erro.Message;
        }
    }

    // Mostra os planos do aluno clicado
    private void MostrarPlanosDoAluno()
    {
        PlanosDoAluno.Clear();

        if (AlunoSelecionado is null)
        {
            TituloDoAluno = "Clique em um aluno da lista";
            AvisoDoAluno = "";
            return;
        }

        TituloDoAluno = $"Planos de {AlunoSelecionado.Nome}";

        foreach (var plano in _planosDosAlunos.PlanosDoAluno(AlunoSelecionado.Id))
            PlanosDoAluno.Add(plano);

        AvisoDoAluno = PlanosDoAluno.Count == 0
            ? "Este aluno ainda não possui plano. Selecione um plano na tabela e clique em Escolher."
            : "";
    }
}