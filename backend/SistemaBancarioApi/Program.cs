// Importa AppContext e TimeSpan.
using System;

// Importa List.
using System.Collections.Generic;

// Importa CultureInfo, usado para configurar o padrão brasileiro.
using System.Globalization;

// Importa Path, usado para achar o arquivo XML da documentação.
using System.IO;

// Importa Assembly, usado para descobrir o nome do projeto.
using System.Reflection;

// Importa ClaimTypes, usado para dizer qual claim guarda o perfil.
using System.Security.Claims;

// Importa Encoding, usado para transformar a chave do JWT em bytes.
using System.Text;

// Importa JwtBearerDefaults e AddJwtBearer.
using Microsoft.AspNetCore.Authentication.JwtBearer;

// Importa WebApplication e WebApplicationBuilder.
using Microsoft.AspNetCore.Builder;

// Importa StatusCodes e WriteAsJsonAsync.
using Microsoft.AspNetCore.Http;

// Importa BadRequestObjectResult.
using Microsoft.AspNetCore.Mvc;

// Importa ModelStateEntry e ModelError, usados para juntar os erros de validação.
using Microsoft.AspNetCore.Mvc.ModelBinding;

// Importa UseSqlServer.
using Microsoft.EntityFrameworkCore;

// Importa GetConnectionString e Get (usado para ler a lista do CORS).
using Microsoft.Extensions.Configuration;

// Importa AddScoped, CreateScope e GetRequiredService.
using Microsoft.Extensions.DependencyInjection;

// Importa IsDevelopment.
using Microsoft.Extensions.Hosting;

// Importa TokenValidationParameters e SymmetricSecurityKey.
using Microsoft.IdentityModel.Tokens;

// Importa OpenApiInfo e as classes de segurança da documentação do Swagger.
using Microsoft.OpenApi;

// Faz o programa usar o padrão brasileiro: vírgula nos decimais e R$ nos valores das mensagens.
CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

// Cria o construtor da aplicação web, já lendo o appsettings.json.
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------
// Banco de dados (Ação 1, Passo 3)
// ---------------------------------------------------------------

// Lê a string de conexão do appsettings.json.
string conexao = builder.Configuration.GetConnectionString("ConexaoPadrao")
    ?? throw new InvalidOperationException("A string de conexão \"ConexaoPadrao\" não foi encontrada.");

// Registra o contexto do EF Core usando o SQL Server.
builder.Services.AddDbContext<AppDbContext>(opcoes => opcoes.UseSqlServer(conexao));

// ---------------------------------------------------------------
// Injeção de dependência das camadas (Ação 1, Passo 2)
// AddScoped: um objeto novo por requisição HTTP.
// ---------------------------------------------------------------

// Registra a camada de repositório.
builder.Services.AddScoped<IContaRepository, ContaRepository>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();

// Registra a camada de serviços.
builder.Services.AddScoped<IContaService, ContaService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// ---------------------------------------------------------------
// Controllers e padronização dos erros de validação (Ação 2, Passos 6 e 7)
// ---------------------------------------------------------------

// Registra os controllers e troca a resposta padrão de erro de validação pelo formato RespostaApi.
builder.Services.AddControllers().ConfigureApiBehaviorOptions(opcoes =>
{
    // Define o que a API devolve quando um DTO chega com dados inválidos.
    opcoes.InvalidModelStateResponseFactory = contexto =>
    {
        // Cria a lista de erros.
        List<string> erros = new List<string>();

        // Começa supondo que o JSON do corpo veio bem formatado.
        bool jsonInvalido = false;

        // Percorre cada campo validado (a chave é o nome do campo).
        foreach (KeyValuePair<string, ModelStateEntry> campo in contexto.ModelState)
        {
            // Chaves vazias ou começando com "$" são erros de leitura do JSON (mal formatado ou tipo errado).
            if (campo.Key == string.Empty || campo.Key.StartsWith("$"))
            {
                // Marca que o JSON veio com problema.
                jsonInvalido = true;
            }

            // Percorre cada erro do campo.
            foreach (ModelError erro in campo.Value.Errors)
            {
                // Guarda a mensagem do erro.
                erros.Add(erro.ErrorMessage);
            }
        }

        // Verifica se o problema foi no JSON; nesse caso as mensagens do .NET vêm em inglês.
        if (jsonInvalido)
        {
            // Troca a lista por uma mensagem só, em português.
            erros = new List<string> { "O corpo da requisição não é um JSON válido ou algum campo foi enviado com o tipo errado." };
        }

        // Monta a resposta padrão de falha.
        RespostaApi<object> resposta = RespostaApi<object>.Falha("Os dados enviados são inválidos.", erros);

        // Devolve 400 Bad Request com a resposta.
        return new BadRequestObjectResult(resposta);
    };
});

