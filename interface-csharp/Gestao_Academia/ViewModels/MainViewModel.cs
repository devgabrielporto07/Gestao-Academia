using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Gestao_Academia.Services;

namespace Gestao_Academia.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    // Os serviços são criados UMA vez e reaproveitados.
    // Assim os dados não somem quando você troca de página.
    private readonly IAlunoService _alunoService = new AlunoSericeNativo();               // alunos: C do Alfredo
    private readonly IPlanoService _planoService = new PlanoServiceNativo();              // planos: C do Porto
    private readonly IFrequenciaService _frequenciaService = new FrequenciaServiceNativo(); // frequência: C do Kaynan
    private readonly IPagamentoService _pagamentoService = new PagamentoServiceNativo();  // pagamentos: C do Daniel
    private readonly PlanoAlunoService _planoDosAlunos = new();

    private readonly IMatriculaService _matriculaService = new MatriculaServiceNativo(); // matrículas: C da Sara                           // quem tem qual plano

    [ObservableProperty]
    public partial ViewModelBase PaginaAtual { get; set; }

    public MainViewModel()
    {
        PaginaAtual = new AlunosViewModel(_alunoService, _planoDosAlunos);
    }

    // Chamado pelos botões do menu lateral
    [RelayCommand]
    private void IrPara(string pagina)
    {
        PaginaAtual = pagina switch
        {
            "Alunos" => new AlunosViewModel(_alunoService, _planoDosAlunos),
            "Planos" => new PlanosViewModel(_planoService, _alunoService, _planoDosAlunos),
            "Pagamentos" => new PagamentosViewModel(_pagamentoService, _alunoService, _planoService, _planoDosAlunos),
            "Frequencia" => new FrequenciaViewModel(_frequenciaService, _alunoService, _planoDosAlunos),
            "Matriculas" => new MatriculasViewModel(_matriculaService, _alunoService, _planoService),
            _ => PaginaAtual   // sempre por último
        };
    }
}