# 🚀 Guia Completo: Como Subir para o GitHub

Este guia irá te ensinar passo a passo como publicar seu projeto no GitHub.

## 📋 Índice

1. [Pré-requisitos](#pré-requisitos)
2. [Preparar o Projeto](#preparar-o-projeto)
3. [Criar Repositório no GitHub](#criar-repositório-no-github)
4. [Configurar Git Local](#configurar-git-local)
5. [Fazer o Primeiro Commit](#fazer-o-primeiro-commit)
6. [Enviar para o GitHub](#enviar-para-o-github)
7. [Verificações Finais](#verificações-finais)
8. [Próximos Passos](#próximos-passos)

---

## Pré-requisitos

### 1. Instalar o Git

**Windows:**
- Baixe em: https://git-scm.com/download/win
- Execute o instalador
- Aceite as opções padrão

**Verificar instalação:**
```bash
git --version
# Deve mostrar: git version 2.x.x
```

### 2. Criar Conta no GitHub

- Acesse: https://github.com
- Clique em "Sign up"
- Preencha email, senha e username
- Verifique o email

### 3. Configurar Git

Abra o PowerShell ou Git Bash e execute:

```bash
# Configure seu nome (será visível nos commits)
git config --global user.name "Seu Nome"

# Configure seu email (use o mesmo do GitHub)
git config --global user.email "seu-email@exemplo.com"

# Configure o editor padrão (opcional)
git config --global core.editor "code --wait"

# Verifique as configurações
git config --list
```

---

## Preparar o Projeto

### 1. Revisar Arquivos Sensíveis

✅ **Já fizemos isso!** Os seguintes arquivos foram criados/atualizados:

- ✅ `.gitignore` - Ignora arquivos sensíveis
- ✅ `appsettings.example.json` - Exemplo sem dados reais
- ✅ `.env.example` - Template de variáveis de ambiente
- ✅ Documentação completa

⚠️ **IMPORTANTE**: O arquivo `appsettings.json` com suas chaves **NÃO** será enviado ao GitHub (está no `.gitignore`).

### 2. Verificar o que será enviado

Navegue até a pasta do projeto:

```bash
cd "c:\Users\Assupero\Desktop\pim\Pim (1)\ApiCsharp (1)\SistemaSuporteTI"
```

Liste os arquivos:

```bash
dir
```

Você deve ver:
- ✅ README.md
- ✅ .gitignore
- ✅ LICENSE
- ✅ CONTRIBUTING.md
- ✅ SECURITY.md
- ✅ CHANGELOG.md
- ✅ DOCUMENTACAO.md
- ✅ Pastas dos projetos (SuporteApi, etc.)

### 3. Arquivos que NÃO serão enviados (graças ao .gitignore)

- ❌ `appsettings.json` (contém suas chaves)
- ❌ `bin/` e `obj/` (arquivos compilados)
- ❌ `.vs/` (configurações do Visual Studio)
- ❌ Arquivos temporários

---

## Criar Repositório no GitHub

### 1. Acessar GitHub

- Faça login em https://github.com
- Clique no **"+"** no canto superior direito
- Selecione **"New repository"**

### 2. Configurar o Repositório

Preencha os campos:

**Repository name:**
```
sistema-suporte-ti
```

**Description:**
```
Sistema completo de gestão de chamados de TI com API REST, clientes Web/Mobile/Desktop e Inteligência Artificial integrada
```

**Visibilidade:**
- ☑️ **Public** - Todos podem ver (recomendado para projetos acadêmicos)
- ⬜ **Private** - Apenas você e colaboradores

**Inicializar repositório:**
- ⬜ **NÃO** marque "Add a README file" (já temos)
- ⬜ **NÃO** marque ".gitignore" (já temos)
- ⬜ **NÃO** marque "Choose a license" (já temos)

Clique em **"Create repository"**

### 3. Copiar a URL do Repositório

Você verá uma página com instruções. Copie a URL que aparece, exemplo:
```
https://github.com/seu-usuario/sistema-suporte-ti.git
```

---

## Configurar Git Local

### 1. Abrir PowerShell na Pasta do Projeto

```bash
cd "c:\Users\Assupero\Desktop\pim\Pim (1)\ApiCsharp (1)\SistemaSuporteTI"
```

### 2. Inicializar Repositório Git

```bash
git init
```

Você verá:
```
Initialized empty Git repository in ...
```

### 3. Adicionar Arquivos ao Stage

```bash
# Adiciona TODOS os arquivos (exceto os do .gitignore)
git add .
```

### 4. Verificar o que será commitado

```bash
git status
```

Você verá em verde os arquivos que serão enviados. Verifique se:
- ✅ README.md está listado
- ✅ Pastas dos projetos estão listadas
- ❌ `appsettings.json` **NÃO** está listado (deve estar ignorado)
- ❌ `bin/` e `obj/` **NÃO** estão listados

Se `appsettings.json` aparecer em verde:
```bash
# Remova do stage
git rm --cached SuporteApi/appsettings.json

# Verifique novamente
git status
```

---

## Fazer o Primeiro Commit

### 1. Criar o Commit Inicial

```bash
git commit -m "feat: commit inicial do Sistema de Suporte Técnico

- Adiciona API REST completa com .NET 8.0
- Adiciona cliente Web (ASP.NET MVC)
- Adiciona cliente Mobile (Blazor WASM)
- Adiciona cliente Desktop (WPF)
- Integração com OpenAI GPT-4o-mini
- Documentação completa
- Licença MIT
"
```

Você verá:
```
[main (root-commit) abc1234] feat: commit inicial...
 XX files changed, YYYY insertions(+)
 create mode 100644 README.md
 ...
```

### 2. Renomear Branch para main (se necessário)

```bash
# Verificar nome da branch atual
git branch

# Se estiver como "master", renomear para "main"
git branch -M main
```

---

## Enviar para o GitHub

### 1. Conectar ao Repositório Remoto

Substitua `SEU-USUARIO` pelo seu username do GitHub:

```bash
git remote add origin https://github.com/SEU-USUARIO/sistema-suporte-ti.git
```

### 2. Verificar Conexão

```bash
git remote -v
```

Deve mostrar:
```
origin  https://github.com/SEU-USUARIO/sistema-suporte-ti.git (fetch)
origin  https://github.com/SEU-USUARIO/sistema-suporte-ti.git (push)
```

### 3. Enviar para o GitHub (Push)

```bash
git push -u origin main
```

**Na primeira vez**, o Git pode pedir suas credenciais do GitHub:

**Opção 1: Token de Acesso Pessoal (Recomendado)**

1. Acesse: https://github.com/settings/tokens
2. Clique em "Generate new token (classic)"
3. Marque o escopo: `repo`
4. Copie o token gerado
5. Cole como senha quando solicitado

**Opção 2: GitHub CLI**

```bash
# Instale o GitHub CLI
winget install GitHub.cli

# Autentique
gh auth login
```

Após autenticar, o push será concluído:
```
Enumerating objects: XX, done.
Counting objects: 100% (XX/XX), done.
Delta compression using up to X threads
Compressing objects: 100% (XX/XX), done.
Writing objects: 100% (XX/XX), XX.XX MiB | XX.XX MiB/s, done.
Total XX (delta X), reused 0 (delta 0), pack-reused 0
To https://github.com/SEU-USUARIO/sistema-suporte-ti.git
 * [new branch]      main -> main
Branch 'main' set up to track remote branch 'main' from 'origin'.
```

---

## Verificações Finais

### 1. Acessar seu Repositório no GitHub

Abra: `https://github.com/SEU-USUARIO/sistema-suporte-ti`

### 2. Verificar se Está Tudo Certo

✅ **Deve aparecer:**
- README.md formatado e bonito
- Estrutura de pastas completa
- Arquivos de documentação
- Badge de licença

❌ **NÃO deve aparecer:**
- `appsettings.json` com chaves reais
- Pastas `bin/` ou `obj/`
- Arquivos `.vs/`

### 3. Testar Links

Clique em:
- [CONTRIBUTING.md](CONTRIBUTING.md) - Deve abrir
- [SECURITY.md](SECURITY.md) - Deve abrir
- [LICENSE](LICENSE) - Deve abrir

---

## Próximos Passos

### 1. Adicionar Topics (Tags)

No seu repositório, clique em ⚙️ (Settings) e adicione topics:

```
csharp
dotnet
asp-net-core
blazor
wpf
entity-framework
sql-server
jwt
openai
rest-api
support-system
ticket-system
academic-project
```

### 2. Adicionar About

No topo do repositório, clique em ⚙️ e preencha:

**Description:**
```
Sistema de gestão de chamados de TI com IA integrada
```

**Website:**
```
https://github.com/SEU-USUARIO/sistema-suporte-ti
```

**Topics:** (já adicionados acima)

### 3. Criar Releases

1. Vá em **Releases** → **Create a new release**
2. Tag version: `v1.0.0`
3. Release title: `v1.0.0 - Lançamento Inicial`
4. Descrição: Copie do [CHANGELOG.md](CHANGELOG.md)
5. Clique em **Publish release**

### 4. Proteger a Branch Main

**Settings** → **Branches** → **Add rule**:
- Branch name pattern: `main`
- ☑️ Require pull request reviews before merging
- ☑️ Require status checks to pass

### 5. Adicionar ao seu Perfil

Se quiser destacar este projeto:

1. Vá no seu perfil: `https://github.com/SEU-USUARIO`
2. Clique em **Customize your pins**
3. Selecione `sistema-suporte-ti`

---

## 📝 Comandos Git Úteis para o Dia a Dia

### Fazer Mudanças Futuras

```bash
# 1. Ver o que mudou
git status

# 2. Adicionar mudanças
git add .
# ou arquivo específico
git add README.md

# 3. Commitar
git commit -m "feat: adiciona nova funcionalidade X"

# 4. Enviar para GitHub
git push
```

### Ver Histórico

```bash
# Ver commits
git log

# Ver diferenças
git diff

# Ver branches
git branch
```

### Criar Nova Branch (Feature)

```bash
# Criar e mudar para nova branch
git checkout -b feature/nova-funcionalidade

# Fazer mudanças...
git add .
git commit -m "feat: implementa nova funcionalidade"

# Enviar branch
git push -u origin feature/nova-funcionalidade
```

### Atualizar do GitHub

```bash
# Baixar mudanças
git pull
```

---

## ❓ Problemas Comuns

### "Permission denied"

**Causa:** Credenciais incorretas ou expiradas

**Solução:** Use um Personal Access Token em vez de senha

### "File too large"

**Causa:** Arquivo maior que 100MB

**Solução:**
```bash
# Remover do histórico
git rm --cached caminho/arquivo-grande

# Adicionar ao .gitignore
echo "caminho/arquivo-grande" >> .gitignore

# Commitar
git add .gitignore
git commit -m "chore: remove arquivo grande"
```

### "Appsettings.json foi enviado por engano"

**Solução:**
```bash
# Remover do repositório (mantém local)
git rm --cached SuporteApi/appsettings.json

# Commitar remoção
git commit -m "chore: remove appsettings.json do versionamento"

# Enviar
git push
```

⚠️ **IMPORTANTE**: Se já enviou, o arquivo ainda existe no histórico. Considere:
1. Gerar nova chave OpenAI
2. Mudar SecretKey do JWT
3. Use BFG Repo-Cleaner para limpar histórico (avançado)

---

## 🎉 Parabéns!

Seu projeto está no GitHub! 🚀

Agora você pode:
- ✅ Compartilhar com recrutadores
- ✅ Mostrar em seu portfólio
- ✅ Receber contribuições
- ✅ Usar em seu currículo

**Link para compartilhar:**
```
https://github.com/SEU-USUARIO/sistema-suporte-ti
```

---

## 📚 Recursos Adicionais

- [Documentação Git](https://git-scm.com/doc)
- [GitHub Guides](https://guides.github.com/)
- [Git Cheat Sheet](https://training.github.com/downloads/pt_BR/github-git-cheat-sheet/)
- [Conventional Commits](https://www.conventionalcommits.org/pt-br/)

---

**Dúvidas?** Abra uma [Issue](../../issues) ou [Discussion](../../discussions)!
