using System;
using System.Collections.Generic;
using Gestao_Academia.Models;

namespace Gestao_Academia.Services;

// O "contrato" das matrículas (as mesmas opções do menu da Sara).
public interface IMatriculaService
{
    // 1 - Nova matrícula: id da matrícula nova, ou um código de erro (negativo)
    int Criar(int alunoId, int planoId, DateTime inicio);

    // 2 e 3 - Listar matrículas (todas, ou só as de um aluno)
    List<MatriculaItem> Listar();

    // 4 - Cancelar matrícula: Codigos.OK ou um código de erro
    int Cancelar(int matriculaId);

    // id da matrícula ativa do aluno, ou -1 se ele não tem
    int AtivaDoAluno(int alunoId);
}