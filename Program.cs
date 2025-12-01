using System.Reflection;
using System.Text;
using AtendimentoSemPapel.WebApi.Application.Services;
using AtendimentoSemPapel.WebApi.Domain;
using AtendimentoSemPapel.WebApi.Mappings;
using AtendimentoSemPapel.WebApi.Repositorios;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.AdmUser;
using AtendimentoSemPapel.WebApi.Services.AdmUser.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Criptografia;
using AtendimentoSemPapel.WebApi.Services.Criptografia.Interfaces;
using AtendimentoSemPapel.WebApi.Services.ImagemAcao.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Jwt;
using AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Report;
using AtendimentoSemPapel.WebApi.Services.Token;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultCache;
using AtendimentoSemPapel.WebApi.Utils.DefaultCache.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Extensions.Startup;
using AtendimentoSemPapel.WebApi.Utils.Filters;
using AtendimentoSemPapel.WebApi.Utils.Http;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Default logger
builder.Host.AdicionarLog(builder.Services, builder.Configuration);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(Cors_Constantes.NOME_CORS_POLICY,
        policy =>
        {
            policy.WithOrigins(Cors_Constantes.GetOriginsCorsPermitidas(builder.Configuration))
                  .SetIsOriginAllowedToAllowWildcardSubdomains()
                  .WithMethods(Cors_Constantes.CORS_METODOS_PERMITIDOS)
                  .AllowAnyHeader();
        });
});

// Add services to the container.
builder.Services.AddHttpClient();
builder.Services.AddHttpContextAccessor();

// Utils/Services
builder.Services.AddSingleton<VariaveisAmbiente>();
builder.Services.AddScoped<IRequisicaoAtual, RequisicaoAtual>();
builder.Services.AddScoped<IO4dGatewayOptionsFactory, O4dGatewayOptionsFactory>();
builder.Services.AddScoped<IGeradorTokenJwtService, GeradorTokenJwtService>();
builder.Services.AddScoped<ICriptografiaService, CriptografiaService>();
builder.Services.AddScoped<IAzureADJwtLoginService, AzureADJwtLoginService>();
builder.Services.AddScoped<IValidacaoUsuarioDoAdmUserService, ValidacaoUsuarioDoAdmUserService>();
builder.Services.AddScoped<IValidacaoImagemAcaoQueryStringService, ValidacaoImagemAcaoQueryStringService>();
builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<IBlobRepo, BlobRepo>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ITransformarGuiaTiss, TransformarGuiaTiss>();
builder.Services.AddScoped<IGuiaConsultaAppService, GuiaConsultaAppService>();
builder.Services.AddScoped<IGuiaSpSadtAppService, GuiaSpSadtAppService>();
builder.Services.AddScoped<IAnaliseDeCoberturaAppSerice, AnaliseDeCoberturaAppSerice>();
builder.Services.AddScoped<IGuiaOdontoAppService, GuiaOdontoAppService>();
builder.Services.AddScoped<IUnidadeAppService, UnidadeAppService>();

// Repositórios
builder.Services.AddScoped<ITesteRepo, TesteRepo>(); // remover esse teste
builder.Services.AddTransient<IAtendimentoRepository, AtendimentoRepository>();
builder.Services.AddTransient<ILoteAtendimentoRepository, LoteAtendimentoRepository>();
builder.Services.AddTransient<IGuiaAtendimentoRepository, GuiaAtendimentoRepository>();
builder.Services.AddTransient<IUnidadeRepository, UnidadeRepository>();
builder.Services.AddTransient<IPrestadorRepository, PrestadorRepository>();
builder.Services.AddTransient<IBeneficiarioRepository, BeneficiarioRepository>();
builder.Services.AddScoped<IAdmUserRepo, AdmUserRepo>();
builder.Services.AddScoped<ITokenRepository, TokenRepository>();
builder.Services.AddScoped<IArquivoRepository, ArquivoRepository>();
builder.Services.AddScoped<IAdmUserWebRepo, AdmUserWebRepo>();

//mapper
builder.Services.AddAutoMapper(typeof(ProcedimentoProfile));


// Cache
builder.Services.AddSingleton<IDefaultAppCache, DefaultAppCache>();

// Controllers + filtros
builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(AdicionaDadosUsuarioFilter));
    options.Filters.Add(typeof(ValidacaoModelStateFilter));
});


// Validação Busster (extraída da query string)
builder.Services.AddScoped<IValidacaoBussterQueryStringService, ValidacaoBussterQueryStringService>();


// AD Authentication
builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
       .AddNegotiate();
//// ===================== AUTENTICAÇÃO via BUSSTER (HS256) =====================
var busster = builder.Configuration.GetSection("BussterJwt");
var secretRaw = busster["Key"];
var issuer = busster["Issuer"];
var audience = busster["Audience"];

if (string.IsNullOrWhiteSpace(secretRaw))
    throw new InvalidOperationException("BussterJwt:Key não configurado no appsettings.");


byte[]? TryHex(string s)
{
    // válido se só tem 0-9 a-f e comprimento par
    bool isHex = s.Length % 2 == 0 && s.All(c =>
        (c >= '0' && c <= '9') ||
        (c >= 'a' && c <= 'f') ||
        (c >= 'A' && c <= 'F'));
    if (!isHex) return null;
    try { return Convert.FromHexString(s); } catch { return null; }
}

var keys = new List<SecurityKey>();

keys.Add(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretRaw)) { KeyId = "utf8" });


var hexBytes = TryHex(secretRaw);
if (hexBytes is not null)
    keys.Add(new SymmetricSecurityKey(hexBytes) { KeyId = "hex" });

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.RequireHttpsMetadata = false; // dev: allow http for local testing
        o.SaveToken = true;

        o.TokenValidationParameters = new TokenValidationParameters
        {

            ValidateIssuerSigningKey = true,
            IssuerSigningKeyResolver = (token, securityToken, kid, tvp) => keys,


            ValidateIssuer = false,
            ValidateAudience = false,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        // Logs úteis
        o.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = ctx =>
            {
                Console.WriteLine($"[JWT FAIL] {ctx.Exception.GetType().Name}: {ctx.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = ctx =>
            {
                var email = ctx.Principal?.FindFirst("email")?.Value
                            ?? ctx.Principal?.FindFirst("unique_name")?.Value;
                Console.WriteLine($"[JWT OK] email={email} | keys={string.Join(",", keys.OfType<SymmetricSecurityKey>().Select(k => k.KeyId))}");
                return Task.CompletedTask;
            },
            OnChallenge = ctx =>
            {
                Console.WriteLine($"[JWT CHALLENGE] error={ctx.Error} desc={ctx.ErrorDescription}");
                return Task.CompletedTask;
            }
        };
    });

// Authorization
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.IncludeXmlComments(GetXmlCommentsPath(), includeControllerXmlComments: true);
});

var app = builder.Build();

// Middleware pipeline

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "AtendimentoSemPapel.WebApi");
    c.RoutePrefix = "swagger";
});

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// CORS antes de Auth
app.UseCors(Cors_Constantes.NOME_CORS_POLICY);

// Autenticação e Autorização
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();

#region Métodos privados

static string GetXmlCommentsPath()
{
    var basePath = AppContext.BaseDirectory;
    var assemblyName = Assembly.GetEntryAssembly()!.GetName().Name;
    var fileName = Path.GetFileName(assemblyName + ".xml");
    return Path.Combine(basePath, fileName);
}

#endregion
