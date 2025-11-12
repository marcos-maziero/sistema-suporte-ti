# 📝 Changelog

Todas as mudanças notáveis neste projeto serão documentadas neste arquivo.

O formato é baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.0.0/),
e este projeto adere ao [Semantic Versioning](https://semver.org/lang/pt-BR/).

---

## [1.0.0] - 2025-11-12

### 🎉 Lançamento Inicial

Primeira versão estável do Sistema de Suporte Técnico.

### ✨ Adicionado

#### API (Backend)
- Autenticação JWT com 3 perfis (Gestor, Técnico, Usuário)
- CRUD completo de Chamados
- Sistema de Comentários
- Integração com OpenAI GPT-4o-mini para chat inteligente
- Geração de relatórios em PDF (QuestPDF)
- Geração de relatórios em Excel (ClosedXML)
- Documentação Swagger/OpenAPI
- Filtros por status, prioridade e categoria
- Seed automático de usuários padrão
- CORS configurado
- Entity Framework Core com migrations

#### Cliente Web (ASP.NET MVC)
- Interface web completa e responsiva
- Dashboard com estatísticas
- Gestão de chamados (CRUD)
- Chat com IA
- Relatórios PDF/Excel
- Gestão de usuários (apenas Gestor)
- Filtros e busca
- Bootstrap 5 UI

#### Cliente Mobile (Blazor WebAssembly)
- SPA (Single Page Application)
- Todas funcionalidades do cliente web
- Responsivo para dispositivos móveis
- Armazenamento de token em localStorage
- Notificações (planejado)

#### Cliente Desktop (WPF)
- Aplicação Windows nativa
- Interface XAML
- Todas funcionalidades principais
- Download de relatórios local

#### Documentação
- README completo e profissional
- Manual do usuário detalhado
- Guia de contribuição
- Política de segurança
- Licença MIT
- Exemplos de configuração

#### Segurança
- Autenticação JWT
- Hash de senhas (SHA-256)
- Autorização por perfis
- CORS configurado
- Validação de entrada

### 🐛 Corrigido
- N/A (primeira versão)

### 🔒 Segurança
- Implementação de JWT para autenticação
- Hash de senhas antes de salvar
- Validação de entrada em controllers
- CORS para clientes específicos

---

## [Não Lançado]

### 🚀 Planejado para v1.1.0

- [ ] Testes unitários e de integração
- [ ] Dashboard com gráficos (Chart.js)
- [ ] Notificações por email
- [ ] Sistema de anexos em chamados
- [ ] Melhorias de performance
- [ ] Migração para bcrypt/Argon2
- [ ] Rate limiting
- [ ] Logs estruturados (Serilog)

### 🔮 Planejado para v2.0.0

- [ ] Microserviços
- [ ] Event-driven architecture
- [ ] Integração com Microsoft Teams
- [ ] Integração com Slack
- [ ] API de webhooks
- [ ] SLA e métricas avançadas
- [ ] Mobile nativo (iOS/Android)
- [ ] Two-factor authentication (2FA)
- [ ] Refresh tokens

---

## Tipos de Mudanças

- `✨ Adicionado` - Novas funcionalidades
- `🔄 Modificado` - Mudanças em funcionalidades existentes
- `🗑️ Removido` - Funcionalidades removidas
- `🐛 Corrigido` - Correções de bugs
- `🔒 Segurança` - Melhorias de segurança
- `📚 Documentação` - Mudanças apenas em documentação
- `⚡ Performance` - Melhorias de performance
- `♻️ Refatoração` - Mudanças de código sem alterar funcionalidade

---

## Links

- [Repositório](https://github.com/seu-usuario/sistema-suporte-ti)
- [Issues](https://github.com/seu-usuario/sistema-suporte-ti/issues)
- [Pull Requests](https://github.com/seu-usuario/sistema-suporte-ti/pulls)

---

**Legenda de Versões**:
- **MAJOR** (x.0.0): Mudanças incompatíveis com versões anteriores
- **MINOR** (0.x.0): Novas funcionalidades compatíveis
- **PATCH** (0.0.x): Correções de bugs compatíveis
