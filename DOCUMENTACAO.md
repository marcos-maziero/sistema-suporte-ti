# SistemaSuporteTI – Documentação Técnica

## 1. VISÃO GERAL

**SistemaSuporteTI** é uma plataforma integrada de gestão de chamados de suporte técnico desenvolvida em C#/.NET, composta por uma API REST centralizada e três clientes distintos (Web MVC, Blazor WebAssembly e WPF Desktop). O sistema gerencia o ciclo completo de chamados (abertura, acompanhamento, resolução, fechamento), com controle de acesso por perfis, persistência em SQL Server via Entity Framework Core, geração de relatórios em PDF/Excel e abertura automática de chamados via chat com Inteligência Artificial (OpenAI GPT-4o-mini).

**Objetivos principais:**
- Centralizar o registro e acompanhamento de solicitações de TI
- Padronizar o fluxo de atendimento com estados definidos
- Oferecer múltiplos canais de acesso (Web, Mobile, Desktop)
- Automatizar triagem inicial com IA
- Gerar relatórios gerenciais consolidados

---

## 2. ARQUITETURA

### 2.1 Estrutura de Projetos

```
SistemaSuporteTI/
├── SuporteApi/                    # API REST (ASP.NET Core, .NET 8.0)
│   ├── Controllers/               # Endpoints HTTP
│   ├── Models/                    # Entidades de domínio
│   ├── Data/                      # DbContext (EF Core)
│   ├── Repositorios/              # Acesso a dados
│   ├── Servicos/                  # Lógica de negócio
│   ├── Migrations/                # Migração inicial
│   └── appsettings.json           # Configuração (ConnectionString, JWT, OpenAI)
├── SuporteAspNetCliente/          # Cliente Web MVC (.NET 9.0)
│   ├── Controllers/
│   ├── Views/
│   └── Services/
├── SuporteMobileCliente/          # Cliente Blazor WebAssembly (.NET 8.0)
│   ├── Pages/
│   ├── Services/
│   └── wwwroot/
└── SuporteWpfCliente/             # Cliente Desktop WPF (.NET 9.0-windows)
    ├── Windows/                   # Janelas XAML
    └── Services/
```

### 2.2 Fluxo de Comunicação

```
Clientes (MVC/Blazor/WPF) 
    ↓ HTTP/JSON + JWT
API (SuporteApi)
    ↓ EF Core
SQL Server (SuporteDb)

API → OpenAI (GPT-4o-mini) para análise de chat
```

**Tecnologias chave:**
- **Backend:** ASP.NET Core Web API, EF Core, SQL Server
- **Frontend:** ASP.NET MVC (Razor), Blazor WebAssembly, WPF (XAML)
- **Autenticação:** JWT (JSON Web Token) com roles
- **Relatórios:** QuestPDF (PDF), ClosedXML (Excel)
- **IA:** OpenAI API (modelo gpt-4o-mini)
- **Documentação:** Swagger/OpenAPI (Swashbuckle.AspNetCore)

---

## 3. MODELO DE DADOS

### 3.1 Entidades

#### Usuario
| Campo         | Tipo     | Descrição                                    |
|---------------|----------|----------------------------------------------|
| Id            | int (PK) | Identificador único                          |
| Nome          | string   | Nome completo do usuário                     |
| Email         | string   | Email (usado para login e identificação)     |
| PasswordHash  | string   | Hash SHA256 da senha                         |
| Role          | string   | Perfil: "Gestor", "Tecnico" ou "User"        |
| CriadoEm      | DateTime | Data de criação do registro                  |

#### Chamado
| Campo            | Tipo         | Descrição                                 |
|------------------|--------------|-------------------------------------------|
| Id               | int (PK)     | Identificador único                       |
| Titulo           | string       | Resumo do problema                        |
| Descricao        | string       | Detalhamento completo                     |
| Categoria        | string       | Ex: Hardware, Software, Rede, Email, etc. |
| Prioridade       | string       | Baixa, Media, Alta, Urgente, Crítica      |
| Status           | string       | Aberto, EmAndamento, Resolvido, Fechado   |
| EmailSolicitante | string       | Email do usuário que abriu                |
| CriadoEm         | DateTime     | Data/hora de abertura                     |
| FechadoEm        | DateTime?    | Data/hora de fechamento definitivo        |

