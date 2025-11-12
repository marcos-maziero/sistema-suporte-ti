# ✅ Checklist de Segurança - ANTES de Subir para GitHub

Use este checklist para garantir que nenhuma informação sensível será exposta.

## 🔒 Informações Sensíveis

### Chaves e Tokens

- [ ] **OpenAI API Key** removida/substituída por placeholder
  - Arquivo: `SuporteApi/appsettings.json`
  - ❌ Nunca: `sk-proj-abc123...`
  - ✅ Use: `sk-proj-SEU_TOKEN_OPENAI_AQUI`

- [ ] **JWT Secret Key** substituída por exemplo genérico
  - Arquivo: `SuporteApi/appsettings.json`
  - ❌ Nunca: Sua chave real
  - ✅ Use: `SuaChaveSecretaMuitoLongaESeguraComMinimode32Caracteres`

- [ ] **Connection String** verificada
  - Arquivo: `SuporteApi/appsettings.json`
  - ✅ OK usar: `localhost\\SQLEXPRESS` (padrão)
  - ❌ Nunca: IPs públicos, senhas de produção

### Arquivos de Configuração

- [ ] **appsettings.json** está no `.gitignore`
  ```bash
  # Verificar
  git status
  # appsettings.json NÃO deve aparecer
  ```

- [ ] **appsettings.example.json** criado com exemplos seguros
  - ✅ Criado: `SuporteApi/appsettings.example.json`

- [ ] **.env.example** criado
  - ✅ Criado: `.env.example`

### Senhas e Credenciais

- [ ] **Usuários padrão** no código usam senhas de exemplo
  - ✅ OK: `Gestor@123`, `Tecnico@123`, `Usuario@123`
  - ℹ️ Essas senhas são seed inicial, OK para projeto acadêmico

- [ ] **Nenhuma senha pessoal** no código

## 📁 Estrutura de Arquivos

### Arquivos que DEVEM estar no .gitignore

- [ ] `appsettings.json`
- [ ] `appsettings.Development.json`
- [ ] `appsettings.Production.json`
- [ ] `*.user`
- [ ] `bin/` e `obj/`
- [ ] `.vs/`
- [ ] `*.suo`

### Arquivos que DEVEM estar no repositório

- [ ] `.gitignore`
- [ ] `README.md`
- [ ] `LICENSE`
- [ ] `CONTRIBUTING.md`
- [ ] `SECURITY.md`
- [ ] `CHANGELOG.md`
- [ ] `appsettings.example.json`
- [ ] `.env.example`

## 🔍 Verificação Manual

### 1. Buscar por Padrões Sensíveis

Execute no PowerShell na raiz do projeto:

```powershell
# Buscar por chaves OpenAI
Get-ChildItem -Recurse -Include *.cs,*.json,*.md | Select-String "sk-proj-" -SimpleMatch

# Buscar por palavras-chave sensíveis
Get-ChildItem -Recurse -Include *.cs,*.json,*.md | Select-String "password|senha|secret|apikey" -SimpleMatch
```

**Resultado esperado:**
- ✅ Apenas em arquivos `.example.json` com placeholders
- ✅ Apenas em documentação como exemplos
- ❌ Nunca em arquivos `.json` reais

### 2. Verificar Git Status

```bash
cd "c:\Users\Assupero\Desktop\pim\Pim (1)\ApiCsharp (1)\SistemaSuporteTI"
git status
```

**Arquivo `appsettings.json` NÃO deve aparecer!**

Se aparecer:
```bash
git rm --cached SuporteApi/appsettings.json
```

### 3. Testar .gitignore

```bash
# Adicionar tudo
git add .

# Verificar o que foi adicionado
git status

# Se appsettings.json aparecer em verde, PARE!
# Corrija o .gitignore e tente novamente
```

## 📝 Documentação

### Arquivos de Documentação Criados

- [ ] **README.md** - Documentação principal
  - Sem dados sensíveis
  - Com placeholders corretos
  - Links funcionando

