# Desafio Sprint 3 — API REST de Gestão de Produtos (ASP.NET Core)

API REST em ASP.NET Core (.NET 10) com banco SQL Server via Entity Framework Core, autenticação JWT, autorização por perfil, documentação com Swagger e uma interface web em Bootstrap que consome todos os endpoints.

## Problema escolhido

**Sistema de Gestão de Produtos.** Uma loja precisa cadastrar seus produtos separados por categoria. Qualquer usuário logado pode consultar, mas só o **Administrador** pode cadastrar, alterar e excluir.

- **Categoria:** nome e descrição; uma categoria tem vários produtos.
- **Produto:** nome, descrição, preço, estoque, situação (ativo/inativo) e categoria.
- **Usuário:** nome, e-mail, senha (guardada como hash) e perfil (`Administrador` ou `Comum`).

## Como rodar

**Pré-requisitos:** Visual Studio 2022 (ou VS Code) com o SDK do .NET 10 e o SQL Server LocalDB (vem junto com o Visual Studio).

1. Abra o arquivo `GestaoDeProdutos.sln` no Visual Studio.
2. Aperte **F5**. Ou rode pelo terminal:

```
cd GestaoDeProdutos
dotnet run
```

3. Acesse:
   - Interface web: http://localhost:5080
   - Swagger: http://localhost:5080/swagger

Na primeira execução, a API aplica as migrations sozinha (cria o banco `GestaoDeProdutosDb`) e cadastra os dados iniciais. Se preferir aplicar as migrations na mão:

```
dotnet ef database update
```

(ou `Update-Database` no Console do Gerenciador de Pacotes do Visual Studio).

Para usar outro SQL Server, troque a `ConexaoPadrao` no `appsettings.json`.

### Usuários de teste

| Perfil | E-mail | Senha |
|---|---|---|
| Administrador | admin@produtos.com | Admin123 |
| Comum (só consulta) | usuario@produtos.com | Usuario123 |

## Estrutura do projeto (Ação 1)

```
GestaoDeProdutos/
├── Controllers/        recebem as requisições HTTP e devolvem as respostas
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
├── Validations/        validações customizadas
└── wwwroot/            interface web (HTML, CSS e JavaScript)
```

Fluxo de uma requisição:

```
Interface web / Swagger
        │  HTTP + JSON (token JWT no cabeçalho)
        ▼
   Controller  ──►  Service  ──►  Repository  ──►  AppDbContext  ──►  SQL Server
   (HTTP)          (regras)       (consultas)      (EF Core)
```

Cada camada só conhece a **interface** da camada de baixo (`IProdutoService`, `IProdutoRepository`...). As implementações são entregues pela injeção de dependência no `Program.cs` (`AddScoped`).

## Entidades e relacionamentos (Ação 2, Passo 4)

```
Categoria 1 ────── N Produto        (Produto.CategoriaId → Categoria.Id)
Usuario                              (tabela independente, usada no login)
```

| Tabela | Colunas | Regras no banco |
|---|---|---|
| Categorias | Id, Nome, Descricao | Nome único, até 100 caracteres |
| Produtos | Id, Nome, Descricao, Preco, QuantidadeEmEstoque, Ativo, DataDeCadastro, CategoriaId | Preço `decimal(18,2)`; FK com `Restrict` (não apaga categoria com produtos) |
| Usuarios | Id, Nome, Email, SenhaHash, Perfil, DataDeCadastro | E-mail único |

## Endpoints (Ação 2, Passo 5)

| Verbo | Rota | Acesso | Sucesso |
|---|---|---|---|
| POST | `/api/auth/login` | público | 200 + token |
| POST | `/api/auth/registrar` | público | 201 |
| GET | `/api/auth/eu` | logado | 200 |
| GET | `/api/produtos?busca=&categoriaId=` | logado | 200 |
| GET | `/api/produtos/{id}` | logado | 200 |
| POST | `/api/produtos` | Administrador | 201 |
| PUT | `/api/produtos/{id}` | Administrador | 200 |
| DELETE | `/api/produtos/{id}` | Administrador | 204 |
| GET | `/api/categorias` | logado | 200 |
| GET | `/api/categorias/{id}` | logado | 200 |
| POST | `/api/categorias` | Administrador | 201 |
| PUT | `/api/categorias/{id}` | Administrador | 200 |
| DELETE | `/api/categorias/{id}` | Administrador | 204 |

## Validações, erros e padronização (Ação 2, Passos 6 e 7)

Toda resposta segue o mesmo formato (`RespostaApi<T>`):

```json
{
  "sucesso": false,
  "mensagem": "Os dados enviados são inválidos.",
  "dados": null,
  "erros": ["O nome do produto é obrigatório."]
}
```

| Situação | Código HTTP | Quem trata |
|---|---|---|
| DTO com dados inválidos | 400 Bad Request | `InvalidModelStateResponseFactory` (Program.cs) |
| Sem token, token inválido ou expirado | 401 Unauthorized | evento `OnChallenge` do JWT |
| E-mail ou senha errados | 401 Unauthorized | `CredenciaisInvalidasException` |
| Perfil sem permissão | 403 Forbidden | evento `OnForbidden` do JWT |
| Item não existe | 404 Not Found | `RecursoNaoEncontradoException` |
| Nome/e-mail repetido, categoria com produtos | 409 Conflict | `RegraDeNegocioException` |
| Erro inesperado | 500 Internal Server Error | `TratamentoDeErrosMiddleware` |

