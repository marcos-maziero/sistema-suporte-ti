# 📘 Manual do Usuário - Sistema de Suporte Técnico

## Índice

1. [Introdução](#introdução)
2. [Primeiros Passos](#primeiros-passos)
3. [Guia para Usuários](#guia-para-usuários)
4. [Guia para Técnicos](#guia-para-técnicos)
5. [Guia para Gestores](#guia-para-gestores)
6. [Perguntas Frequentes](#perguntas-frequentes)

---

## Introdução

Bem-vindo ao **Sistema de Suporte Técnico**! Este manual irá guiá-lo através de todas as funcionalidades disponíveis, independente do seu perfil de acesso.

### O que é este sistema?

É uma plataforma completa para gerenciar chamados de suporte técnico, permitindo:
- ✅ Abrir solicitações de ajuda
- ✅ Acompanhar o status em tempo real
- ✅ Comunicar-se através de comentários
- ✅ Utilizar inteligência artificial para abertura rápida
- ✅ Gerar relatórios gerenciais

### Perfis de Usuário

| Perfil | Descrição | Principais Ações |
|--------|-----------|------------------|
| **Usuário** | Colaborador que precisa de suporte | Abrir e acompanhar chamados |
| **Técnico** | Profissional de TI que resolve problemas | Atender e resolver chamados |
| **Gestor** | Gerente de TI com visão completa | Gerenciar sistema e relatórios |

---

## Primeiros Passos

### 1. Acessar o Sistema

Você pode acessar através de:

- **🌐 Web**: http://localhost:5081 (navegador)
- **📱 Mobile**: http://localhost:5000 (navegador)
- **🖥️ Desktop**: Aplicação Windows WPF

### 2. Fazer Login

1. Na tela inicial, você verá o formulário de login
2. Digite seu **e-mail** (ex: usuario@pim.local)
3. Digite sua **senha**
4. Clique em **"Entrar"**

**Credenciais Padrão:**

| Perfil | E-mail | Senha |
|--------|--------|-------|
| Usuário | usuario@pim.local | Usuario@123 |
| Técnico | tecnico@pim.local | Tecnico@123 |
| Gestor | gestor@pim.local | Gestor@123 |

### 3. Navegar pela Interface

Após o login, você verá:

- **📊 Dashboard**: Resumo de chamados e estatísticas
- **🎫 Meus Chamados**: Lista de seus chamados
- **➕ Novo Chamado**: Abrir nova solicitação
- **💬 Chat**: Conversar com IA para abrir chamados
- **👤 Perfil**: Suas informações

---

## Guia para Usuários

### Como Abrir um Chamado

#### Método 1: Formulário Manual

1. Clique em **"Novo Chamado"** no menu
2. Preencha os campos:
   - **Título**: Resumo curto do problema (ex: "Impressora não funciona")
   - **Descrição**: Detalhes completos (ex: "A impressora da sala 201 não está imprimindo desde ontem")
   - **Categoria**: Selecione o tipo (Hardware, Software, Rede, etc.)
   - **Prioridade**: 
     - **Baixa**: Pode esperar alguns dias
     - **Média**: Precisa de atenção logo
     - **Alta**: Afeta seu trabalho
     - **Urgente**: Impede você de trabalhar
     - **Crítica**: Problema grave e generalizado
3. Clique em **"Criar Chamado"**
4. Anote o número do chamado gerado

#### Método 2: Chat com Inteligência Artificial 🤖

1. Clique em **"Chat"** no menu
2. Digite seu problema em linguagem natural, exemplo:
   ```
   "Meu computador está muito lento e travando constantemente"
   ```
3. A IA irá:
   - Analisar seu problema
   - Criar automaticamente um chamado
   - Classificar categoria e prioridade
   - Retornar o número do chamado
4. Pronto! Seu chamado foi criado automaticamente

**Dicas para usar o Chat:**
- Seja específico sobre o problema
- Mencione quando começou
- Indique urgência se necessário
- Exemplos:
  - ✅ "Não consigo acessar meu e-mail desde esta manhã"
  - ✅ "A internet está lenta para todos do setor financeiro"
  - ✅ "Preciso de um novo mouse urgente"

### Como Acompanhar um Chamado

1. Acesse **"Meus Chamados"**
2. Você verá uma lista com:
   - **#ID**: Número do chamado
   - **Título**: Resumo
   - **Status**: Estado atual
   - **Prioridade**: Urgência
   - **Data**: Quando foi aberto

3. Clique em um chamado para ver detalhes:
   - Descrição completa
   - Histórico de comentários
   - Técnico responsável (se atribuído)
   - Data de cada atualização

### Como Adicionar Comentários

1. Abra o chamado desejado
2. Role até a seção **"Comentários"**
3. Digite sua mensagem (ex: "O problema continua acontecendo")
4. Clique em **"Adicionar Comentário"**
5. Técnicos verão sua mensagem e podem responder

### Estados do Chamado

Seu chamado passará por estes estados:

```
📝 Aberto → 🔧 EmAndamento → ✅ Resolvido → 🔒 Fechado
```

- **📝 Aberto**: Aguardando atendimento
- **🔧 EmAndamento**: Técnico está trabalhando
- **✅ Resolvido**: Problema foi solucionado
- **🔒 Fechado**: Confirmado e arquivado

---

## Guia para Técnicos

### Dashboard de Atendimento

Ao fazer login como técnico, você verá:

- 📊 Total de chamados por status
- 🔥 Chamados urgentes/críticos
- 👤 Seus chamados em andamento
- 📈 Estatísticas do dia/semana

### Atender um Chamado

1. Acesse **"Chamados"** no menu
2. Filtre por:
   - Status: **"Aberto"** (para ver novos)
   - Prioridade: **"Urgente"** ou **"Crítica"** (priorize estes)
3. Clique no chamado desejado
4. Clique em **"Iniciar Atendimento"**
   - Status muda para **"EmAndamento"**
   - Solicitante é notificado
5. Adicione comentários sobre o que está fazendo:
   ```
   "Verificando o problema. Aguarde..."
   "Identifiquei que é o cabo de rede. Trocando agora."
   ```

### Resolver um Chamado

1. Após solucionar o problema
2. Adicione um comentário final explicando a solução:
   ```
   "Problema resolvido! Cabo de rede trocado. Teste e confirme."
   ```
3. Clique em **"Marcar como Resolvido"**
4. Status muda para **"Resolvido"**
5. Aguarde confirmação do usuário ou gestor

### Filtros Úteis

Use os filtros para organizar seu trabalho:

- **Status**:
  - `Aberto`: Novos chamados aguardando
  - `EmAndamento`: Seus atendimentos em progresso
  
- **Prioridade**:
  - `Crítica` e `Urgente`: Atenda primeiro!
  - `Alta`: Priorize depois
  - `Média` e `Baixa`: Quando tiver tempo

- **Categoria**:
  - Filtre por sua especialidade (Hardware, Software, Rede)

### Dicas de Produtividade

✅ **Priorize**: Sempre comece pelos críticos e urgentes  
✅ **Comunique**: Mantenha o usuário informado via comentários  
✅ **Documente**: Explique o que foi feito para referência futura  
✅ **Organize**: Use filtros para não perder chamados  

---

## Guia para Gestores

### Visão Geral do Sistema

Como gestor, você tem acesso total:

- 📊 Dashboard completo com métricas
- 🎫 Todos os chamados (não apenas seus)
- 👥 Gestão de usuários
- 📈 Relatórios gerenciais
- 🔒 Fechar chamados definitivamente

### Dashboard Gerencial

Você verá:

- **Estatísticas Gerais**:
  - Total de chamados no sistema
  - Chamados por status (gráfico)
  - Chamados por prioridade
  - Chamados por categoria

- **Indicadores**:
  - Taxa de resolução
  - Tempo médio de atendimento (futuro)
  - Chamados abertos vs fechados
  - Performance da equipe

### Gerar Relatórios

#### Relatório PDF

1. Acesse **"Relatórios"** no menu
2. Selecione o período:
   - **Data Início**: ex: 01/01/2025
   - **Data Fim**: ex: 31/12/2025
3. Clique em **"Exportar PDF"**
4. Um arquivo PDF será baixado contendo:
   - Tabela de todos os chamados do período
   - Estatísticas agregadas
   - Gráficos (futuro)

#### Relatório Excel

1. Mesmos passos acima
2. Clique em **"Exportar Excel"**
3. Um arquivo .xlsx será baixado com:
   - Planilha formatada
   - Todos os dados detalhados
   - Pronto para análise no Excel

**Use relatórios para:**
- 📊 Apresentações para diretoria
- 📈 Análise de tendências
- 👥 Avaliação de equipe
- 💰 Justificativa de investimentos

### Gestão de Usuários

#### Criar Novo Usuário

1. Acesse **"Usuários"** no menu
2. Clique em **"Novo Usuário"**
3. Preencha:
   - **Nome**: Nome completo
   - **E-mail**: Email corporativo (será o login)
   - **Senha**: Senha temporária (usuário deve trocar)
   - **Perfil**: User, Tecnico ou Gestor
4. Clique em **"Salvar"**

#### Editar Usuário

1. Na lista de usuários, clique em **"Editar"**
2. Atualize os campos necessários
3. Clique em **"Salvar"**

#### Desativar/Ativar Usuário

- **Desativar**: Impede login sem deletar dados
- **Ativar**: Reativa conta desativada

**Motivos para desativar:**
- Funcionário em férias prolongadas
- Afastamento temporário
- Aguardando definição sobre desligamento

#### Excluir Usuário

⚠️ **Cuidado**: Exclusão é permanente!

Use apenas quando:
- Funcionário foi desligado definitivamente
- Conta foi criada por engano
- Não há mais necessidade histórica

### Fechar Chamados

Como gestor, você pode **fechar definitivamente** chamados:

1. Abra um chamado com status **"Resolvido"**
2. Verifique se está realmente solucionado
3. Clique em **"Fechar Chamado"**
4. Status muda para **"Fechado"**
5. Data de fechamento é registrada

**Quando fechar:**
- ✅ Usuário confirmou resolução
- ✅ Técnico marcou como resolvido há mais de 3 dias
- ✅ Problema foi validado como solucionado

---

## Perguntas Frequentes

### Para Todos

**P: Esqueci minha senha. O que fazer?**  
R: Entre em contato com o gestor de TI para resetar sua senha.

**P: Posso abrir um chamado por e-mail?**  
R: Não. Atualmente, apenas pelo sistema (web, mobile ou desktop).

**P: Recebo notificações?**  
R: No momento, não há notificações automáticas. Acesse o sistema regularmente.

**P: Posso editar um chamado já criado?**  
R: Apenas técnicos e gestores podem editar. Usuários podem adicionar comentários.

**P: Como vejo o histórico de um chamado?**  
R: Abra o chamado e role até a seção "Comentários" para ver todas as interações.

### Para Usuários

**P: Quanto tempo leva para meu chamado ser atendido?**  
R: Depende da prioridade:
- Crítica/Urgente: Imediato
- Alta: Até 4 horas
- Média: Até 1 dia
- Baixa: Até 3 dias

**P: Posso abrir um chamado para outra pessoa?**  
R: Sim, mas será registrado no seu nome. Mencione na descrição para quem é.

**P: O que faço se meu problema não foi resolvido?**  
R: Adicione um comentário no chamado explicando que o problema persiste.

### Para Técnicos

**P: Posso reabrir um chamado fechado?**  
R: Não diretamente. Peça ao gestor ou crie um novo chamado vinculado.

**P: Como priorizo múltiplos chamados urgentes?**  
R: Considere:
- Número de pessoas afetadas
- Impacto no negócio
- Tempo estimado de resolução

**P: Posso atribuir um chamado para outro técnico?**  
R: Não há atribuição formal. Combine com a equipe e documente nos comentários.

### Para Gestores

**P: Como exporto dados para Power BI?**  
R: Use o relatório Excel e importe no Power BI.

**P: Posso criar categorias customizadas?**  
R: Atualmente não. Categorias são fixas no código.

**P: Como vejo quais técnicos são mais produtivos?**  
R: Atualmente, via análise manual dos comentários. Dashboard avançado em desenvolvimento.

---

## Suporte Técnico

Se você encontrou um problema no sistema ou tem dúvidas:

1. **Para usuários**: Abra um chamado mencionando "Problema no sistema de chamados"
2. **Para técnicos/gestores**: Entre em contato com o desenvolvedor

---

## Apêndice: Atalhos de Teclado

### Cliente Web

| Atalho | Ação |
|--------|------|
| `Ctrl + N` | Novo chamado |
| `Ctrl + F` | Buscar |
| `Ctrl + L` | Sair (Logout) |

### Cliente Desktop

| Atalho | Ação |
|--------|------|
| `F5` | Atualizar lista |
| `Ctrl + N` | Novo chamado |
| `Esc` | Fechar janela |

---

**Última atualização**: Novembro 2025  
**Versão do sistema**: 1.0.0

---

💡 **Dica**: Imprima este manual e mantenha próximo para consulta rápida!
