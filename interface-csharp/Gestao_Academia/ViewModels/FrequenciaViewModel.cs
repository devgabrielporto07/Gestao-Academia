using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gestao_Academia.Models;
using Gestao_Academia.Services;

namespace Gestao_Academia.ViewModels;

// Mesma lógica do menu do Kaynan:
// 1 Registrar entrada | 2 Ver entradas de um aluno | 3 Quantas vezes veio no mês
public partial class FrequenciaViewModel : ViewModelBase
{
    private readonly IFrequenciaService _service;
    private readonly IAlunoService _alunoService;
    private readonly PlanoAlunoService _planosDosAlunos;

    // ----- Aluno escolhido (vale para as 3 partes da tela) -----
    public ObservableCollection<AlunoPlanoItem> Alunos { get; } = new();
    [ObservableProperty] public partial AlunoPlanoItem? AlunoSelecionado { get; set; }

    // ----- 1 - Registrar entrada -----
    [ObservableProperty] public partial DateTime? Data { get; set; } = DateTime.Today;
    [ObservableProperty] public partial TimeSpan? Hora { get; set; } = AgoraSemSegundos();
    [ObservableProperty] public partial string Mensagem { get; set; } = "";

    // ----- 2 - Ver entradas de um aluno -----
    public ObservableCollection<FrequenciaItem> Entradas { get; } = new();
    [ObservableProperty] public partial bool SemEntradas { get; set; } = true;
    [ObservableProperty] public partial string TituloEntradas { get; set; } = "Selecione um aluno";

    // ----- 3 - Quantas vezes o aluno veio no mês -----
    [ObservableProperty] public partial decimal? MesConsulta { get; set; } = DateTime.Today.Month;
    [ObservableProperty] public partial decimal? AnoConsulta { get; set; } = DateTime.Today.Year;
    [ObservableProperty] public partial string DiasNoMes { get; set; } = "-";

    public FrequenciaViewModel(IFrequenciaService service, IAlunoService alunoService, PlanoAlunoService planosDosAlunos)
    {
        _service = service;
        _alunoService = alunoService;
        _planosDosAlunos = planosDosAlunos;

        try
        {
            foreach (var aluno in _alunoService.Listar())
                Alunos.Add(new AlunoPlanoItem(aluno.Id, aluno.Nome, _planosDosAlunos.TemPlano(aluno.Id)));
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao ler os alunos do C: " + erro.Message;
        }
    }

    // Construtor usado só pelo preview do editor
    public FrequenciaViewModel() : this(new FrequenciaServiceFake(), new AlunoServiceFake(), new PlanoAlunoService()) { }

    // Roda sozinho quando escolhe outro aluno, outro mês ou outro ano
    partial void OnAlunoSelecionadoChanged(AlunoPlanoItem? value)
    {
        Mensagem = "";   // limpa a mensagem do aluno anterior
        Atualizar();
    }
    partial void OnMesConsultaChanged(decimal? value) => Atualizar();
    partial void OnAnoConsultaChanged(decimal? value) => Atualizar();

    // Botão "Agora": coloca a data e a hora de agora
    [RelayCommand]
    private void Agora()
    {
        Data = DateTime.Today;
        Hora = AgoraSemSegundos();
    }

    // 1 - Registrar entrada
    [RelayCommand]
    private void Registrar()
    {
        if (AlunoSelecionado is null)
        {
            Mensagem = "Selecione um aluno.";
            return;
        }
        if (Data is null || Hora is null)
        {
            Mensagem = "Informe a data e a hora.";
            return;
        }

        // Na interface, "matrícula ativa" = o aluno escolheu um plano na tela de Planos
        if (!_planosDosAlunos.TemPlano(AlunoSelecionado.Id))
        {
            Mensagem = "Aluno sem matricula ativa (sem plano). Entrada nao registrada.";
            return;
        }

        DateTime data = Data.Value;
        TimeSpan hora = Hora.Value;

        try
        {
            int resultado = _service.Registrar(AlunoSelecionado.Id, data.Day, data.Month, data.Year, hora.Hours, hora.Minutes);

            // as mesmas mensagens do menu do Kaynan
            Mensagem = resultado switch
            {
                Codigos.OK             => "Entrada registrada!",
                Codigos.ERRO_REGRA     => "Aluno sem matricula ativa. Entrada nao registrada.",
                Codigos.ERRO_DUPLICADO => "Esse aluno ja entrou nesse dia. Entrada nao registrada.",
                _                      => "ID, data ou hora invalidos. Entrada nao registrada."
            };
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        Atualizar();
    }

    // 2 e 3 - Atualiza a lista de entradas e a contagem do mês do aluno escolhido
    private void Atualizar()
    {
        Entradas.Clear();

        if (AlunoSelecionado is null)
        {
            TituloEntradas = "Selecione um aluno";
            DiasNoMes = "-";
            SemEntradas = true;
            return;
        }

        TituloEntradas = $"Entradas de {AlunoSelecionado.Nome}";

        try
        {
            // 2 - Ver entradas de um aluno (as mais novas primeiro)
            var entradas = _service.ListarDoAluno(AlunoSelecionado.Id)
                .OrderByDescending(e => e.Ano).ThenByDescending(e => e.Mes).ThenByDescending(e => e.Dia);
            foreach (var entrada in entradas)
                Entradas.Add(entrada);

            // 3 - Quantas vezes o aluno veio no mês
            int mes = (int)(MesConsulta ?? 0);
            int ano = (int)(AnoConsulta ?? 0);
            int dias = _service.ContarNoMes(AlunoSelecionado.Id, mes, ano);
            DiasNoMes = dias < 0 ? "Mês inválido" : (dias == 1 ? "1 dia" : $"{dias} dias");
        }
        catch (Exception erro)
        {
            Mensagem = "Erro ao falar com o C: " + erro.Message;
        }

        SemEntradas = Entradas.Count == 0;
    }

    private static TimeSpan AgoraSemSegundos()
    {
        var agora = DateTime.Now;
        return new TimeSpan(agora.Hour, agora.Minute, 0);
    }
}