**Validações customizadas** (pasta `Validations`):
- `[CasasDecimais(2)]`: o preço não pode ter mais de 2 casas decimais.
- `[SenhaForte]`: a senha precisa ter pelo menos uma letra e um número.

## Segurança (Ação 3, Passos 8 e 9)

- O login (`POST /api/auth/login`) confere a senha com o `PasswordHasher` e devolve um **token JWT** assinado com HMAC SHA-256, válido por 2 horas.
- O token carrega o Id, o nome, o e-mail e o **perfil** do usuário.
- `[Authorize]` nos controllers exige login em todas as rotas de produtos e categorias.
- `[Authorize(Roles = Perfis.Administrador)]` libera POST, PUT e DELETE só para o Administrador.
- Quem se cadastra pela tela entra sempre como `Comum`.

## Swagger (Ação 3, Passos 10 e 11)

A documentação fica em http://localhost:5080/swagger. Os comentários `///` dos controllers aparecem como descrição de cada endpoint e de cada código de resposta.

Para testar as rotas protegidas:
1. Execute `POST /api/auth/login` com um dos usuários de teste.
2. Copie o valor de `dados.token`.
3. Clique em **Authorize**, cole o token e confirme.

## Interface web (Ação 4)

Fica na pasta `wwwroot` e é servida pela própria API (não precisa de CORS).

- **index.html:** login e criação de conta.
- **produtos.html:** tabela dinâmica com busca por nome e filtro por categoria, formulário (modal) de cadastro e edição e confirmação de exclusão.
- **categorias.html:** CRUD de categorias.
- **js/api.js:** função `requisicao` que chama a API com `fetch`, manda o token e trata os erros; atalhos `api.get`, `api.post`, `api.put` e `api.delete`.
- Feita com **Bootstrap 5**: navbar que vira menu no celular, tabela responsiva (colunas menos importantes somem em telas pequenas) e modal em tela cheia no celular.
- O usuário Comum não vê os botões de cadastrar, editar e excluir.

## Testes realizados no Swagger (Ação 3, Passo 11)

| Teste | Resultado esperado | Resultado |
|---|---|---|
| Login com senha errada | 401 "E-mail ou senha inválidos." | ok |
| Login com e-mail "abc" | 400 "Informe um e-mail válido." | ok |
| Registrar com senha "abcdef" | 400 "A senha precisa ter pelo menos uma letra e um número." | ok |
| Registrar usuário novo | 201, perfil Comum | ok |
| Registrar e-mail repetido | 409 "Este e-mail já está cadastrado." | ok |
| GET /api/produtos sem token | 401 | ok |
| GET /api/produtos com token inválido | 401 | ok |
| GET /api/produtos com usuário Comum | 200 com a lista | ok |
| GET /api/produtos?busca=Note | 200 só com o notebook | ok |
| GET /api/produtos/999 | 404 "O produto 999 não foi encontrado." | ok |
| POST produto com usuário Comum | 403 | ok |
| POST produto com nome vazio, preço 10,999 e estoque -1 | 400 com a lista de erros | ok |
| POST produto com categoria 99 | 404 "A categoria 99 não foi encontrada." | ok |
| POST produto válido | 201 com cabeçalho Location | ok |
| POST produto com nome repetido | 409 | ok |
| PUT produto trocando de categoria | 200 com a categoria nova | ok |
| DELETE produto | 204; buscar de novo dá 404 | ok |
| POST categoria repetida | 409 | ok |
| DELETE categoria que tem produtos | 409 "Não é possível excluir uma categoria que ainda possui produtos." | ok |
| DELETE categoria com usuário Comum | 403 | ok |
| Enviar JSON mal formatado | 400 "O corpo da requisição não é um JSON válido..." | ok |

## Referências

MICROSOFT. **Criar APIs Web com o ASP.NET Core**. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/web-api/. Acesso em: 4 dez. 2026.

MICROSOFT. **Entity Framework Core: Migrations**. Disponível em: https://learn.microsoft.com/pt-br/ef/core/managing-schemas/migrations/. Acesso em: 4 dez. 2026.

MICROSOFT. **Autenticação de portador JWT no ASP.NET Core**. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/security/authentication/configure-jwt-bearer-authentication. Acesso em: 4 dez. 2026.

MICROSOFT. **Validação de modelo no ASP.NET Core MVC**. Disponível em: https://learn.microsoft.com/pt-br/aspnet/core/mvc/models/validation. Acesso em: 4 dez. 2026.

BOOTSTRAP. **Bootstrap 5.3 Documentation**. Disponível em: https://getbootstrap.com/docs/5.3/. Acesso em: 4 dez. 2026.

SWAGGER. **Swashbuckle.AspNetCore**. Disponível em: https://github.com/domaindrivendev/Swashbuckle.AspNetCore. Acesso em: 4 dez. 2026.
