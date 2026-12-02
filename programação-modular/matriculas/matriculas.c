// Sara escreve aqui:
#include <stdio.h>
#include <string.h>
#include "matriculas.h"
#include "../alunos/alunos.h"
#include "../planos/planos.h"

static Matricula matriculas[MAX_MATRICULAS];
static int total_matriculas = 0;
static int proximo_id = 1;

static int eh_bissexto(int ano) {
    return (ano % 4 == 0 && ano % 100 != 0) || (ano % 400 == 0);
}

static int dias_do_mes(int mes, int ano) {
    int dias[] = {0, 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31};
    if (mes == 2 && eh_bissexto(ano)) {
        return 29;
    }
    if (mes >= 1 && mes <= 12) {
        return dias[mes];
    }
    return 30;
}

static int data_valida(const char *data) {
    int ano, mes, dia;
    if (strlen(data) != 10) return 0;
    if (data[4] != '-' || data[7] != '-') return 0;
    if (sscanf(data, "%d-%d-%d", &ano, &mes, &dia) != 3) return 0;
    if (ano < 1900 || mes < 1 || mes > 12) return 0;
    if (dia < 1 || dia > dias_do_mes(mes, ano)) return 0;
    return 1;
}

static void calcular_data_fim(const char *inicio, int meses, char *fim) {
    int ano, mes, dia;
    sscanf(inicio, "%d-%d-%d", &ano, &mes, &dia);

    mes += meses;
    while (mes > 12) {
        mes -= 12;
        ano++;
    }

    int max_dia = dias_do_mes(mes, ano);
    if (dia > max_dia) {
        dia = max_dia;
    }

    snprintf(fim, TAM_DATA, "%04d-%02d-%02d", ano, mes, dia);
}

static void limpar_buffer(void) {
    int c;
    while ((c = getchar()) != '\n' && c != EOF) { }
}

int buscar_matricula_ativa_aluno(int aluno_id) {
    for (int i = 0; i < total_matriculas; i++) {
        if (matriculas[i].aluno_id == aluno_id && matriculas[i].ativa == 1) {
            return matriculas[i].id;
        }
    }
    return -1;
}

int matricula_ativa_aluno(int aluno_id) {
    return buscar_matricula_ativa_aluno(aluno_id);
}

int nova_matricula(int aluno_id, int plano_id, const char *data_inicio) {
    if (total_matriculas >= MAX_MATRICULAS) {
        printf("Limite de matriculas atingido.\n");
        return 0;
    }

    if (!aluno_existe_e_ativo(aluno_id)) {
        printf("Aluno nao encontrado ou inativo.\n");
        return 0;
    }

    int duracao = plano_duracao(plano_id);
    if (duracao <= 0) {
        printf("Plano invalido.\n");
        return 0;
    }

    if (!data_valida(data_inicio)) {
        printf("Data invalida. Use o formato AAAA-MM-DD.\n");
        return 0;
    }

    if (buscar_matricula_ativa_aluno(aluno_id) != -1) {
        printf("Este aluno ja possui uma matricula ativa.\n");
        return 0;
    }

    Matricula m;
    m.id = proximo_id++;
    m.aluno_id = aluno_id;
    m.plano_id = plano_id;
    strcpy(m.data_inicio, data_inicio);
    calcular_data_fim(data_inicio, duracao, m.data_fim);
    m.ativa = 1;

    matriculas[total_matriculas++] = m;
    printf("Matricula #%d criada! Termino: %s\n", m.id, m.data_fim);
    return 1;
}

void listar_matriculas(void) {
    if (total_matriculas == 0) {
        printf("Nenhuma matricula cadastrada.\n");
        return;
    }

    printf("\n--- LISTA DE MATRICULAS ---\n");
    for (int i = 0; i < total_matriculas; i++) {
        printf("ID: %d | Aluno: %d | Plano: %d (%s) | Inicio: %s | Fim: %s | %s\n",
               matriculas[i].id,
               matriculas[i].aluno_id,
               matriculas[i].plano_id,
               plano_nome(matriculas[i].plano_id),
               matriculas[i].data_inicio,
               matriculas[i].data_fim,
               matriculas[i].ativa ? "Ativa" : "Cancelada");
    }
}

void ver_matricula_aluno(int aluno_id) {
    int achou = 0;
    printf("\n--- MATRICULAS DO ALUNO %d ---\n", aluno_id);

    for (int i = 0; i < total_matriculas; i++) {
        if (matriculas[i].aluno_id == aluno_id) {
            printf("ID: %d | Plano: %d (%s) | Inicio: %s | Fim: %s | %s\n",
                   matriculas[i].id,
                   matriculas[i].plano_id,
                   plano_nome(matriculas[i].plano_id),
                   matriculas[i].data_inicio,
                   matriculas[i].data_fim,
                   matriculas[i].ativa ? "Ativa" : "Cancelada");
            achou = 1;
        }
    }

    if (!achou) {
        printf("Nenhuma matricula encontrada para este aluno.\n");
    }
}

