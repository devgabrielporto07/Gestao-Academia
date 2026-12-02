#ifndef MATRICULAS_H
#define MATRICULAS_H

#define MAX_MATRICULAS 200
#define TAM_DATA 11

typedef struct {
    int id;
    int aluno_id;
    int plano_id;
    char data_inicio[TAM_DATA]; /* Formato: AAAA-MM-DD */
    char data_fim[TAM_DATA];    /* Calculada automaticamente */
    int ativa;                  /* 1 = ativa, 0 = cancelada */
} Matricula;

void menu_matriculas(void);
void matriculas_menu(void);

int nova_matricula(int aluno_id, int plano_id, const char *data_inicio);
void listar_matriculas(void);
void ver_matricula_aluno(int aluno_id);
int cancelar_matricula(int matricula_id);

int buscar_matricula_ativa_aluno(int aluno_id);
int matricula_ativa_aluno(int aluno_id);

#endif