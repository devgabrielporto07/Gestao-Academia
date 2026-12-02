using System;
using System.Runtime.InteropServices;

namespace Gestao_Academia.Native;

internal static class AcademiaNative
{
    private const string Biblioteca = "academia";

    // ----------planos.c(Porto)-------
    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr plano_nome(int id);

    [DllImport(Biblioteca, CallingConvention= CallingConvention.Cdecl)]
    public static extern double plano_valor(int id);

    [DllImport(Biblioteca, CallingConvention= CallingConvention.Cdecl)]
    public static extern int plano_duracao(int id);

    //---------aluno.c(Alfredo)--------
    [DllImport(Biblioteca, CallingConvention= CallingConvention.Cdecl)]
    public static extern int aluno_cadastrar(
        [MarshalAs(UnmanagedType.LPUTF8Str)]string nome,
        [MarshalAs(UnmanagedType.LPUTF8Str)]string cpf,
        [MarshalAs(UnmanagedType.LPUTF8Str)]string telefone);

    [DllImport(Biblioteca, CallingConvention= CallingConvention.Cdecl)]
    public static extern int aluno_editar(
        int id,
        [MarshalAs(UnmanagedType.LPUTF8Str)]string nome,
        [MarshalAs(UnmanagedType.LPUTF8Str)]string cpf,
        [MarshalAs(UnmanagedType.LPUTF8Str)]string telefone);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int aluno_remover(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int aluno_total();

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int aluno_existe_e_ativo(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr aluno_nome(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern  IntPtr aluno_cpf(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern  IntPtr aluno_telefone(int id);

    // ----- frequencia.c (Kaynan) -----
    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_registrar(int id_aluno, int dia, int mes, int ano, int hora, int minuto);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_contar_no_mes(int id_aluno, int mes, int ano);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_total();

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_id_aluno(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_dia(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_mes(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_ano(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_hora(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int frequencia_minuto(int posicao);

        // ----- pagamentos.c (Daniel) -----
    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int pagamento_registrar(int id_aluno, int id_plano, int forma, int pago);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int pagamento_total();

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int pagamento_id_aluno(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int pagamento_id_plano(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern double pagamento_valor(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int pagamento_forma(int id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int pagamento_pago(int id);

    // ----- matriculas.c (Sara) -----
    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_criar(
        int aluno_id,
        int plano_id,
        [MarshalAs(UnmanagedType.LPUTF8Str)] string data_inicio);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_cancelar(int matricula_id);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_ativa_aluno(int aluno_id);     // função da Sara: id da matrícula ativa ou -1

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_total();

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_id(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_aluno_id(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_plano_id(int posicao);

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr matricula_data_inicio(int posicao);   // const char*

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern IntPtr matricula_data_fim(int posicao);      // const char*

    [DllImport(Biblioteca, CallingConvention = CallingConvention.Cdecl)]
    public static extern int matricula_ativa(int posicao);
    public static string Texto(IntPtr ponteiro)
    {
        return Marshal.PtrToStringUTF8(ponteiro) ?? "";
    }
}