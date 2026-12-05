# Desafio Sprint 3 — API REST do Sistema Bancário (ASP.NET Core)

Continuação do Sistema Bancário da Sprint 1, agora como uma API REST em ASP.NET Core (.NET 10), com banco SQL Server via Entity Framework Core, autenticação JWT, autorização por perfil, documentação com Swagger e uma interface web em Bootstrap que consome a API.

O projeto é dividido em duas partes independentes:

```
Sprint_03_Desenvolvimento_De_API/
├── backend/     API REST em ASP.NET Core (abre no Visual Studio pelo SistemaBancarioApi.sln)
└── frontend/    interface web em HTML, CSS (Bootstrap) e JavaScript
```

## Problema escolhido

Um banco precisa gerenciar as contas dos seus clientes. Toda conta tem número, titular, tipo e saldo:

- **Conta Corrente**
- **Conta Poupança**
- **Conta Empresarial:** a única que tem limite de empréstimo.

Qualquer usuário logado pode consultar as contas, mas só o **Gerente** (perfil Administrador) pode abrir, alterar e encerrar.

## Como rodar

**Pré-requisitos:** Visual Studio 2022 com o SDK do .NET 10 e o SQL Server LocalDB (vem junto com o Visual Studio), e o VS Code com a extensão **Live Server**.

### 1. Back-end (API)

1. Abra o arquivo `backend/SistemaBancarioApi.sln` no Visual Studio.
2. Aperte **F5**. Ou rode pelo terminal:

```
cd backend/SistemaBancarioApi
dotnet run
```

3. A API sobe em http://localhost:5080 e o navegador abre o Swagger (http://localhost:5080/swagger).

Na primeira execução, a API aplica as migrations sozinha (cria o banco `SistemaBancarioDb`) e cadastra os dados iniciais: os dois usuários abaixo e as mesmas contas da Sprint 1 (Ana Souza, Bruno Lima e Padaria Pão Quente). Se preferir aplicar as migrations na mão:

```
dotnet ef database update
```

(ou `Update-Database` no Console do Gerenciador de Pacotes do Visual Studio).

Para usar outro SQL Server, troque a `ConexaoPadrao` no `appsettings.json`.

### 2. Front-end (interface web)

Com a API rodando:

1. Abra a pasta `frontend` no VS Code.
2. Clique com o botão direito no `index.html` e escolha **Open with Live Server**.
3. A interface abre em http://127.0.0.1:5500.

O endereço da API fica na primeira linha do `frontend/js/api.js` (`SERVIDOR_API`). Se a API rodar em outra porta, troque lá.

### Usuários de teste

| Usuário | Função | Perfil | E-mail | Senha |
|---|---|---|---|---|
| Carlos Mendes | Gerente | Administrador | admin@banco.com | Admin123 |
| Juliana Rocha | Atendente | Comum (só consulta) | usuario@banco.com | Usuario123 |

## Estrutura do projeto (Ação 1)

```
backend/SistemaBancarioApi/
├── Controllers/        ContasController (CRUD) e AuthController (token)
├── DTOs/               dados que entram e saem da API (com as validações)
├── Services/           regras de negócio
│   └── Interfaces/
├── Repositories/       acesso ao banco com o Entity Framework Core
│   └── Interfaces/
├── Models/             entidades que viram tabelas
├── Data/               AppDbContext (mapeamento) e SeedDeDados (dados iniciais)
├── Migrations/         migration CriacaoInicial
├── Exceptions/         exceções próprias do sistema
├── Middlewares/        tratamento de erros centralizado
└── Validations/        validações customizadas
```

Fluxo de uma requisição:

```
Front-end (porta 5500) / Swagger
        │  HTTP + JSON (token JWT no cabeçalho), liberado pelo CORS
        ▼
   Controller  ──►  Service  ──►  Repository  ──►  AppDbContext  ──►  SQL Server
   (HTTP)          (regras)       (consultas)      (EF Core)
```

Cada camada só conhece a **interface** da camada de baixo (`IContaService`, `IContaRepository`...). As implementações são entregues pela injeção de dependência no `Program.cs` (`AddScoped`).

## Entidades e relacionamento (Ação 2, Passo 4)

```
Usuario (gerente) 1 ────── N Conta        (Conta.GerenteId → Usuario.Id)
```