#### Comentario
| Campo      | Tipo     | Descrição                              |
|------------|----------|----------------------------------------|
| Id         | int (PK) | Identificador único                    |
| ChamadoId  | int (FK) | Referência ao chamado (CASCADE DELETE) |
| EmailAutor | string   | Email de quem escreveu                 |
| Mensagem   | string   | Conteúdo textual                       |
| CriadoEm   | DateTime | Data/hora do comentário                |

### 3.2 Relacionamentos

- **Chamado → Comentario:** 1:N (um chamado pode ter vários comentários)
- **Usuario ↔ Chamado/Comentario:** vínculo lógico por e-mail (sem FK direta)

---

## 4. MÓDULOS DA API

### 4.1 AuthController
**Rota:** `/api/Auth`

- `POST /login` – Valida credenciais (email/senha), emite token JWT
- **Claims:** email, nome, role
- **Segurança:** hash SHA256 (sem salt – limitação conhecida)

### 4.2 UsuariosController
**Rota:** `/api/Usuarios`

- `GET /` – Listar todos (apenas Gestor)
- `GET /{id}` – Obter por ID
- `POST /` – Criar usuário (Gestor)
- `PUT /{id}` – Atualizar
- `DELETE /{id}` – Excluir (com proteção de autoexclusão)
- `PATCH /{id}/ativar` – Ativar/desativar

**Autorização:** Role "Gestor" para operações administrativas.

### 4.3 ChamadosController
**Rota:** `/api/Chamados`

- `GET /` – Listar chamados (filtros: status, prioridade; User vê apenas seus)
- `GET /{id}` – Detalhes de um chamado
- `POST /` – Criar chamado manual (status inicial "Aberto")
- `PUT /{id}` – Atualizar conteúdo
- `PATCH /{id}/iniciar` – Mudar status para "EmAndamento" (Tecnico/Gestor)
- `PATCH /{id}/resolver` – Mudar status para "Resolvido" (Tecnico/Gestor)
- `PATCH /{id}/fechar` – Mudar status para "Fechado" + preencher FechadoEm (Gestor)
- `DELETE /{id}` – Excluir chamado

**Autorização:** User comum só visualiza seus próprios chamados; Tecnico e Gestor acessam todos.

### 4.4 ComentariosController
**Rota:** `/api/Comentarios`

- `GET /chamado/{chamadoId}` – Listar comentários de um chamado (ordenados por data)
- `POST /` – Adicionar comentário (email do autor extraído do token)

### 4.5 RelatoriosController
**Rota:** `/api/Relatorios`

- `GET /exportar-pdf` – Gera PDF com tabela de chamados e estatísticas por status
- `GET /exportar-excel` – Gera planilha Excel (.xlsx)
- **Parâmetros:** dataInicio, dataFim
- **Bibliotecas:** QuestPDF, ClosedXML

### 4.6 ChatController
**Rota:** `/api/Chat`

- `POST /` – Envia mensagem em linguagem natural, analisa com IA (gpt-4o-mini)
- **Lógica:**
  1. Detecta palavras-chave ou solicitação explícita de abertura
  2. Chama OpenAI para extrair título, descrição, categoria, prioridade
  3. Cria chamado automaticamente se identificado problema
  4. Retorna resposta da IA + ID do chamado (se criado)
  5. **Fallback:** se IA falhar, usa heurística local por palavras-chave

**Importante:** Abertura automática ocorre APENAS via chat. Formulários manuais não usam IA.

---

## 5. CLIENTES

### 5.1 SuporteAspNetCliente (Web MVC – .NET 9.0)

**Funcionalidades:**
- Login com armazenamento de JWT na sessão
- Dashboard com estatísticas
- Listagem, criação, edição, exclusão de chamados
- Visualização de detalhes e comentários
- Geração de relatórios PDF/Excel
- Interface de chat com IA
- Gestão de usuários (Gestor)

**Tecnologias:** ASP.NET MVC, Razor Views, HttpClient para consumo da API.

### 5.2 SuporteMobileCliente (Blazor WASM – .NET 8.0)

**Funcionalidades:**
- Login com JWT em localStorage
- Dashboard responsivo
- Páginas: Chamados, NovoChamado, ChamadoDetalhes, Chat, Relatorios, Usuarios
- Notificações
- Navegação SPA (Single Page Application)

**Tecnologias:** Blazor WebAssembly, C# no navegador.

### 5.3 SuporteWpfCliente (Desktop – .NET 9.0-windows)

