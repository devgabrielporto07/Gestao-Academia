using System;
using Avalonia.Controls;
using Gestao_Academia.Models;

namespace Gestao_Academia.Views;

public partial class AlunosView : UserControl
{
    public AlunosView()
    {
        InitializeComponent();
    }

    // Máscara do CPF: roda toda vez que o texto do campo muda
    private void CampoCpf_TextChanged(object? sender, TextChangedEventArgs e)
    {
        AplicarMascara(sender as TextBox, Formatador.FormatarCpf);
    }

    // Máscara do telefone
    private void CampoTelefone_TextChanged(object? sender, TextChangedEventArgs e)
    {
        AplicarMascara(sender as TextBox, Formatador.FormatarTelefone);
    }

    // Troca o texto pelo formatado e põe o cursor no final
    private static void AplicarMascara(TextBox? campo, Func<string, string> formatar)
    {
        if (campo is null)
            return;

        string atual = campo.Text ?? "";
        string formatado = formatar(atual);

        if (formatado != atual)
        {
            campo.Text = formatado;
            campo.CaretIndex = formatado.Length;
        }
    }
}