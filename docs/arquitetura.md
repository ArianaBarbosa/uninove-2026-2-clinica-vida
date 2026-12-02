# Arquitetura da Clínica Vida+

## O caminho de uma requisição

```mermaid
sequenceDiagram
    participant N as Navegador
    participant D as Servidor DNS
    participant G as GitHub Pages
    N->>D: josercf.github.io?
    D-->>N: 185.199.108.153, 185.199.109.153, 185.199.111.153, 185.199.110.153
    N->>G: conexão TCP e TLS na porta 443
    N->>G: GET /uninove-2026-2-desenvolvimento-web/aulas-1sem/index.html
    G-->>N: 200 OK, HTML do portal
```

## Evidência do DNS

Consulta executada com `dig josercf.github.io` no ambiente desta sessão, em 2 de dezembro de 2026:

```text
; <<>> DiG 9.18.39-0ubuntu0.24.04.9-Ubuntu <<>> josercf.github.io
;; global options: +cmd
;; Got answer:
;; ->>HEADER<<- opcode: QUERY, status: NOERROR, id: 28178
;; flags: qr rd ra; QUERY: 1, ANSWER: 4, AUTHORITY: 0, ADDITIONAL: 1

;; QUESTION SECTION:
;josercf.github.io.          IN      A

;; ANSWER SECTION:
josercf.github.io.   10      IN      A       185.199.108.153
josercf.github.io.   10      IN      A       185.199.109.153
josercf.github.io.   10      IN      A       185.199.111.153
josercf.github.io.   10      IN      A       185.199.110.153

;; Query time: 9 msec
;; SERVER: 8.8.8.8#53(8.8.8.8) (UDP)
;; WHEN: Wed Dec 02 17:32:24 UTC 2026
;; MSG SIZE  rcvd: 178
```

## Evidência do HTTP

Requisições `GET` registradas no navegador desta sessão ao carregar e consultar o portal do curso:

| Método | Recurso | Status |
|---|---|---:|
| GET | `/uninove-2026-2-desenvolvimento-web/aulas-1sem/index.html` | 200 |
| GET | `/uninove-2026-2-desenvolvimento-web/aulas-1sem/assets/img/uninove-logo.png` | 200 |
| GET | `/uninove-2026-2-desenvolvimento-web/aulas-1sem/assets/js/turmas.js` | 200 |
| GET | `/uninove-2026-2-desenvolvimento-web/aulas-1sem/pagina-que-nao-existe` | 404 |

Na requisição do HTML, o cabeçalho observado foi `Host: josercf.github.io` e o navegador enviou `User-Agent: Mozilla/5.0 (X11; Linux x86_64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/156.0.0.0 Safari/537.36; Manus-User/1.0`. A resposta do HTML trouxe `Content-Type: text/html; charset=utf-8`. A imagem respondeu com `Content-Type: image/png` e o script com `Content-Type: application/javascript; charset=utf-8`.

## Por que o formulário de agendamento precisa de HTTPS

O formulário de agendamento vai transmitir informações pessoais como CPF, telefone e data de nascimento, além do motivo da consulta. O HTTPS cifra os dados enquanto trafegam entre o navegador e o servidor, reduzindo o risco de que alguém na rede os leia ou altere. Sem HTTPS, essas informações poderiam circular em texto legível. Por isso, o formulário deve ser enviado apenas por uma conexão HTTPS.

> Nota de revisão: as evidências de DNS e HTTP acima foram coletadas no navegador e no terminal desta sessão para preparar o arquivo. Confira-as no seu próprio ambiente antes de enviar a atividade, conforme o roteiro da disciplina.