**Funcionalidades:**
- Login com JWT em memória
- Janelas: MainWindow (dashboard), ChamadoDetalhesWindow, ChamadoFormWindow, ChatWindow, RelatoriosWindow, UsuariosWindow
- Filtros e busca textual
- Geração local de relatórios

**Tecnologias:** WPF (XAML), HttpClient.

---

## 6. SEGURANÇA E AUTORIZAÇÃO

### 6.1 Autenticação JWT

- **Emissor/Audiência:** Validados pelo middleware JwtBearer
- **Claims:** Email, Nome, Role
- **Expiração:** Configurada em `appsettings.json` (JwtSettings)
- **Armazenamento:**
  - MVC: HttpContext.Session
  - Blazor: localStorage
  - WPF: memória (variável local)

### 6.2 Perfis e Permissões

| Perfil  | Permissões                                                                 |
|---------|---------------------------------------------------------------------------|
| User    | Ver/criar seus chamados, adicionar comentários                            |
| Tecnico | Ver todos, iniciar, resolver chamados                                     |
| Gestor  | Todas acima + fechar chamados, gerenciar usuários, relatórios completos   |

### 6.3 Limitações de Segurança Conhecidas

⚠️ **Hash de senha:** SHA256 simples sem salt (recomenda-se migrar para bcrypt/Argon2)  
⚠️ **Logs:** Mínimos (Console.WriteLine no seed)  
⚠️ **Middleware de exceções:** Não padronizado globalmente  
⚠️ **Criptografia em repouso:** Não implementada  
⚠️ **Rate limiting:** Ausente (risco de força bruta no login)  
⚠️ **Revogação de tokens:** Sem blacklist; expiração é a única proteção

---

## 7. INTELIGÊNCIA ARTIFICIAL

### 7.1 Integração com OpenAI

- **Endpoint:** `https://api.openai.com/v1/chat/completions`
- **Modelo:** gpt-4o-mini
- **Configuração:** Chave API em `appsettings.json` ou variável de ambiente `OPENAI_API_KEY`

### 7.2 Fluxo de Abertura Automática

1. Usuário envia mensagem no chat
2. `ChatController` verifica palavras-chave (erro, problema, urgente, etc.)
3. Se detectado, envia mensagem ao OpenAI com prompt especializado
4. IA retorna JSON com: `{titulo, descricao, categoria, prioridade}`
5. Sistema cria `Chamado` automaticamente via `ChamadoServico`
6. Resposta inclui número do chamado criado

### 7.3 Fallback Heurístico

Se a chamada à IA falhar ou não retornar dados adequados:
- Aplica detecção por palavras-chave (rede, hardware, impressora, etc.)
- Classifica categoria e prioridade conforme termos identificados
- Cria chamado com classificação básica

### 7.4 Categorias Suportadas

- Hardware
- Software
- Rede
- Email
- Acesso (segurança/senha)
- Impressora
- Sistema (genérico)

### 7.5 Prioridades

- **Baixa:** Não urgente, pode aguardar
- **Media:** Operação normal
- **Alta:** Impacta trabalho, vários usuários
- **Urgente:** Detectado automaticamente por termos críticos
- **Crítica:** Sistema parado, dados em risco, segurança

---

## 8. RELATÓRIOS

### 8.1 Formato PDF (QuestPDF)

**Conteúdo:**
- Cabeçalho com data/hora de geração
- Filtros aplicados (período)
- Tabela com colunas: ID, Título, Categoria, Status, Prioridade, Data
- Estatísticas agregadas: Total, contagem por status
- Rodapé com numeração de páginas

### 8.2 Formato Excel (ClosedXML)

**Conteúdo:**
- Planilha "Relatório de Chamados"
- Colunas: ID, Título, Descrição, Categoria, Status, Prioridade, Data Abertura, Data Resolução
- Cabeçalho formatado (negrito, fundo azul)
- Colunas auto-ajustadas

**Observação:** O código não calcula tempo médio de resolução internamente; métricas avançadas podem ser derivadas externamente a partir dos dados exportados.

---

## 9. TESTES E QUALIDADE

### 9.1 Estratégia Atual

⚠️ **Ausência de testes automatizados** (xUnit, NUnit, MSTest)

**Validação manual:**
- Execução via Swagger/OpenAPI
- Navegação pelos clientes
- Seed de dados padrão (gestor@pim.local, tecnico@pim.local, usuario@pim.local)

### 9.2 Cenários Testados Manualmente

