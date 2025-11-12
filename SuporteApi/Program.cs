using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SuporteApi.Data;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Configuração do contexto do banco de dados
builder.Services.AddDbContext<SuporteContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoPadrao")));

// Configuração do JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("SecretKey não configurada");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// CORS liberado para clientes locais e rede
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClients", policy =>
    {
        policy.SetIsOriginAllowed(origin => true) // Permite qualquer origem
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Permite credenciais (cookies, headers de autenticação)
    });
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Suporte API",
        Version = "v1",
        Description = "API para gerenciamento de chamados de suporte técnico"
    });
    
    // Configuração do JWT no Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header usando o esquema Bearer. Exemplo: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
    
    // Comentado para evitar erro se o XML não existir
    // var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    // var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    // c.IncludeXmlComments(xmlPath);
});

// Injeção de dependência dos repositórios e serviços
builder.Services.AddScoped<SuporteApi.Repositorios.IUsuarioRepositorio, SuporteApi.Repositorios.UsuarioRepositorio>();
builder.Services.AddScoped<SuporteApi.Repositorios.IChamadoRepositorio, SuporteApi.Repositorios.ChamadoRepositorio>();
builder.Services.AddScoped<SuporteApi.Repositorios.IComentarioRepositorio, SuporteApi.Repositorios.ComentarioRepositorio>();
builder.Services.AddScoped<SuporteApi.Servicos.AuthServico>();
builder.Services.AddScoped<SuporteApi.Servicos.ChamadoServico>();
builder.Services.AddScoped<SuporteApi.Servicos.ComentarioServico>();

var app = builder.Build();

// Configure the HTTP request pipeline

// Swagger disponível em todos os ambientes
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Suporte API v1");
});