- [ ] **MANUAL_USUARIO.md** - Manual do usuário
  - Sem dados pessoais
  - Screenshots genéricos

- [ ] **CONTRIBUTING.md** - Guia de contribuição
- [ ] **SECURITY.md** - Política de segurança
- [ ] **CHANGELOG.md** - Histórico de versões
- [ ] **LICENSE** - Licença MIT
- [ ] **GUIA_GITHUB.md** - Como subir para GitHub

### Verificar Links

No README.md, todos os links devem ser relativos:
- ✅ `[Manual](./docs/MANUAL_USUARIO.md)`
- ❌ `[Manual](C:\Users\...)`

## 🧪 Teste Final

### 1. Clone Fresh

Simule como outra pessoa veria:

```bash
# Ir para pasta temporária
cd C:\temp

# Fazer clone (se já enviou)
git clone https://github.com/SEU-USUARIO/sistema-suporte-ti.git

# Entrar na pasta
cd sistema-suporte-ti

# Verificar arquivos
dir
```

**Verificar:**
- [ ] README aparece formatado
- [ ] Não há `appsettings.json` com dados reais
- [ ] Há `appsettings.example.json`
- [ ] Documentação está acessível

### 2. Verificar Histórico Git

```bash
# Ver todos os commits
git log --all --oneline

# Buscar por segredos em commits antigos
git log -p | Select-String "sk-proj-|apikey" -SimpleMatch
```

Se encontrar algo sensível em commits antigos, considere limpar o histórico.

## ⚠️ O Que Fazer se Já Enviou Dados Sensíveis

### Se acabou de enviar (últimos minutos):

1. **Force push com commit corrigido:**
```bash
# Remover arquivo sensível
git rm --cached SuporteApi/appsettings.json

# Commitar
git commit --amend -m "Initial commit (sem dados sensíveis)"

# Force push (CUIDADO! Reescreve histórico)
git push -f origin main
```

### Se já passou muito tempo:

1. **Invalidar credenciais imediatamente:**
   - ✅ Gerar nova chave OpenAI
   - ✅ Trocar JWT Secret Key
   - ✅ Trocar senhas de banco (se houver)

2. **Limpar histórico (avançado):**
   - Use `git filter-branch` ou `BFG Repo-Cleaner`
   - Documentação: https://docs.github.com/pt/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository

3. **Considere criar novo repositório:**
   - Às vezes é mais simples começar do zero
   - Copie apenas arquivos limpos

## 📧 Notificação de Segurança

Se você acidentalmente expôs credenciais:

### Chaves OpenAI
1. Acesse: https://platform.openai.com/api-keys
2. Revogue a chave comprometida
3. Gere nova chave
4. Atualize localmente

### Senhas
1. Troque imediatamente
2. Verifique logs de acesso não autorizado
3. Considere adicionar 2FA

## ✅ Checklist Final

Antes de fazer `git push`:

- [ ] ✅ `.gitignore` configurado corretamente
- [ ] ✅ `appsettings.json` NÃO está no git
- [ ] ✅ `appsettings.example.json` criado
- [ ] ✅ Documentação sem dados sensíveis
- [ ] ✅ Nenhuma chave real no código
- [ ] ✅ README com placeholders
- [ ] ✅ `git status` não mostra arquivos sensíveis
- [ ] ✅ Todos os links funcionando
- [ ] ✅ Licença adicionada

## 🎉 Pronto para Publicar!

Se todos os itens acima estão marcados, você está pronto para:

```bash
git push -u origin main
```

---

## 📚 Recursos

- [Removing sensitive data - GitHub Docs](https://docs.github.com/pt/authentication/keeping-your-account-and-data-secure/removing-sensitive-data-from-a-repository)
- [Gitignore.io](https://www.toptal.com/developers/gitignore)
- [Git Secrets Tool](https://github.com/awslabs/git-secrets)

---

**Data da última revisão:** Novembro 2025

**Status:** ✅ APROVADO PARA PUBLICAÇÃO