- ✅ Login válido/inválido
- ✅ Abertura de chamado (manual e via chat)
- ✅ Transições de status
- ✅ Comentários
- ✅ Restrição de acesso por perfil
- ✅ Geração de relatórios PDF/Excel
- ✅ Chat com IA

### 9.3 Recomendações Futuras

- Implementar testes unitários (serviços críticos)
- Testes de integração (fluxos completos)
- Middleware global de exceções com logging estruturado (ILogger<T>)
- Adicionar validações de entrada mais robustas

---

## 10. CONFORMIDADE E LGPD

### 10.1 Dados Pessoais Tratados

- Nome
- Email (login, identificação em chamados/comentários)

**Não coletamos:** CPF, telefone, endereço, dados sensíveis.

### 10.2 Medidas de Proteção

✅ Hash de senhas (SHA256 – a melhorar)  
✅ JWT com validação de assinatura  
✅ Autorização por roles  
⚠️ Sem política formal de retenção/anonimização  
⚠️ Sem criptografia de dados em repouso  
⚠️ Logs de auditoria mínimos

### 10.3 Uso de IA e Privacidade

- Mensagens enviadas ao OpenAI contêm descrição técnica do problema
- Sem envio deliberado de dados pessoais identificáveis
- Decisão final sobre chamados permanece com técnicos/gestores
- Recomenda-se documentar uso de IA em termos de uso internos

---

## 11. CONFIGURAÇÃO E EXECUÇÃO

### 11.1 Pré-requisitos

- Windows 10/11
- .NET SDK 8.0 e 9.0 instalados
- SQL Server (LocalDB ou Express)
- Visual Studio 2022 ou VS Code
- Chave de API da OpenAI (opcional para chat)

### 11.2 Configuração Inicial

1. **Banco de dados:**
   ```powershell
   cd SuporteApi
   dotnet ef database update
   ```

2. **Configurar `appsettings.json` (SuporteApi):**
   ```json
   {
     "ConnectionStrings": {
       "ConexaoPadrao": "Server=localhost\\SQLEXPRESS;Database=SuporteDb;Trusted_Connection=True;TrustServerCertificate=True"
     },
     "JwtSettings": {
       "SecretKey": "sua-chave-secreta-muito-longa-minimo-32-caracteres",
       "Issuer": "SuporteApi",
       "Audience": "SuporteClientes"
     },
     "OpenAi": {
       "ApiKey": "sk-..."
     }
   }
   ```

3. **Seed automático:**
   - Na inicialização, `Program.cs` cria 3 usuários padrão:
     - `gestor@pim.local` / `Gestor@123` (Role: Gestor)
     - `tecnico@pim.local` / `Tecnico@123` (Role: Tecnico)
     - `usuario@pim.local` / `Usuario@123` (Role: User)
   - 6 chamados de exemplo

### 11.3 Executar API

```powershell
cd SuporteApi
dotnet run
```
**URL Swagger:** https://localhost:7000/swagger (ajustar porta conforme configuração)

### 11.4 Executar Clientes

**Web MVC:**
```powershell
cd SuporteAspNetCliente
dotnet run
```

**Blazor WASM:**
```powershell
cd SuporteMobileCliente
dotnet run
```

**WPF:**
```powershell
cd SuporteWpfCliente
dotnet run
```

---

## 12. ESTRUTURA DE PASTAS DETALHADA

