using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gestao_Academia.Models;
using Gestao_Academia.Services;

namespace Gestao_Academia.ViewModels;

// Mesma lógica do menu da Sara:
// 1 Nova matrícula | 2 Listar matrículas | 3 Ver matrícula de um aluno | 4 Cancelar matrícula
public partial class MatriculasViewModel : ViewModelBase
{
    private readonly IMatriculaService _service;
    private readonly IAlunoService _alunoService;
    private readonly IPlanoService _planoService;

    // ----- 1 - Nova matrícula -----
    public ObservableCollection<AlunoMatriculaItem> Alunos { get; } = new();
    public ObservableCollection<PlanoItem> Planos { get; } = new();

    [ObservableProperty] public partial AlunoMatriculaItem? AlunoSelecionado { get; set; }
    [ObservableProperty] public partial PlanoItem? PlanoSelecionado { get; set; }
    [ObservableProperty] public partial DateTime? Data { get; set; } = DateTime.Today;
    [ObservableProperty] public partial string Mensagem { get; set; } = "";

    // ----- 2, 3 e 4 - Listar, ver as de um aluno e cancelar -----
    public ObservableCollection<MatriculaItem> Matriculas { get; } = new();
    [ObservableProperty] public partial MatriculaItem? MatriculaSelecionada { get; set; }
    [ObservableProperty] public partial string Filtro { get; set; } = "";
    [ObservableProperty] public partial bool ListaVazia { get; set; } = true;
    [ObservableProperty] public partial string TextoListaVazia { get; set; } = "Nenhuma matricula cadastrada.";

    public MatriculasViewModel(IMatriculaService service, IAlunoService alunoService, IPlanoService planoService)
    {
        _service = service;
        _alunoService = alunoService;
        _planoService = planoService;

        try
        {
            foreach (var plano in _planoService.Listar())
                Planos.Add(plano);
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        CarregarAlunos();
        Carregar();
    }

    // Construtor usado só pelo preview do editor
    public MatriculasViewModel()
        : this(new MatriculaServiceFake(), new AlunoServiceFake(), new PlanoServiceFake()) { }

    // 3 - Ver matrícula de um aluno: filtra a lista sozinho quando o texto muda
    partial void OnFiltroChanged(string value)
    {
        Carregar();
    }

    // 1 - Nova matrícula
    [RelayCommand]
    private void Matricular()
    {
        if (AlunoSelecionado is null)
        {
            Mensagem = "Selecione um aluno.";
            return;
        }
        if (PlanoSelecionado is null)
        {
            Mensagem = "Selecione um plano.";
            return;
        }
        if (Data is null)
        {
            Mensagem = "Informe a data de inicio.";
            return;
        }

        try
        {
            int resultado = _service.Criar(AlunoSelecionado.Id, PlanoSelecionado.Id, Data.Value);

            if (resultado > 0)
            {
                // a data de término é calculada pelo C: busca a matrícula nova para mostrar
                var criada = _service.Listar().FirstOrDefault(m => m.Id == resultado);
                string fim = criada is null ? "" : criada.FimTexto;
                Mensagem = $"Matricula #{resultado} criada! Termino: {fim}";
            }
            else
            {
                // as mesmas mensagens do menu da Sara
                Mensagem = resultado switch
                {
                    Codigos.ERRO_LIMITE => "Limite de matriculas atingido.",
                    Codigos.ERRO_NAO_ACHOU => "Aluno nao encontrado ou inativo.",
                    Codigos.ERRO_INVALIDO => "Plano invalido.",
                    Codigos.ERRO_DATA => "Data invalida. Use o formato AAAA-MM-DD.",
                    Codigos.ERRO_DUPLICADO => "Este aluno ja possui uma matricula ativa.",
                    _ => $"Erro desconhecido ({resultado})."
                };
            }
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        CarregarAlunos();
        Carregar();
    }

    // 4 - Cancelar matrícula
    [RelayCommand]
    private void Cancelar()
    {
        if (MatriculaSelecionada is null)
        {
            Mensagem = "Selecione uma matricula na tabela.";
            return;
        }

        int id = MatriculaSelecionada.Id;

        try
        {
            int resultado = _service.Cancelar(id);

            // as mesmas mensagens do menu da Sara
            Mensagem = resultado switch
            {
                Codigos.OK => $"Matricula #{id} cancelada.",
                Codigos.ERRO_INVALIDO => "Essa matricula ja esta cancelada.",
                _ => "Matricula nao encontrada."
            };
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        CarregarAlunos();
        Carregar();
    }

    // Monta a lista de alunos com "Matrícula ativa" (verde) ou "Sem matrícula" (vermelho)
    private void CarregarAlunos()
    {
        int? idEscolhido = AlunoSelecionado?.Id;   // guarda o aluno escolhido para não perdê-lo
        Alunos.Clear();

        try
        {
            foreach (var aluno in _alunoService.Listar())
                Alunos.Add(new AlunoMatriculaItem(aluno.Id, aluno.Nome, _service.AtivaDoAluno(aluno.Id) != -1));
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        // escolhe o mesmo aluno de novo (agora com o status atualizado)
        AlunoSelecionado = Alunos.FirstOrDefault(a => a.Id == idEscolhido);
    }

    // 2 - Listar matrículas (com os nomes do aluno e do plano no lugar dos ids)
    private void Carregar()
    {
        Matriculas.Clear();

        try
        {
            string busca = Filtro.Trim();
            int total = 0;

            foreach (var m in _service.Listar())
            {
                total++;

                var aluno = Alunos.FirstOrDefault(a => a.Id == m.AlunoId);
                var plano = Planos.FirstOrDefault(p => p.Id == m.PlanoId);
                string nomeAluno = aluno is null ? $"Aluno #{m.AlunoId}" : aluno.Nome;
                string nomePlano = plano is null ? $"Plano #{m.PlanoId}" : plano.Nome;

                // 3 - Ver matrícula de um aluno: busca pelo id do aluno ou pelo nome
                bool combina = busca == ""
                    || (int.TryParse(busca, out int idBusca) && m.AlunoId == idBusca)
                    || nomeAluno.Contains(busca, StringComparison.OrdinalIgnoreCase);

                if (combina)
                    Matriculas.Add(m with { AlunoNome = nomeAluno, PlanoNome = nomePlano });
            }

            TextoListaVazia = total == 0
                ? "Nenhuma matricula cadastrada."
                : "Nenhuma matricula encontrada para este aluno.";
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        ListaVazia = Matriculas.Count == 0;
    }
}