# 🤝 Guia de Contribuição

Obrigado pelo interesse em contribuir com o **Sistema de Suporte Técnico**! 

## 📋 Índice

- [Como Contribuir](#como-contribuir)
- [Padrões de Código](#padrões-de-código)
- [Processo de Pull Request](#processo-de-pull-request)
- [Reportar Bugs](#reportar-bugs)
- [Sugerir Funcionalidades](#sugerir-funcionalidades)
- [Código de Conduta](#código-de-conduta)

---

## Como Contribuir

### 1. Fork o Projeto

```bash
# Clone seu fork
git clone https://github.com/SEU-USUARIO/sistema-suporte-ti.git
cd sistema-suporte-ti
```

### 2. Crie uma Branch

```bash
# Crie uma branch para sua feature/correção
git checkout -b feature/minha-funcionalidade
# ou
git checkout -b fix/correcao-bug
```

### 3. Faça suas Mudanças

- Escreva código limpo e bem documentado
- Siga os padrões do projeto
- Adicione testes quando aplicável
- Atualize a documentação se necessário

### 4. Commit

Use mensagens de commit claras e descritivas seguindo o [Conventional Commits](https://www.conventionalcommits.org/):

```bash
# Exemplos de commits
git commit -m "feat: adiciona filtro por data nos chamados"
git commit -m "fix: corrige erro ao criar usuário sem email"
git commit -m "docs: atualiza README com novas instruções"
git commit -m "refactor: melhora performance do repositório"
git commit -m "test: adiciona testes para AuthController"
```

**Tipos de commit:**
- `feat`: Nova funcionalidade
- `fix`: Correção de bug
- `docs`: Documentação
- `style`: Formatação (sem mudança de lógica)
- `refactor`: Refatoração de código
- `test`: Testes
- `chore`: Tarefas de manutenção
- `perf`: Melhorias de performance

### 5. Push e Pull Request

```bash
git push origin feature/minha-funcionalidade
```

Abra um Pull Request no GitHub com:
- Título claro
- Descrição detalhada das mudanças
- Referência a issues relacionadas (se houver)
- Screenshots (se aplicável)

---

## Padrões de Código

### C# / .NET

- **Nomenclatura:**
  - PascalCase para classes, métodos, propriedades
  - camelCase para variáveis locais e parâmetros
  - Use nomes descritivos e significativos

```csharp
// ✅ Bom
public class ChamadoRepositorio
{
    private readonly SuporteContext _context;
    
    public async Task<List<Chamado>> ObterTodosAsync()
    {
        return await _context.Chamados.ToListAsync();
    }
}

// ❌ Evite
public class cr
{
    private SuporteContext c;
    
    public async Task<List<Chamado>> GetAll()
    {
        return await c.Chamados.ToListAsync();
    }
}
```

- **Async/Await:**
  - Sempre use `async`/`await` para operações assíncronas
  - Nomeie métodos assíncronos com sufixo `Async`

- **LINQ:**
  - Prefira LINQ para consultas
  - Evite loops desnecessários

- **Injeção de Dependência:**
  - Use construtor para injetar dependências
  - Registre serviços em `Program.cs`

### Estrutura de Arquivos

```
Controllers/
  - Um controller por recurso
  - Máximo de 10 ações por controller
  
Servicos/
  - Lógica de negócio separada dos controllers
  - Um serviço por entidade principal
  
Repositorios/
  - Acesso a dados isolado
  - Interface + Implementação
```

### Documentação de Código

Use comentários XML para métodos públicos:

```csharp
/// <summary>
/// Obtém todos os chamados do sistema.
/// </summary>
/// <returns>Lista de chamados</returns>
public async Task<List<Chamado>> ObterTodosAsync()
{
    return await _context.Chamados.ToListAsync();
}
```

---

## Processo de Pull Request

### Checklist antes de Submeter

- [ ] Código compila sem erros
- [ ] Testes existentes passam
- [ ] Novos testes foram adicionados (se aplicável)
- [ ] Documentação foi atualizada
- [ ] Código segue os padrões do projeto
- [ ] Commit messages seguem Conventional Commits
- [ ] Branch está atualizada com `main`

### Review

Seu PR será revisado considerando:

1. **Qualidade do Código**: Legibilidade, manutenibilidade
2. **Funcionalidade**: Resolve o problema proposto?
3. **Testes**: Cobertura adequada?
4. **Documentação**: Está clara e atualizada?
5. **Performance**: Não introduz lentidão?
6. **Segurança**: Sem vulnerabilidades?

### Após Aprovação

- Seu PR será mesclado ao `main`
- Você será creditado como contribuidor
- A funcionalidade estará na próxima release

---

## Reportar Bugs

### Antes de Reportar

- [ ] Verifique se o bug já foi reportado nas [Issues](https://github.com/seu-usuario/sistema-suporte-ti/issues)
- [ ] Teste na última versão disponível
- [ ] Reproduza o bug consistentemente

### Como Reportar

Abra uma [Nova Issue](https://github.com/seu-usuario/sistema-suporte-ti/issues/new) com:

**Título**: Descrição curta e clara

**Descrição**:
```markdown
## Descrição do Bug
[Descreva o que aconteceu]

## Passos para Reproduzir
1. Acesse a página X
2. Clique em Y
3. Preencha Z
4. Observe o erro

## Comportamento Esperado
[O que deveria acontecer]

## Comportamento Atual
[O que realmente acontece]

## Screenshots
[Se aplicável]

## Ambiente
- SO: Windows 11
- .NET: 8.0
- Navegador: Chrome 120
- Versão do projeto: 1.0.0

## Logs/Erros
```
[Cole aqui erros do console ou logs]
```

## Possível Solução
[Se tiver alguma ideia]
```

---

## Sugerir Funcionalidades

### Template de Feature Request

```markdown
## Descrição da Funcionalidade
[Descreva a funcionalidade desejada]

## Problema que Resolve
[Qual problema esta funcionalidade resolve?]

## Solução Proposta
[Como você imagina que funcione?]

## Alternativas Consideradas
[Outras formas de resolver o mesmo problema]

## Contexto Adicional
[Screenshots, mockups, exemplos]

## Prioridade
- [ ] Crítica
- [ ] Alta
- [ ] Média
- [ ] Baixa
```

---

## Código de Conduta

### Nosso Compromisso

Este é um projeto acadêmico aberto e acolhedor. Todos são bem-vindos!

### Comportamentos Esperados

✅ Seja respeitoso e profissional  
✅ Aceite críticas construtivas  
✅ Foque no que é melhor para a comunidade  
✅ Mostre empatia com outros contribuidores  

### Comportamentos Inaceitáveis

❌ Linguagem ofensiva ou discriminatória  
❌ Assédio de qualquer tipo  
❌ Publicar informações privadas de terceiros  
❌ Conduta antiética ou não profissional  

### Aplicação

Violações podem resultar em:
- Advertência
- Banimento temporário
- Banimento permanente

Para reportar violações, entre em contato com os mantenedores.

---

## Áreas que Precisam de Ajuda

Procurando por onde começar? Estas áreas precisam de contribuições:

### 🐛 Bugs Conhecidos
- [ ] Filtros de data nos relatórios
- [ ] Performance em listagens grandes
- [ ] Validações de formulário

### ✨ Novas Funcionalidades
- [ ] Dashboard com gráficos (Chart.js)
- [ ] Notificações por email
- [ ] Sistema de anexos
- [ ] API de webhooks
- [ ] Modo escuro

### 📚 Documentação
- [ ] Vídeos tutoriais
- [ ] Guia de deploy
- [ ] Documentação da API
- [ ] Exemplos de integração

### 🧪 Testes
- [ ] Testes unitários (Controllers)
- [ ] Testes de integração
- [ ] Testes de carga
- [ ] Cobertura > 80%

### 🔐 Segurança
- [ ] Migração para bcrypt
- [ ] Rate limiting
- [ ] Two-factor authentication
- [ ] Auditoria de logs

---

## Perguntas?

Tem dúvidas sobre como contribuir?

- 📧 Abra uma [Discussion](https://github.com/seu-usuario/sistema-suporte-ti/discussions)
- 💬 Comente em uma Issue existente
- 📖 Leia a [documentação completa](./README.md)

---

## Agradecimentos

Obrigado por contribuir! Cada contribuição, por menor que seja, faz diferença. 🙏

Você será adicionado à lista de contribuidores no README.

---

**Última atualização**: Novembro 2025
