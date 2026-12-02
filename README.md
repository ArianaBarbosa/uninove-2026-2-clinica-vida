# Clínica Vida+

Sistema de agendamento de consultas médicas, construído ao longo do semestre da
disciplina Desenvolvimento Web, na Uninove. Este é o repositório-esqueleto: o
aluno faz um fork deste projeto na Aula 01 e o evolui, aula após aula, até a
aplicação completa entregue na Aula 20. O enunciado completo do case está em
[`docs/CASE.md`](docs/CASE.md).

## Identificação

- Nome completo: Ariana Barbosa Costa
- RA: 926112800
- Turma: quinta
- O que espero aprender: publicar minha primeira aplicação web na internet.

## API de consultas

Todos os endpoints exigem autenticação; sem cookie válido, a resposta é 401.

| Verbo | Rota | O que faz | Sucesso | Falhas |
|---|---|---|---|---|
| GET | `/api/consultas` | lista a agenda; aceita `?data=` e `?medicoId=` | 200 | 401 |
| GET | `/api/consultas/{id}` | devolve uma consulta | 200 | 404 |
| POST | `/api/consultas` | agenda uma consulta | 201 + `Location` | 400 |
| PUT | `/api/consultas/{id}` | remarca, substituindo os dados | 204 | 400, 404 |
| DELETE | `/api/consultas/{id}` | cancela a consulta | 204 | 404 |

## Ambiente .NET

- SDK: 10.0.404 (obtido com `dotnet --list-sdks` neste ambiente de desenvolvimento)
- Executar: `cd ClinicaVida.Web` e depois `dotnet watch run`