```
SistemaSuporteTI/
│
├── SuporteApi/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── ChamadosController.cs
│   │   ├── ChatController.cs
│   │   ├── ComentariosController.cs
│   │   ├── RelatoriosController.cs
│   │   └── UsuariosController.cs
│   ├── Data/
│   │   └── SuporteContext.cs
│   ├── Migrations/
│   │   └── 20251003231651_Inicial.cs
│   ├── Models/
│   │   ├── Chamado.cs
│   │   ├── Comentario.cs
│   │   └── Usuario.cs
│   ├── Repositorios/
│   │   ├── ChamadoRepositorio.cs
│   │   ├── ComentarioRepositorio.cs
│   │   └── UsuarioRepositorio.cs
│   ├── Servicos/
│   │   ├── AuthServico.cs
│   │   ├── ChamadoServico.cs
│   │   └── ComentarioServico.cs
│   ├── Program.cs
│   ├── appsettings.json
│   └── SuporteApi.csproj
│
├── SuporteAspNetCliente/
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── ChamadosController.cs
│   │   ├── ChatController.cs
│   │   ├── RelatoriosController.cs
│   │   └── UsuariosController.cs
│   ├── Views/
│   │   ├── Chamados/
│   │   ├── Chat/
│   │   ├── Home/
│   │   ├── Relatorios/
│   │   └── Usuarios/
│   ├── Services/
│   │   ├── ApiService.cs
│   │   └── ExportService.cs
│   ├── Program.cs
│   └── SuporteAspNetCliente.csproj
│
├── SuporteMobileCliente/
│   ├── Pages/
│   │   ├── Login.razor
│   │   ├── Dashboard.razor
│   │   ├── Chamados.razor
│   │   ├── NovoChamado.razor
│   │   ├── ChamadoDetalhes.razor
│   │   ├── Chat.razor
│   │   ├── Relatorios.razor
│   │   ├── Usuarios.razor
│   │   └── Notificacoes.razor
│   ├── Services/
│   │   ├── ApiService.cs
│   │   ├── AuthorizationService.cs
│   │   ├── ChatService.cs
│   │   └── NotificacaoService.cs
│   ├── Program.cs
│   └── SuporteMobileCliente.csproj
│
└── SuporteWpfCliente/
    ├── MainWindow.xaml
    ├── ChamadoDetalhesWindow.xaml
    ├── ChamadoFormWindow.xaml
    ├── ChatWindow.xaml
    ├── LoginWindow.xaml
    ├── RelatoriosWindow.xaml
    ├── UsuariosWindow.xaml
    ├── Services/
    │   └── ApiService.cs
    ├── Models/
    └── SuporteWpfCliente.csproj
```

---

## 13. LIMITAÇÕES CONHECIDAS E TRABALHOS FUTUROS

### 13.1 Limitações Atuais

| Área               | Limitação                                           |
|--------------------|-----------------------------------------------------|
| Testes             | Ausência de testes automatizados                    |
| Segurança          | Hash SHA256 sem salt, sem rate limiting             |
| Logs               | Mínimos, apenas Console.WriteLine                   |
| Exceções           | Sem middleware global padronizado                   |
| LGPD               | Sem políticas de retenção/anonimização              |
| Auditoria          | Rastreabilidade básica por email/timestamp          |
| Criptografia       | Dados em repouso não criptografados                 |
| Status             | Variantes textuais ("Em Andamento" vs "EmAndamento")|

### 13.2 Roadmap de Melhorias

**Segurança:**
- Migrar para bcrypt/Argon2 com salt
- Implementar rate limiting (login, chat)
- Adicionar middleware global de exceções
- Logging estruturado (Serilog/NLog)
- Criptografia em repouso (TDE ou column-level)
- Política de rotação de chaves JWT

**Qualidade:**
- Testes unitários (xUnit) para serviços
- Testes de integração para endpoints críticos
- Validações de entrada mais rigorosas
- Documentação inline (comentários XML ///)

**Funcionalidades:**
- Dashboard com gráficos (Chart.js)
- Notificações push/email
- SLA e métricas de tempo médio
- Integração com diretórios corporativos (AD/LDAP)
- Webhooks para integrações externas
- Cache de respostas da IA (FAQ)
- Modo offline no Blazor (PWA)

**LGPD:**
- Termos de uso e consentimento
- Política de retenção com expurgo automático
- Anonimização parcial em relatórios
- Logs de auditoria detalhados

---

## 14. CONTATOS E MANUTENÇÃO

**Responsável Técnico:** [Nome do desenvolvedor/equipe]  
**Email:** [email@instituicao.edu.br]  
**Repositório:** [link do repositório Git, se aplicável]  
**Documentação Gerada:** [Data]

---

## 15. GLOSSÁRIO

- **JWT:** JSON Web Token – padrão de autenticação stateless
- **EF Core:** Entity Framework Core – ORM para .NET
- **Blazor WASM:** Blazor WebAssembly – framework C# para execução no navegador
- **WPF:** Windows Presentation Foundation – framework de UI Desktop
- **CRUD:** Create, Read, Update, Delete
- **DTO:** Data Transfer Object
- **FK:** Foreign Key (chave estrangeira)
- **PK:** Primary Key (chave primária)
- **SPA:** Single Page Application
- **ORM:** Object-Relational Mapping
- **LGPD:** Lei Geral de Proteção de Dados (Brasil)

---

**Fim da Documentação**
