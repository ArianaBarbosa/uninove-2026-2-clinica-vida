# Clínica Vida+

Sistema de agendamento de consultas médicas, construído ao longo do semestre da
disciplina Desenvolvimento Web, na Uninove. Este é o repositório-esqueleto: o
aluno faz um fork deste projeto na Aula 01 e o evolui, aula após aula, até a
aplicação completa entregue na Aula 20. O enunciado completo do case está em
[`docs/CASE.md`](docs/CASE.md).

Stack: ASP.NET Core MVC, Entity Framework Core e MySQL. O sistema oferece cadastro
de pacientes e médicos, agendamento, área de recepção protegida e API REST.

## Deploy

**URL pública:** pendente de Codespace ativo; ainda não há aplicação disponível
na internet. Não use uma URL fictícia.

## Como executar

1. Abra um Codespace do fork na branch `feature/aula20-entrega` (ou use Docker local).
2. Recrie o `.env` na raiz com valores locais para as variáveis listadas em
   [Publicação](#publicação); não versione esse arquivo.
3. Execute `docker compose up -d --build` e torne pública a porta 8080.

## Usuários de demonstração

| Perfil | E-mail | Senha configurada por |
|---|---|---|
| Recepcao | `recepcao@clinicavida.local` | `SEED_RECEPCAO_SENHA` |
| Medico | `medico@clinicavida.local` | `SEED_MEDICO_SENHA` |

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

## Publicação

- **URL pública:** pendente de iniciar um Codespace na branch `feature/aula20-entrega` e
  tornar a porta 8080 pública. Nenhuma URL está ativa neste momento.
- **Publicar do zero:** no fork, crie um Codespace a partir de `feature/aula20-entrega`;
  recrie o `.env` dentro do Codespace, sem adicioná-lo ao Git; execute
  `docker compose up --build`; marque a porta 8080 como pública na aba **PORTS**
  e registre aqui a URL HTTPS fornecida pelo GitHub.
- **Variáveis que devem existir no `.env` recriado:** `MYSQL_ROOT_PASSWORD`,
  `MYSQL_PASSWORD`, `CONNECTION_STRING`, `SEED_RECEPCAO_SENHA` e
  `SEED_MEDICO_SENHA`. Os valores não ficam neste README nem no repositório.
- **Checklist de publicação:**
  - [ ] `.env` recriado no Codespace e mantido fora do Git.
  - [ ] `docker compose up --build` sobe `web` e `db` sem reinícios.
  - [ ] Migrations e seed executados; tabelas clínicas, Identity e especialidades conferidas.
  - [ ] Porta 8080 pública e URL HTTPS testada em janela anônima.
  - [ ] Cadastro, agendamento, login, API e página amigável de erro testados pela URL pública.
  - [ ] URL pública real registrada acima.

O `.env` não está no repositório e precisa ser recriado no Codespace com valores
locais próprios. Nunca publique esses valores.
