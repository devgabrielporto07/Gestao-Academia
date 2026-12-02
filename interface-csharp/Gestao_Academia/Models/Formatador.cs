using System.Linq;
using System.Text;

namespace Gestao_Academia.Models;

// Máscaras e validações de CPF e telefone (só na interface).
public static class Formatador
{
    // "(83) 99999-0000" vira "83999990000"
    public static string SomenteDigitos(string texto)
    {
        return new string(texto.Where(char.IsDigit).ToArray());
    }

    // Vai montando o CPF conforme a pessoa digita: 111 -> 111.222 -> 111.222.333-44
    public static string FormatarCpf(string texto)
    {
        string d = SomenteDigitos(texto);
        if (d.Length > 11)
            d = d.Substring(0, 11);

        var sb = new StringBuilder();
        for (int i = 0; i < d.Length; i++)
        {
            if (i == 3 || i == 6) sb.Append('.');
            if (i == 9) sb.Append('-');
            sb.Append(d[i]);
        }
        return sb.ToString();
    }

    // Vai montando o telefone: (83) 99999-0000 (celular) ou (83) 3333-4444 (fixo)
    public static string FormatarTelefone(string texto)
    {
        string d = SomenteDigitos(texto);
        if (d.Length > 11)
            d = d.Substring(0, 11);
        if (d.Length == 0)
            return "";

        int posicaoDoTraco = d.Length > 10 ? 7 : 6;   // celular tem 9 dígitos depois do DDD, fixo tem 8

        var sb = new StringBuilder("(");
        for (int i = 0; i < d.Length; i++)
        {
            if (i == 2) sb.Append(") ");
            if (i == posicaoDoTraco) sb.Append('-');
            sb.Append(d[i]);
        }
        return sb.ToString();
    }

    // CPF completo = 11 números
    public static bool CpfValido(string texto)
    {
        return SomenteDigitos(texto).Length == 11;
    }

    // Telefone completo = DDD + 8 ou 9 números (10 ou 11 no total)
    public static bool TelefoneValido(string texto)
    {
        int quantidade = SomenteDigitos(texto).Length;
        return quantidade == 10 || quantidade == 11;
    }
}