// ---------------------------------------------------------------
// CORS: liberação do front-end (Ação 4)
// O front-end roda em outro endereço (ex.: Live Server na porta 5500), e o navegador
// bloqueia chamadas entre endereços diferentes, a não ser que a API libere.
// ---------------------------------------------------------------

// Lê do appsettings.json os endereços do front-end que podem chamar a API.
string[] origensPermitidas = builder.Configuration.GetSection("Cors:OrigensPermitidas").Get<string[]>() ?? new string[0];

// Registra a política "Frontend": libera esses endereços, qualquer cabeçalho (inclusive o Authorization) e os verbos GET, POST, PUT e DELETE.
builder.Services.AddCors(opcoes =>
{
    // Cria a política com as regras acima.
    opcoes.AddPolicy("Frontend", politica => politica
        .WithOrigins(origensPermitidas)
        .AllowAnyHeader()
        .WithMethods("GET", "POST", "PUT", "DELETE"));
});

// ---------------------------------------------------------------
// Autenticação JWT e autorização por perfil (Ação 3, Passos 8 e 9)
// ---------------------------------------------------------------

// Lê a chave secreta usada para assinar e conferir os tokens.
string chaveJwt = builder.Configuration["Jwt:Chave"]
    ?? throw new InvalidOperationException("A chave do JWT não foi configurada.");

// Registra a autenticação usando tokens JWT no cabeçalho "Authorization: Bearer ...".
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opcoes =>
{
    // Define o que é conferido em cada token recebido.
    opcoes.TokenValidationParameters = new TokenValidationParameters
    {
        // Confere quem emitiu o token.
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Emissor"],

        // Confere para quem o token foi emitido.
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Publico"],

        // Confere se o token não expirou (sem tolerância extra).
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero,

        // Confere a assinatura com a chave secreta.
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveJwt)),

        // Diz quais claims guardam o nome e o perfil do usuário.
        NameClaimType = ClaimTypes.Name,
        RoleClaimType = ClaimTypes.Role
    };

    // Troca as respostas 401 e 403 (que vêm vazias) pelo formato RespostaApi.
    opcoes.Events = new JwtBearerEvents
    {
        // Chamado quando a rota exige login e o token não veio, é inválido ou expirou.
        OnChallenge = async contexto =>
        {
            // Avisa o ASP.NET Core que esta resposta já está sendo tratada aqui.
            contexto.HandleResponse();

            // Define o código 401 Unauthorized.
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;

            // Escreve a resposta padrão.
            await contexto.Response.WriteAsJsonAsync(RespostaApi<object>.Falha("Você precisa estar logado. Envie um token válido.", new List<string> { "Token ausente, inválido ou expirado." }));
        },

        // Chamado quando o usuário está logado, mas o perfil dele não tem permissão.
        OnForbidden = async contexto =>
        {
            // Define o código 403 Forbidden.
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;

            // Escreve a resposta padrão.
            await contexto.Response.WriteAsJsonAsync(RespostaApi<object>.Falha("Seu perfil não tem permissão para esta ação.", new List<string> { "Acesso permitido somente para Administrador." }));
        }
    };
});

