# 🎯 Sistema de Suporte Técnico - Documentação Completa

![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%209.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12.0-239120?style=for-the-badge&logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server)
![License](https://img.shields.io/badge/License-Academic-blue?style=for-the-badge)

## 📋 Índice

- [Visão Geral](#-visão-geral)
- [Arquitetura](#-arquitetura)
- [Tecnologias](#-tecnologias)
- [Funcionalidades](#-funcionalidades)
- [Instalação e Configuração](#-instalação-e-configuração)
- [Guia de Uso](#-guia-de-uso)
- [API Documentation](#-api-documentation)
- [Segurança](#-segurança)
- [Inteligência Artificial](#-inteligência-artificial)
- [Troubleshooting](#-troubleshooting)
- [Roadmap](#-roadmap)
- [Contribuindo](#-contribuindo)
- [Licença](#-licença)

---

## 🎯 Visão Geral

O **Sistema de Suporte Técnico** é uma plataforma completa e moderna de gestão de chamados de TI desenvolvida em .NET, projetada para centralizar, organizar e otimizar o atendimento técnico em organizações de qualquer porte.

### 🌟 Principais Diferenciais

- ✅ **Multi-plataforma**: 4 clientes diferentes (API, Web, Mobile, Desktop)
- ✅ **Inteligência Artificial**: Abertura automática de chamados via chat com GPT-4o-mini
- ✅ **Segurança Robusta**: Autenticação JWT com controle de acesso por perfis
- ✅ **Relatórios Avançados**: Exportação em PDF e Excel
- ✅ **Arquitetura Moderna**: Clean Architecture com Repository Pattern
- ✅ **Documentação Completa**: Swagger/OpenAPI integrado
- ✅ **Produtividade**: Interface intuitiva e responsiva

### 📊 Estatísticas do Projeto

```
📁 4 Projetos Integrados
👥 3 Perfis de Usuário (Gestor, Técnico, Usuário)
🎫 Sistema Completo de Tickets
💬 Chat com IA Integrado
📈 Relatórios Gerenciais
🔐 Segurança Enterprise
```

---

## 🏗️ Arquitetura

### Estrutura de Projetos

```
SistemaSuporteTI/
│
├── 📦 SuporteApi/                    # Backend - API REST (.NET 8.0)
│   ├── Controllers/                  # Endpoints HTTP
│   ├── Models/                       # Entidades de Domínio
│   ├── Data/                         # DbContext (EF Core)
│   ├── Repositorios/                 # Camada de Acesso a Dados
│   ├── Servicos/                     # Lógica de Negócio
│   ├── Migrations/                   # Migrações do Banco
│   └── appsettings.json              # Configurações
│
├── 🌐 SuporteAspNetCliente/          # Cliente Web MVC (.NET 9.0)
│   ├── Controllers/                  # Controladores MVC
│   ├── Views/                        # Views Razor
│   ├── Services/                     # Serviços de Integração
│   └── wwwroot/                      # Assets estáticos
│
├── 📱 SuporteMobileCliente/          # Cliente Mobile - Blazor WASM (.NET 8.0)
│   ├── Pages/                        # Páginas Blazor
│   ├── Services/                     # Serviços
│   ├── Components/                   # Componentes Reutilizáveis
│   └── wwwroot/                      # Assets
│
└── 🖥️ SuporteWpfCliente/            # Cliente Desktop - WPF (.NET 9.0)
    ├── Windows/                      # Janelas XAML
    ├── Services/                     # Serviços
    ├── Models/                       # Modelos
    └── Resources/                    # Recursos
```

### Fluxo de Comunicação

```mermaid
graph TD
    A[Cliente Web] -->|HTTP + JWT| E[API REST]
    B[Cliente Mobile] -->|HTTP + JWT| E
    C[Cliente Desktop] -->|HTTP + JWT| E
    E -->|EF Core| F[(SQL Server)]
    E -->|HTTP| G[OpenAI GPT-4o-mini]
    G -->|Análise IA| E
```

### Camadas da Aplicação

1. **Apresentação**: MVC, Blazor, WPF
2. **API**: Controllers, DTOs
3. **Serviços**: Lógica de Negócio
4. **Repositórios**: Acesso a Dados
5. **Domínio**: Entidades, Modelos
6. **Infraestrutura**: DbContext, Migrations

---

## 🚀 Tecnologias

### Backend

| Tecnologia | Versão | Uso |
|------------|--------|-----|
| **.NET** | 8.0 / 9.0 | Framework principal |
| **C#** | 12.0 | Linguagem |
| **ASP.NET Core** | 8.0 | API REST |
| **Entity Framework Core** | 9.0 | ORM |
| **SQL Server** | 2022 | Banco de dados |
| **JWT** | - | Autenticação |
| **Swagger/OpenAPI** | 6.8 | Documentação API |
| **QuestPDF** | 2024.10.3 | Geração de PDF |
| **ClosedXML** | 0.104.2 | Geração de Excel |
| **OpenAI API** | - | Inteligência Artificial |

### Frontend

| Tecnologia | Uso |
|------------|-----|
| **ASP.NET MVC** | Cliente Web |
| **Razor Pages** | Views dinâmicas |
| **Blazor WebAssembly** | Cliente Mobile (SPA) |
| **WPF (XAML)** | Cliente Desktop |
| **Bootstrap 5** | UI/UX responsivo |
| **jQuery** | Interatividade |
| **Chart.js** | Gráficos (planejado) |

### Ferramentas de Desenvolvimento

- Visual Studio 2022 Community/Professional
- VS Code + C# Extension
- SQL Server Management Studio (SSMS)
- Postman (testes de API)
- Git + GitHub

---

## ⚡ Funcionalidades

### 🎫 Gestão de Chamados

- ✅ Abertura de chamados com categorização automática
- ✅ Acompanhamento em tempo real do status
- ✅ Sistema de prioridades (Baixa, Média, Alta, Urgente, Crítica)
- ✅ Estados bem definidos (Aberto → EmAndamento → Resolvido → Fechado)
- ✅ Histórico completo com comentários
- ✅ Atribuição automática por perfil
- ✅ Filtros avançados (status, prioridade, categoria, período)
- ✅ Busca textual

### 💬 Chat com Inteligência Artificial

- 🤖 Análise automática de problemas via GPT-4o-mini
- 🎯 Criação inteligente de chamados por linguagem natural
- 📊 Classificação automática (categoria, prioridade)
- 💡 Sugestões de solução
- 🔄 Fallback heurístico para operação offline

### 👥 Gestão de Usuários

- 👤 3 perfis com permissões diferenciadas:
  - **Gestor**: Acesso total, relatórios, gestão de usuários
  - **Técnico**: Atendimento, resolução, visualização de todos chamados
  - **Usuário**: Abertura e acompanhamento de seus chamados
- 🔐 Autenticação segura com JWT
- ✅ Ativação/desativação de contas
- 📧 Identificação por e-mail
- 🔒 Hash de senhas (SHA-256)

### 📈 Relatórios e Análises

- 📄 Exportação em PDF profissional
- 📊 Exportação em Excel (.xlsx)
- 📅 Filtros por período (data início/fim)
- 📉 Estatísticas por status
- 📌 Métricas de performance (planejado)
- 📊 Dashboard com indicadores

### 🔔 Notificações (Planejado)

- 📧 E-mail de abertura de chamado
- 🔔 Alertas de mudança de status
- ⏰ Lembretes de SLA
- 📱 Push notifications (mobile)

---

## 🛠️ Instalação e Configuração

### Pré-requisitos

Antes de começar, certifique-se de ter instalado:

- ✅ Windows 10/11 (ou Linux/MacOS com ajustes)
- ✅ [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
- ✅ [.NET SDK 9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
- ✅ [SQL Server 2019+](https://www.microsoft.com/sql-server/sql-server-downloads) (Express ou LocalDB)
- ✅ [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)
- ⭐ [Chave OpenAI API](https://platform.openai.com/api-keys) (opcional, para chat com IA)

### Passo 1: Clonar o Repositório

```bash
git clone https://github.com/seu-usuario/sistema-suporte-ti.git
cd sistema-suporte-ti/SistemaSuporteTI
```

### Passo 2: Configurar a API

1. **Copiar o arquivo de exemplo:**

```bash
cd SuporteApi
copy appsettings.example.json appsettings.json
```

2. **Editar `appsettings.json` com suas configurações:**

```json
{
  "ConnectionStrings": {
    "ConexaoPadrao": "Server=localhost\\SQLEXPRESS;Database=SuporteDb;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
  },
  "JwtSettings": {
    "SecretKey": "SuaChaveSecretaMuitoLongaESeguraComMinimode32Caracteres",
    "Issuer": "SuporteApi",
    "Audience": "SuporteClientes",
    "ExpirationMinutes": 480
  },
  "OpenAi": {
    "ApiKey": "sk-proj-SEU_TOKEN_OPENAI_AQUI"
  },
  "AllowedHosts": "*"
}
```

⚠️ **IMPORTANTE**: Nunca commite o arquivo `appsettings.json` com dados reais! Use o `.env.example` como referência.

2. **Ajustar a Connection String:**
   - Se usar **SQL Server Express**: `Server=localhost\\SQLEXPRESS`
   - Se usar **LocalDB**: `Server=(localdb)\\mssqllocaldb`
   - Se usar **SQL Server completo**: `Server=localhost`

3. **Criar o Banco de Dados:**

```bash
cd SuporteApi
dotnet restore
dotnet ef database update
```

Isso criará o banco `SuporteDb` e aplicará todas as migrations.

### Passo 3: Executar a API

```bash
cd SuporteApi
dotnet run
```

A API estará disponível em:
- **HTTP**: http://0.0.0.0:5080
- **Swagger**: http://localhost:5080/swagger

### Passo 4: Executar os Clientes

#### Cliente Web (ASP.NET MVC)

```bash
cd SuporteAspNetCliente
dotnet run
```

Acesse: http://localhost:5081

#### Cliente Mobile (Blazor WASM)

```bash
cd SuporteMobileCliente
dotnet run
```

Acesse: http://localhost:5000

#### Cliente Desktop (WPF)

```bash
cd SuporteWpfCliente
dotnet run
```

A janela será aberta automaticamente.

### Passo 5: Usuários Padrão

O sistema cria automaticamente 3 usuários na primeira execução:

| Perfil | E-mail | Senha | Permissões |
|--------|--------|-------|-----------|
| **Gestor** | `gestor@pim.local` | `Gestor@123` | Acesso total |
| **Técnico** | `tecnico@pim.local` | `Tecnico@123` | Atendimento |
| **Usuário** | `usuario@pim.local` | `Usuario@123` | Abertura de chamados |

---

## 📖 Guia de Uso

### Para Usuários Finais

1. **Login**: Acesse qualquer cliente e faça login com suas credenciais
2. **Abrir Chamado**: 
   - Via formulário: Preencha título, descrição, categoria, prioridade
   - Via chat: Descreva seu problema em linguagem natural
3. **Acompanhar**: Veja o status e adicione comentários
4. **Receber Atendimento**: Técnicos irão atender e resolver

### Para Técnicos

1. **Dashboard**: Visualize todos os chamados pendentes
2. **Iniciar Atendimento**: Mude status para "EmAndamento"
3. **Adicionar Comentários**: Mantenha histórico de ações
4. **Resolver**: Marque como "Resolvido" após solução

### Para Gestores

1. **Monitoramento**: Acesse dashboard com estatísticas
2. **Relatórios**: Gere PDF/Excel por período
3. **Gestão de Usuários**: Crie, edite, ative/desative contas
4. **Fechar Chamados**: Confirme resolução definitiva

---

## 📚 API Documentation

### Endpoints Principais

#### 🔐 Autenticação

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "gestor@pim.local",
  "password": "Gestor@123"
}

Response 200:
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "role": "Gestor"
}
```

#### 🎫 Chamados

```http
GET /api/chamados
Authorization: Bearer {token}

Query Parameters:
- status: Aberto | EmAndamento | Resolvido | Fechado
- prioridade: Baixa | Media | Alta | Urgente | Crítica
```

```http
POST /api/chamados
Authorization: Bearer {token}
Content-Type: application/json

{
  "titulo": "Computador não liga",
  "descricao": "Computador da sala 201 não está ligando",
  "categoria": "Hardware",
  "prioridade": "Alta"
}
```

```http
PATCH /api/chamados/{id}/iniciar
Authorization: Bearer {token}
```

```http
PATCH /api/chamados/{id}/resolver
Authorization: Bearer {token}
```

```http
PATCH /api/chamados/{id}/fechar
Authorization: Bearer {token}
```

#### 💬 Chat com IA

```http
POST /api/chat
Authorization: Bearer {token}
Content-Type: application/json

{
  "mensagem": "Meu computador está muito lento e travando"
}

Response 200:
{
  "resposta": "Identifiquei um problema de performance...",
  "chamadoCriado": true,
  "chamadoId": 123
}
```

#### 📊 Relatórios

```http
GET /api/relatorios/exportar-pdf?dataInicio=2025-01-01&dataFim=2025-12-31
Authorization: Bearer {token}

Response: application/pdf
```

```http
GET /api/relatorios/exportar-excel?dataInicio=2025-01-01&dataFim=2025-12-31
Authorization: Bearer {token}

Response: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet
```

### Swagger UI

Acesse a documentação interativa completa em:
**http://localhost:5080/swagger**

---

## 🔒 Segurança

### Autenticação JWT

- **Algoritmo**: HS256
- **Duração**: Configurável (padrão: 480 minutos)
- **Claims**: Email, Nome, Role
- **Validação**: Issuer, Audience, Lifetime, Signature

### Autorização por Perfil

```csharp
[Authorize(Roles = "Gestor")]          // Apenas Gestores
[Authorize(Roles = "Gestor,Tecnico")]  // Gestores e Técnicos
[Authorize]                            // Qualquer autenticado
```

### Proteções Implementadas

- ✅ CORS configurado
- ✅ JWT com validação de assinatura
- ✅ Hash de senhas (SHA-256)
- ✅ Validação de entrada (ModelState)
- ✅ Proteção contra autoexclusão (usuários)
- ✅ Filtros de autorização por perfil

### ⚠️ Limitações Conhecidas

- ❌ Hash SHA-256 sem salt (recomenda-se bcrypt/Argon2)
- ❌ Sem rate limiting (risco de força bruta)
- ❌ Sem blacklist de tokens
- ❌ Logs básicos (Console.WriteLine)
- ❌ Sem criptografia de dados em repouso

### 🔐 Recomendações de Produção

1. **Migrar para bcrypt/Argon2** com salt único por usuário
2. **Implementar rate limiting** (ASP.NET Core Rate Limiting)
3. **Adicionar logging estruturado** (Serilog/NLog)
4. **Habilitar HTTPS** em produção
5. **Implementar refresh tokens**
6. **Adicionar auditoria completa**
7. **Configurar CORS restritivo**
8. **Usar Azure Key Vault** para segredos

---

## 🤖 Inteligência Artificial

### Como Funciona

O sistema integra-se com a API do OpenAI (GPT-4o-mini) para:

1. **Análise de Mensagens**: Detecta automaticamente problemas técnicos
2. **Extração de Informações**: Identifica título, descrição, categoria, prioridade
3. **Criação Automática**: Abre chamados sem intervenção manual
4. **Classificação Inteligente**: Categoriza e prioriza com precisão

### Fluxo de Abertura Automática

```mermaid
sequenceDiagram
    participant U as Usuário
    participant C as ChatController
    participant AI as OpenAI GPT-4o-mini
    participant S as ChamadoServico
    participant DB as Database

    U->>C: "Meu computador está muito lento"
    C->>C: Detecta palavras-chave
    C->>AI: Envia prompt estruturado
    AI->>C: Retorna JSON {titulo, descricao, categoria, prioridade}
    C->>S: Cria chamado
    S->>DB: Salva chamado
    DB->>S: Retorna ID
    S->>C: Confirmação
    C->>U: "Chamado #123 criado automaticamente"
```

### Configuração da IA

```json
{
  "OpenAi": {
    "ApiKey": "sk-proj-...",
    "Model": "gpt-4o-mini",
    "MaxTokens": 500,
    "Temperature": 0.7
  }
}
```

### Categorias Suportadas

- 🖥️ Hardware
- 💾 Software
- 🌐 Rede
- 📧 Email
- 🔐 Acesso
- 🖨️ Impressora
- ⚙️ Sistema

### Fallback Heurístico

Se a IA falhar ou não estiver disponível:

```csharp
// Detecção por palavras-chave
if (mensagem.Contains("rede", "internet", "wifi"))
    categoria = "Rede";
else if (mensagem.Contains("impressora"))
    categoria = "Impressora";
// ... etc
```

### Custos Estimados

- **Modelo**: gpt-4o-mini
- **Custo por 1M tokens**: ~$0.15 (input) + ~$0.60 (output)
- **Média por chamado**: 200 tokens = $0.00015
- **Estimativa mensal** (1000 chamados): ~$0.15

---

## 🐛 Troubleshooting

### Problemas Comuns

#### 1. Erro ao conectar ao SQL Server

**Erro:**
```
SqlException: Cannot open database "SuporteDb"
```

**Solução:**
```bash
# Verifique se o SQL Server está rodando
services.msc  # Procure por "SQL Server"

# Teste a conexão
sqlcmd -S localhost\SQLEXPRESS -E

# Recrie o banco
dotnet ef database drop --force
dotnet ef database update
```

#### 2. Erro "No 'Access-Control-Allow-Origin'"

**Erro:**
```
CORS policy: No 'Access-Control-Allow-Origin' header
```

**Solução:**
- Verifique se a API está rodando
- Confirme a configuração de CORS em `Program.cs`:
```csharp
app.UseCors("AllowClients");  // Deve vir ANTES de UseAuthentication
```

#### 3. Token JWT inválido

**Erro:**
```
401 Unauthorized
```

**Solução:**
- Faça login novamente para obter novo token
- Verifique se o token está sendo enviado no header:
```http
Authorization: Bearer {seu_token}
```
- Confirme que `SecretKey` é a mesma no servidor e cliente

#### 4. IA não está funcionando

**Erro:**
```
❌ Erro ao chamar IA: 401 Unauthorized
```

**Solução:**
- Verifique a chave da OpenAI em `appsettings.json`
- Confirme que a chave é válida: https://platform.openai.com/api-keys
- Verifique se há créditos disponíveis na conta

#### 5. Migrations falhando

**Erro:**
```
There is already an object named 'Usuarios' in the database
```

**Solução:**
```bash
# Limpar migrations
dotnet ef database drop --force

# Recriar
dotnet ef migrations remove
dotnet ef migrations add Inicial
dotnet ef database update
```

### Logs e Diagnósticos

#### Habilitar logs detalhados

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Debug",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  }
}
```

#### Verificar status da API

```bash
curl http://localhost:5080/api/chamados -H "Authorization: Bearer TOKEN"
```

---

## 🗺️ Roadmap

### Versão 2.0 (Q1 2026)

- [ ] **Testes Automatizados**
  - [ ] Testes unitários (xUnit)
  - [ ] Testes de integração
  - [ ] Cobertura mínima de 80%

- [ ] **Segurança Avançada**
  - [ ] Migração para bcrypt/Argon2
  - [ ] Rate limiting
  - [ ] Refresh tokens
  - [ ] Two-factor authentication (2FA)

- [ ] **Notificações**
  - [ ] E-mail (SendGrid/SMTP)
  - [ ] Push notifications (SignalR)
  - [ ] SMS (Twilio)

### Versão 2.1 (Q2 2026)

- [ ] **Dashboard Avançado**
  - [ ] Gráficos interativos (Chart.js)
  - [ ] Métricas em tempo real
  - [ ] Indicadores de SLA

- [ ] **Integrações**
  - [ ] Microsoft Teams
  - [ ] Slack
  - [ ] Jira
  - [ ] ServiceNow

- [ ] **Mobile Nativo**
  - [ ] App iOS (Swift)
  - [ ] App Android (Kotlin)

### Versão 3.0 (Q3 2026)

- [ ] **Microserviços**
  - [ ] Separação de serviços
  - [ ] API Gateway
  - [ ] Event-driven architecture

- [ ] **DevOps**
  - [ ] CI/CD completo
  - [ ] Docker/Kubernetes
  - [ ] Monitoramento (Application Insights)

- [ ] **LGPD/Compliance**
  - [ ] Anonimização de dados
  - [ ] Política de retenção
  - [ ] Auditoria completa

---

## 🤝 Contribuindo

Contribuições são bem-vindas! Para contribuir:

### 1. Fork o Projeto

```bash
git clone https://github.com/seu-usuario/sistema-suporte-ti.git
```

### 2. Crie uma Branch

```bash
git checkout -b feature/minha-funcionalidade
```

### 3. Commit suas Mudanças

```bash
git commit -m "feat: adiciona funcionalidade X"
```

Seguimos o padrão [Conventional Commits](https://www.conventionalcommits.org/):
- `feat:` Nova funcionalidade
- `fix:` Correção de bug
- `docs:` Documentação
- `style:` Formatação
- `refactor:` Refatoração
- `test:` Testes
- `chore:` Manutenção

### 4. Push e Pull Request

```bash
git push origin feature/minha-funcionalidade
```

Abra um Pull Request descrevendo suas mudanças.

### Código de Conduta

- Seja respeitoso e profissional
- Teste antes de submeter
- Documente mudanças significativas
- Siga os padrões de código C#

---

## 📞 Suporte e Contato

### Reportar Bugs

Abra uma [Issue no GitHub](../../issues) com:
- Descrição detalhada do problema
- Passos para reproduzir
- Versão do .NET e SO
- Logs relevantes

Veja [SECURITY.md](SECURITY.md) para reportar vulnerabilidades de segurança.

### Solicitar Funcionalidades

Use o template de [Feature Request](../../issues/new) ou abra uma [Discussion](../../discussions)

### Documentação Adicional

- 📖 [Manual do Usuário](./docs/MANUAL_USUARIO.md)
- 🤝 [Guia de Contribuição](./CONTRIBUTING.md)
- 🔒 [Política de Segurança](./SECURITY.md)
- 📝 [Changelog](./CHANGELOG.md)
- � [Documentação Técnica](./DOCUMENTACAO.md)

---

## 📄 Licença

Este projeto está licenciado sob a Licença MIT - veja o arquivo [LICENSE](LICENSE) para detalhes.

### Uso Acadêmico

Este projeto foi desenvolvido como parte do **Projeto Integrado Multidisciplinar (PIM)** do curso de **Análise e Desenvolvimento de Sistemas**.

**Finalidade**: Educacional  
**Ano**: 2025

### Termos de Uso

- ✅ Uso para fins educacionais e pessoais
- ✅ Modificação e distribuição com créditos
- ✅ Contribuições são bem-vindas
- ⚠️ Uso comercial: permitido sob os termos da MIT License
- ❌ Remoção de créditos do autor original

---

## 🙏 Agradecimentos

- **Microsoft**: Pela plataforma .NET e ferramentas gratuitas para estudantes
- **OpenAI**: Pela API GPT-4o-mini
- **Comunidade .NET**: Pelos pacotes NuGet utilizados
- **Professores e Orientadores**: Pelo suporte e feedback

---

## 📊 Status do Projeto

![Build](https://img.shields.io/badge/build-passing-brightgreen)
![Coverage](https://img.shields.io/badge/coverage-0%25-red)
![Version](https://img.shields.io/badge/version-1.0.0-blue)
![Last Commit](https://img.shields.io/badge/last%20commit-november%202025-orange)

**Última Atualização**: 11 de Novembro de 2025

---

<div align="center">

### ⭐ Se este projeto foi útil, considere dar uma estrela!

**Desenvolvido com ❤️ usando .NET**

[⬆ Voltar ao topo](#-sistema-de-suporte-técnico---documentação-completa)

</div>