int cancelar_matricula(int matricula_id) {
    for (int i = 0; i < total_matriculas; i++) {
        if (matriculas[i].id == matricula_id) {
            if (matriculas[i].ativa == 0) {
                printf("Essa matricula ja esta cancelada.\n");
                return 0;
            }
            matriculas[i].ativa = 0;
            printf("Matricula #%d cancelada.\n", matricula_id);
            return 1;
        }
    }

    printf("Matricula nao encontrada.\n");
    return 0;
}

void menu_matriculas(void) {
    int opcao = -1;

    while (opcao != 0) {
        printf("\n=== MATRICULAS ===\n");
        printf("1 - Nova matricula\n");
        printf("2 - Listar matriculas\n");
        printf("3 - Ver matricula de um aluno\n");
        printf("4 - Cancelar matricula\n");
        printf("0 - Voltar\n");
        printf("Escolha: ");

        if (scanf("%d", &opcao) != 1) {
            limpar_buffer();
            printf("Opcao invalida.\n");
            continue;
        }
        limpar_buffer();

        if (opcao == 1) {
            int aluno_id, plano_id;
            char data_inicio[TAM_DATA];

            printf("ID do aluno: ");
            scanf("%d", &aluno_id);
            printf("ID do plano (1-Mensal, 2-Trimestral, 3-Semestral, 4-Anual): ");
            scanf("%d", &plano_id);
            limpar_buffer();
            printf("Data de inicio (AAAA-MM-DD): ");
            scanf("%10s", data_inicio);
            limpar_buffer();

            nova_matricula(aluno_id, plano_id, data_inicio);
        } else if (opcao == 2) {
            listar_matriculas();
        } else if (opcao == 3) {
            int aluno_id;
            printf("ID do aluno: ");
            scanf("%d", &aluno_id);
            limpar_buffer();
            ver_matricula_aluno(aluno_id);
        } else if (opcao == 4) {
            int id;
            printf("ID da matricula: ");
            scanf("%d", &id);
            limpar_buffer();
            cancelar_matricula(id);
        } else if (opcao != 0) {
            printf("Opcao invalida.\n");
        }
    }
}

void matriculas_menu(void) {
    menu_matriculas();
}

// =========================================================================
// Funções para integrar com o CSharp (sem printf e sem scanf)
// As matriculas ficam nas posicoes 0 ate total-1 do vetor.
// =========================================================================

// cria a matricula e devolve o id dela (ou um codigo de erro negativo)
// -1 = plano invalido | -2 = aluno nao encontrado ou inativo | -3 = aluno ja tem matricula ativa
// -4 = limite atingido | -6 = data invalida (use AAAA-MM-DD)
int matricula_criar(int aluno_id, int plano_id, const char *data_inicio)
{
    if (total_matriculas >= MAX_MATRICULAS)
    {
        return -4; // limite de matriculas atingido
    }
    if (!aluno_existe_e_ativo(aluno_id))
    {
        return -2; // aluno nao encontrado ou inativo
    }
    int duracao = plano_duracao(plano_id);
    if (duracao <= 0)
    {
        return -1; // plano invalido
    }
    if (!data_valida(data_inicio))
    {
        return -6; // data invalida
    }
    if (buscar_matricula_ativa_aluno(aluno_id) != -1)
    {
        return -3; // aluno ja possui uma matricula ativa
    }

    Matricula m;
    m.id = proximo_id++;
    m.aluno_id = aluno_id;
    m.plano_id = plano_id;
    strcpy(m.data_inicio, data_inicio);
    calcular_data_fim(data_inicio, duracao, m.data_fim);
    m.ativa = 1;

    matriculas[total_matriculas++] = m;
    return m.id; // devolve o id gerado
}

// cancela a matricula pelo id: 0 = deu certo, -1 = ja estava cancelada, -2 = nao encontrada
int matricula_cancelar(int matricula_id)
{
    for (int i = 0; i < total_matriculas; i++)
    {
        if (matriculas[i].id == matricula_id)
        {
            if (matriculas[i].ativa == 0)
            {
                return -1; // ja esta cancelada
            }
            matriculas[i].ativa = 0;
            return 0;
        }
    }
    return -2; // nao encontrada
}

// quantas matriculas ja foram criadas (incluindo as canceladas)
int matricula_total(void)
{
    return total_matriculas;
}

// dados da matricula que esta na posicao informada (0 ou "" se a posicao nao existe)
int matricula_id(int posicao)
{
    if (posicao < 0 || posicao >= total_matriculas)
        return 0;
    return matriculas[posicao].id;
}

int matricula_aluno_id(int posicao)
{
    if (posicao < 0 || posicao >= total_matriculas)
        return 0;
    return matriculas[posicao].aluno_id;
}

int matricula_plano_id(int posicao)
{
    if (posicao < 0 || posicao >= total_matriculas)
        return 0;
    return matriculas[posicao].plano_id;
}

const char *matricula_data_inicio(int posicao)
{
    if (posicao < 0 || posicao >= total_matriculas)
        return "";
    return matriculas[posicao].data_inicio;
}

const char *matricula_data_fim(int posicao)
{
    if (posicao < 0 || posicao >= total_matriculas)
        return "";
    return matriculas[posicao].data_fim;
}

int matricula_ativa(int posicao)
{
    if (posicao < 0 || posicao >= total_matriculas)
        return 0;
    return matriculas[posicao].ativa;
}
