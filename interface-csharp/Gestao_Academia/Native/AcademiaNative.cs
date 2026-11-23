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
    public static string Texto(IntPtr ponteiro)
    {
        return Marshal.PtrToStringUTF8(ponteiro) ?? "";
    }
}