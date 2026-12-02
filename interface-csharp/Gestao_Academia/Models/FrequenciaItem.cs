namespace Gestao_Academia.Models;

public record FrequenciaItem(int Aluno, int Dia, int Mes, int Ano, int Hora, int Minuto)
{
    public string  DataTexto =>  $"{Dia:00}/{Mes:00}/{Ano}";
    public string  HoraTexto => $"{Hora:00}:{Minuto:00}";
}