// Registra a autorização (usada pelo [Authorize] e pelo [Authorize(Roles = ...)]).
builder.Services.AddAuthorization();

// ---------------------------------------------------------------
// Swagger (Ação 3, Passo 10)
// ---------------------------------------------------------------

// Faz o ASP.NET Core enxergar os endpoints para documentar.
builder.Services.AddEndpointsApiExplorer();

// Configura a documentação do Swagger.
builder.Services.AddSwaggerGen(opcoes =>
{
    // Define título, versão e descrição da documentação.
    opcoes.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API do Sistema Bancário",
        Version = "v1",
        Description = "API REST do Desafio Sprint 3 (Back-end): CRUD de contas bancárias com autenticação JWT e controle de acesso por perfil. Clique em \"Authorize\" e entre com admin@banco.com / Admin123."
    });

    // Monta o caminho do XML gerado com os comentários /// dos controllers.
    string arquivoXml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");

    // Usa os comentários /// como descrição dos endpoints.
    opcoes.IncludeXmlComments(arquivoXml);

    // Cria o botão "Authorize" do Swagger no modo usuário e senha (OAuth2 "password"):
    // o Swagger manda o e-mail e a senha para /api/auth/token, recebe o JWT e passa a enviá-lo sozinho.
    opcoes.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Description = "Informe o e-mail em \"username\" e a senha em \"password\" (ex.: admin@banco.com / Admin123). Deixe client_id e client_secret em branco.",
        Flows = new OpenApiOAuthFlows
        {
            Password = new OpenApiOAuthFlow
            {
                TokenUrl = new Uri("/api/auth/token", UriKind.Relative),
                Scopes = new Dictionary<string, string>()
            }
        }
    });

    // Coloca o cadeado em todos os endpoints, para o Swagger mandar o token em todas as requisições.
    opcoes.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("oauth2", documento)] = new List<string>()
    });
});

// Monta a aplicação com tudo que foi registrado acima.
WebApplication app = builder.Build();

// ---------------------------------------------------------------
// Migrations e dados iniciais (Ação 2, Passo 4)
// ---------------------------------------------------------------

// Cria um escopo só para pegar o contexto do banco fora de uma requisição.
using (IServiceScope escopo = app.Services.CreateScope())
{
    // Pega o contexto do banco.
    AppDbContext contexto = escopo.ServiceProvider.GetRequiredService<AppDbContext>();

    // Aplica as migrations e cadastra os dados iniciais.
    await SeedDeDados.InicializarAsync(contexto);
}

// ---------------------------------------------------------------
// Pipeline (a ordem importa: cada requisição passa por estes passos de cima para baixo)
// ---------------------------------------------------------------

// Libera o front-end (que roda em outro endereço) para chamar a API; fica primeiro para valer até nas respostas de erro.
app.UseCors("Frontend");

// Transforma as exceções em respostas HTTP padronizadas; fica antes do resto para pegar erro de qualquer lugar.
app.UseMiddleware<TratamentoDeErrosMiddleware>();

// Verifica se está rodando em ambiente de desenvolvimento.
if (app.Environment.IsDevelopment())
{
    // Publica o JSON da documentação em /swagger/v1/swagger.json.
    app.UseSwagger();

    // Publica a tela do Swagger em /swagger.
    app.UseSwaggerUI(opcoes =>
    {
        // Diz qual JSON a tela deve ler.
        opcoes.SwaggerEndpoint("/swagger/v1/swagger.json", "API do Sistema Bancário v1");

        // Define o título da aba do navegador.
        opcoes.DocumentTitle = "Swagger - Sistema Bancário";
    });
}

// Lê o token de cada requisição e descobre quem é o usuário.
app.UseAuthentication();

// Confere se o usuário pode acessar a rota pedida.
app.UseAuthorization();

// Liga as rotas dos controllers.
app.MapControllers();

// Inicia a API.
app.Run();
