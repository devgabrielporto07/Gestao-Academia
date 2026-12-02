using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gestao_Academia.Models;
using Gestao_Academia.Services;

namespace Gestao_Academia.ViewModels;

// Mesma lógica do menu do Daniel:
// 1 Registrar pagamento | 2 Listar pagamentos
public partial class PagamentosViewModel : ViewModelBase
{
    private static readonly CultureInfo Brasil = new("pt-BR");

    private readonly IPagamentoService _service;
    private readonly IAlunoService _alunoService;
    private readonly IPlanoService _planoService;
    private readonly PlanoAlunoService _planosDosAlunos;

    // ----- 1 - Registrar pagamento -----
    public ObservableCollection<AlunoPlanoItem> Alunos { get; } = new();
    public ObservableCollection<PlanoItem> Planos { get; } = new();
    public string[] Formas { get; } = { "Dinheiro", "Pix", "Cartão" };   // 1, 2 e 3 no C

    [ObservableProperty] public partial AlunoPlanoItem? AlunoSelecionado { get; set; }
    [ObservableProperty] public partial PlanoItem? PlanoSelecionado { get; set; }
    [ObservableProperty] public partial int FormaIndice { get; set; } = 1;        // 0 = Dinheiro, 1 = Pix, 2 = Cartão
    [ObservableProperty] public partial bool JaFoiPago { get; set; } = true;
    [ObservableProperty] public partial string Mensagem { get; set; } = "";

    // ----- 2 - Listar pagamentos -----
    public ObservableCollection<PagamentoItem> Pagamentos { get; } = new();
    [ObservableProperty] public partial bool ListaVazia { get; set; } = true;

    // ----- Resumo (os 3 quadros de cima) -----
    [ObservableProperty] public partial string TotalRecebido { get; set; } = "R$ 0,00";
    [ObservableProperty] public partial string TotalPendente { get; set; } = "R$ 0,00";
    [ObservableProperty] public partial string QuantidadePagamentos { get; set; } = "0";

    public PagamentosViewModel(IPagamentoService service, IAlunoService alunoService,
                               IPlanoService planoService, PlanoAlunoService planosDosAlunos)
    {
        _service = service;
        _alunoService = alunoService;
        _planoService = planoService;
        _planosDosAlunos = planosDosAlunos;

        try
        {
            foreach (var aluno in _alunoService.Listar())
                Alunos.Add(new AlunoPlanoItem(aluno.Id, aluno.Nome, _planosDosAlunos.TemPlano(aluno.Id)));

            foreach (var plano in _planoService.Listar())
                Planos.Add(plano);
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        Carregar();
    }

    // Construtor usado só pelo preview do editor
    public PagamentosViewModel()
        : this(new PagamentoServiceFake(), new AlunoServiceFake(), new PlanoServiceFake(), new PlanoAlunoService()) { }

    // Quando escolhe um aluno que já tem plano (tela de Planos), o plano dele já vem marcado
    partial void OnAlunoSelecionadoChanged(AlunoPlanoItem? value)
    {
        Mensagem = "";
        if (value is null)
            return;

        var planosDoAluno = _planosDosAlunos.PlanosDoAluno(value.Id);
        if (planosDoAluno.Count > 0)
            PlanoSelecionado = Planos.FirstOrDefault(p => p.Id == planosDoAluno[0].Id);
    }

    // 1 - Registrar pagamento
    [RelayCommand]
    private void Registrar()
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

        try
        {
            int forma = FormaIndice + 1;   // a lista começa em 0, o C começa em 1
            int resultado = _service.Registrar(AlunoSelecionado.Id, PlanoSelecionado.Id, forma, JaFoiPago);

            // as mesmas mensagens do menu do Daniel
            Mensagem = resultado switch
            {
                > 0                    => $"Pagamento registrado! Valor: {PlanoSelecionado.ValorTexto}",
                Codigos.ERRO_NAO_ACHOU => "Erro: aluno nao encontrado",
                Codigos.ERRO_LIMITE    => "Erro: limite de pagamentos atingido",
                _                      => "Erro: plano invalido"
            };
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        Carregar();
    }

    // 2 - Listar pagamentos (com os nomes do aluno e do plano no lugar dos ids)
    private void Carregar()
    {
        Pagamentos.Clear();

        try
        {
            // nome de cada aluno e de cada plano, procurado pelo id
            var nomesAlunos = new Dictionary<int, string>();
            foreach (var aluno in Alunos)
                nomesAlunos[aluno.Id] = aluno.Nome;

            var nomesPlanos = new Dictionary<int, string>();
            foreach (var plano in Planos)
                nomesPlanos[plano.Id] = plano.Nome;

            double recebido = 0, pendente = 0;

            foreach (var p in _service.Listar())
            {
                string aluno = nomesAlunos.ContainsKey(p.AlunoId) ? nomesAlunos[p.AlunoId] : $"Aluno #{p.AlunoId}";
                string plano = nomesPlanos.ContainsKey(p.PlanoId) ? nomesPlanos[p.PlanoId] : $"Plano #{p.PlanoId}";

                Pagamentos.Add(p with { AlunoNome = aluno, PlanoNome = plano });

                if (p.Pago) recebido += p.Valor;
                else pendente += p.Valor;
            }

            TotalRecebido = recebido.ToString("C", Brasil);
            TotalPendente = pendente.ToString("C", Brasil);
            QuantidadePagamentos = Pagamentos.Count.ToString();
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        ListaVazia = Pagamentos.Count == 0;
    }
}