// IMPORTANTE: CORS deve vir ANTES de Authentication e Authorization
app.UseCors("AllowClients");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Criação dos usuários padrão na inicialização
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SuporteContext>();
    
    // FORÇAR reset de senhas com SQL direto
    try
    {
        // 🧹 LIMPEZA TOTAL - Deletar TODOS os usuários que não sejam os 3 padrões
        await context.Database.ExecuteSqlRawAsync(@"
            DELETE FROM Usuarios 
            WHERE Email NOT IN ('gestor@pim.local', 'tecnico@pim.local', 'usuario@pim.local')
        ");
        Console.WriteLine("🧹 Banco limpo - removidos usuários lixo");
        
        await context.Database.ExecuteSqlRawAsync("UPDATE Usuarios SET Ativo = 1 WHERE Ativo = 0 OR Ativo IS NULL");
        
        // CONVERTER ADMIN PARA GESTOR (unificar perfil gerencial)
        await context.Database.ExecuteSqlRawAsync(@"
            UPDATE Usuarios SET Role = 'Gestor' WHERE Role = 'Admin'
        ");
        
        // DELETAR USUÁRIO ALUNO/ADMIN - Manter apenas 3 perfis: Gestor, Tecnico, User
        await context.Database.ExecuteSqlRawAsync(@"
            DELETE FROM Usuarios WHERE Email = 'admin@pim.local';
            DELETE FROM Usuarios WHERE Email = 'aluno@pim.local';
        ");
        
        // RESETAR SENHAS COM HASHES CORRETOS - Apenas 3 usuários padrão
        var hashGestor = HashPassword("Gestor@123");
        var hashTecnico = HashPassword("Tecnico@123");
        var hashUsuario = HashPassword("Usuario@123");
        
        await context.Database.ExecuteSqlRawAsync($@"
            UPDATE Usuarios SET PasswordHash = '{hashGestor}' WHERE Email = 'gestor@pim.local';
            UPDATE Usuarios SET PasswordHash = '{hashTecnico}' WHERE Email = 'tecnico@pim.local';
            UPDATE Usuarios SET PasswordHash = '{hashUsuario}' WHERE Email = 'usuario@pim.local';
        ");
        
        Console.WriteLine("✅ Sistema com 3 perfis: Gestor, Técnico, Usuário");
        Console.WriteLine($"   Hash Gestor: {hashGestor}");
        Console.WriteLine($"   Hash Técnico: {hashTecnico}");
        Console.WriteLine($"   Hash Usuário: {hashUsuario}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Aviso ao atualizar usuários: {ex.Message}");
    }
    
    // Inserir usuário Gestor se não existir
    try
    {
        var gestorExists = await context.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'gestor@pim.local')
            BEGIN
                INSERT INTO Usuarios (Nome, Email, PasswordHash, Role, CriadoEm, Ativo)
                VALUES ('Gestor de TI', 'gestor@pim.local', '" + HashPassword("Gestor@123") + @"', 'Gestor', GETDATE(), 1)
            END
        ");
        Console.WriteLine("✅ Usuário Gestor verificado/criado");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Aviso ao criar Gestor: {ex.Message}");
    }
    
    // Inserir usuário Técnico se não existir
    try
    {
        var tecnicoExists = await context.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'tecnico@pim.local')
            BEGIN
                INSERT INTO Usuarios (Nome, Email, PasswordHash, Role, CriadoEm, Ativo)
                VALUES ('Técnico de Suporte', 'tecnico@pim.local', '" + HashPassword("Tecnico@123") + @"', 'Tecnico', GETDATE(), 1)
            END
        ");
        Console.WriteLine("✅ Usuário Técnico verificado/criado");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Aviso ao criar Técnico: {ex.Message}");
    }
    
    // Inserir usuário padrão se não existir
    try
    {
        var userExists = await context.Database.ExecuteSqlRawAsync(@"
            IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'usuario@pim.local')
            BEGIN
                INSERT INTO Usuarios (Nome, Email, PasswordHash, Role, CriadoEm, Ativo)
                VALUES ('Usuário Padrão', 'usuario@pim.local', '" + HashPassword("Usuario@123") + @"', 'User', GETDATE(), 1)
            END
        ");
        Console.WriteLine("✅ Usuário padrão verificado/criado");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Aviso ao criar Usuário: {ex.Message}");
    }
    
    var usuarioRepo = scope.ServiceProvider.GetRequiredService<SuporteApi.Repositorios.IUsuarioRepositorio>();
    var usuarios = await usuarioRepo.ObterTodosAsync();
    
    // Lógica simplificada - apenas verificação, criação feita via SQL acima
    Console.WriteLine($"📊 Total de usuários no sistema: {usuarios.Count()}");
    foreach (var u in usuarios)
    {
        Console.WriteLine($"   - {u.Nome} ({u.Email}) - {u.Role}");
    }
    
    // Criar chamados de teste se não existirem
    var chamadosExistentes = await context.Chamados.CountAsync();
    if (chamadosExistentes == 0)
    {
        Console.WriteLine("🎫 Criando chamados de teste...");
        var chamadosTeste = new[]
        {
            new SuporteApi.Models.Chamado
            {
                Titulo = "Problema com email corporativo",
                Descricao = "Não consigo acessar meu email desde ontem pela manhã",
                Categoria = "Email",
                Prioridade = "Alta",
                Status = "Aberto",
                EmailSolicitante = "usuario@pim.local",
                CriadoEm = DateTime.Now.AddDays(-5)
            },
            new SuporteApi.Models.Chamado
            {
                Titulo = "Instalação de software",
                Descricao = "Preciso instalar o Adobe Acrobat para trabalhar com PDFs",
                Categoria = "Sistema",
                Prioridade = "Media",
                Status = "EmAndamento",
                EmailSolicitante = "usuario@pim.local",
                CriadoEm = DateTime.Now.AddDays(-3)
            },
            new SuporteApi.Models.Chamado
            {
                Titulo = "Computador lento",
                Descricao = "Meu computador está muito lento, demora para abrir programas",
                Categoria = "Hardware",
                Prioridade = "Media",
                Status = "Aberto",
                EmailSolicitante = "gestor@pim.local",
                CriadoEm = DateTime.Now.AddDays(-2)
            },
            new SuporteApi.Models.Chamado
            {
                Titulo = "Senha expirada",
                Descricao = "Minha senha do sistema expirou e preciso resetar",
                Categoria = "Acesso",
                Prioridade = "Alta",
                Status = "Resolvido",
                EmailSolicitante = "tecnico@pim.local",
                CriadoEm = DateTime.Now.AddDays(-7),
                FechadoEm = DateTime.Now.AddDays(-6)
            },
            new SuporteApi.Models.Chamado
            {
                Titulo = "Impressora não funciona",
                Descricao = "A impressora do setor está apresentando erro de papel",
                Categoria = "Hardware",
                Prioridade = "Baixa",
                Status = "EmAndamento",
                EmailSolicitante = "usuario@pim.local",
                CriadoEm = DateTime.Now.AddDays(-1)
            },
            new SuporteApi.Models.Chamado
            {
                Titulo = "VPN não conecta",
                Descricao = "Tentando trabalhar de casa mas a VPN não está conectando",
                Categoria = "Rede",
                Prioridade = "Alta",
                Status = "Aberto",
                EmailSolicitante = "gestor@pim.local",
                CriadoEm = DateTime.Now.AddHours(-5)
            }
        };
        
        context.Chamados.AddRange(chamadosTeste);
        await context.SaveChangesAsync();
        Console.WriteLine($"✅ {chamadosTeste.Length} chamados de teste criados!");
    }
    else
    {
        Console.WriteLine($"📋 {chamadosExistentes} chamados já existem no sistema");
    }
}


string HashPassword(string password)

{

    using var sha256 = System.Security.Cryptography.SHA256.Create();

    var bytes = System.Text.Encoding.UTF8.GetBytes(password);

    var hash = sha256.ComputeHash(bytes);

    return Convert.ToBase64String(hash);

}


app.Run();