Cada conta tem um **gerente responsável**: o usuário logado que abriu a conta (o Id vem de dentro do token JWT). Um gerente pode ser responsável por várias contas.

| Tabela | Colunas | Regras no banco |
|---|---|---|
| Usuarios | Id, Nome, Email, SenhaHash, Perfil, DataDeCadastro | E-mail único; a senha fica só como hash |
| Contas | Id, NumeroConta, Titular, Tipo, Saldo, LimiteDeEmprestimo, DataDeAbertura, GerenteId | NumeroConta único; Saldo e Limite em `decimal(18,2)`; GerenteId é chave estrangeira com `Restrict` (não dá para apagar um usuário que ainda é gerente de alguma conta) |

**Migrations** (pasta `Migrations`):
1. `CriacaoInicial`: cria as tabelas `Contas` e `Usuarios`.
2. `RelacionamentoContaUsuario`: cria a coluna `GerenteId`, liga as contas que já existiam ao administrador e cria a chave estrangeira.

## Endpoints (Ação 2, Passo 5)

O Swagger mostra um controller, o **Contas**, com os quatro verbos do CRUD:

| Verbo | Rota | Acesso | Sucesso |
|---|---|---|---|
| GET | `/api/contas?busca=&tipo=` | logado | 200 |
| POST | `/api/contas` | Administrador | 201 |
| PUT | `/api/contas/{id}` | Administrador | 200 |
| DELETE | `/api/contas/{id}` | Administrador | 204 |

Exemplo de corpo do POST e do PUT:

```json
{
  "titular": "Padaria Pão Quente",
  "tipo": "Empresarial",
  "saldo": 8000,
  "limiteDeEmprestimo": 20000
}
```

O login fica no `AuthController` (`POST /api/auth/token`), que não aparece na lista do Swagger: ele é chamado pelo botão **Authorize** e pela tela de login da interface web.

## Regras de negócio (Ação 2, Passo 6)

- O número da conta é gerado pela API: a primeira é **1001** e as próximas seguem a sequência (igual à Sprint 1).
- O tipo precisa ser `Corrente`, `Poupança` ou `Empresarial`.
- O saldo não pode ser negativo.
- **Só a conta empresarial tem limite de empréstimo:** ela precisa de um limite maior que zero, e as outras precisam ficar com limite zero.
- **Só é possível encerrar (DELETE) uma conta com saldo zerado**, porque o banco não pode apagar o dinheiro do cliente.

## Validações, erros e padronização (Ação 2, Passos 6 e 7)

Toda resposta segue o mesmo formato (`RespostaApi<T>`):

```json
{
  "sucesso": false,
  "mensagem": "Os dados enviados são inválidos.",
  "dados": null,
  "erros": ["Tipo de conta inválido. Use: Corrente, Poupança, Empresarial."]
}
```

| Situação | Código HTTP | Quem trata |
|---|---|---|
| DTO com dados inválidos ou JSON mal formatado | 400 Bad Request | `InvalidModelStateResponseFactory` (Program.cs) |
| Limite fora da regra | 400 Bad Request | `ArgumentException` no `ContaService` |
| Sem token, token inválido ou expirado | 401 Unauthorized | evento `OnChallenge` do JWT |
| E-mail ou senha errados | 401 Unauthorized | `CredenciaisInvalidasException` |
| Perfil sem permissão | 403 Forbidden | evento `OnForbidden` do JWT |
| Conta não existe | 404 Not Found | `RecursoNaoEncontradoException` |
| Encerrar conta com saldo | 409 Conflict | `RegraDeNegocioException` |
| Erro inesperado | 500 Internal Server Error | `TratamentoDeErrosMiddleware` |

**Validações customizadas** (pasta `Validations`):
- `[TipoDeConta]`: só aceita Corrente, Poupança ou Empresarial.
- `[CasasDecimais(2)]`: saldo e limite não podem ter mais de 2 casas decimais.

## Segurança (Ação 3, Passos 8 e 9)

- O login confere a senha com o `PasswordHasher` e devolve um **token JWT** assinado com HMAC SHA-256, válido por 2 horas.
- O token carrega o Id, o nome, o e-mail e o **perfil** do usuário.
- `[Authorize]` no `ContasController` exige login em todas as rotas.
- `[Authorize(Roles = Perfis.Administrador)]` libera POST, PUT e DELETE só para o Gerente.

## Swagger (Ação 3, Passos 10 e 11)

A documentação fica em http://localhost:5080/swagger. Os comentários `///` do controller aparecem como descrição de cada endpoint e de cada código de resposta.

Para testar:
1. Clique no botão verde **Authorize**.
2. Em `username` coloque `admin@banco.com` e em `password` coloque `Admin123` (deixe `client_id` e `client_secret` em branco).
3. Clique em **Authorize**. O Swagger busca o token sozinho e os cadeados dos endpoints ficam fechados.
4. Use **Try it out** em cada endpoint.

Para testar o 403, clique em **Logout** e entre com `usuario@banco.com` / `Usuario123`.

## Interface web (Ação 4)

Fica na pasta `frontend`, separada da API. Como o front roda em outro endereço (porta 5500), a API libera esse endereço com uma política de **CORS** no `Program.cs`. Os endereços permitidos ficam no `appsettings.json`, em `Cors:OrigensPermitidas`.

- **index.html:** tela de login.
- **contas.html:** cartões de resumo (quantidade e saldo total), tabela dinâmica com busca por titular/número e filtro por tipo, formulário (modal) de abertura e edição e confirmação de encerramento. O campo de limite só aparece para conta empresarial.
- **js/api.js:** função `requisicao` que chama a API com `fetch`, manda o token e trata os erros; atalhos `api.get`, `api.post`, `api.put` e `api.delete`.
- Feita com **Bootstrap 5**: navbar que vira menu no celular, tabela responsiva (colunas menos importantes somem em telas pequenas) e modal em tela cheia no celular.
- O Atendente (perfil Comum) não vê os botões de abrir, editar e encerrar.

## Testes realizados no Swagger (Ação 3, Passo 11)

| Teste | Resultado esperado | Resultado |
|---|---|---|
| Authorize com senha errada | 401 "E-mail ou senha inválidos." | ok |
| Authorize com admin@banco.com | token gerado, cadeados fechados | ok |
| GET sem Authorize | 401 | ok |
| GET com o Atendente | 200 com as 3 contas | ok |
| GET com busca=Ana | 200 só com a conta 1001 | ok |
| GET com busca=1003 | 200 só com a Padaria Pão Quente | ok |
| GET com tipo=Poupança | 200 só com a conta 1002 | ok |
| POST com o Atendente | 403 | ok |
| POST com titular vazio, tipo "Salário" e saldo -5 | 400 com a lista de erros | ok |
| POST de conta corrente com limite 500 | 400 "Empréstimo só está disponível para conta empresarial..." | ok |
| POST de conta empresarial sem limite | 400 "O limite de empréstimo precisa ser maior que zero..." | ok |
| POST de conta corrente válida | 201, conta 1004, com o gerente = usuário logado | ok |
| PUT transformando a conta 1004 em empresarial | 200 | ok |
| PUT na conta de Id 999 | 404 "A conta de Id 999 não foi encontrada!" | ok |
| DELETE da conta 1001 (saldo R$ 1.500,00) | 409 "Não é possível encerrar a conta 1001..." | ok |
| DELETE com o Atendente | 403 | ok |
| DELETE de conta com saldo zero | 204; repetir dá 404 | ok |
| Enviar JSON mal formatado | 400 "O corpo da requisição não é um JSON válido..." | ok |

## Referências

MICROSOFT. **Criar APIs Web com o ASP.NET Core**. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/web-api/. Acesso em: 4 dez. 2026.

MICROSOFT. **Entity Framework Core: Migrations**. Disponível em: https://learn.microsoft.com/pt-br/ef/core/managing-schemas/migrations/. Acesso em: 4 dez. 2026.

MICROSOFT. **Autenticação de portador JWT no ASP.NET Core**. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/security/authentication/configure-jwt-bearer-authentication. Acesso em: 4 dez. 2026.

MICROSOFT. **Validação de modelo no ASP.NET Core MVC**. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/mvc/models/validation. Acesso em: 4 dez. 2026.

BOOTSTRAP. **Bootstrap 5.3 Documentation**. Disponível em: https://getbootstrap.com/docs/5.3/. Acesso em: 4 dez. 2026.

SWAGGER. **OAuth 2.0 (Password flow)**. Disponível em: https://swagger.io/docs/specification/v3_0/authentication/oauth2/. Acesso em: 4 dez. 2026.
