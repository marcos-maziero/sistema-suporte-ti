# Security Policy

## 🔒 Política de Segurança

### Versões Suportadas

| Versão | Suportada          |
| ------ | ------------------ |
| 1.0.x  | :white_check_mark: |
| < 1.0  | :x:                |

---

## 🐛 Reportando Vulnerabilidades

Se você descobriu uma vulnerabilidade de segurança, **NÃO** abra uma issue pública.

### Como Reportar

1. **Email**: Envie um email para [seu-email@exemplo.com] com:
   - Descrição detalhada da vulnerabilidade
   - Passos para reproduzir
   - Impacto potencial
   - Sugestão de correção (se tiver)

2. **Resposta**: Você receberá uma resposta em até 48 horas

3. **Correção**: Trabalharemos para corrigir a vulnerabilidade ASAP

4. **Créditos**: Você será creditado na correção (se desejar)

---

## 🛡️ Boas Práticas de Segurança

### Para Usuários

- ✅ **Nunca compartilhe** senhas ou tokens
- ✅ **Use senhas fortes** com caracteres especiais
- ✅ **Mantenha o sistema atualizado**
- ✅ **Configure HTTPS** em produção
- ✅ **Faça backup** regular do banco de dados

### Para Desenvolvedores

- ✅ **Nunca commite** `appsettings.json` com dados reais
- ✅ **Use variáveis de ambiente** para dados sensíveis
- ✅ **Valide todas entradas** de usuário
- ✅ **Use prepared statements** (EF Core já faz isso)
- ✅ **Mantenha dependências atualizadas**

---

## ⚠️ Limitações Conhecidas

Este é um projeto **acadêmico** com as seguintes limitações de segurança:

### Críticas (Devem ser corrigidas para produção)

- ❌ **Hash de senhas**: Usa SHA-256 sem salt
  - **Risco**: Rainbow table attacks
  - **Solução**: Migrar para bcrypt ou Argon2

- ❌ **Rate Limiting**: Não implementado
  - **Risco**: Brute force em login
  - **Solução**: ASP.NET Core Rate Limiting

- ❌ **Token Blacklist**: Não há revogação de tokens
  - **Risco**: Tokens comprometidos válidos até expirar
  - **Solução**: Redis + blacklist

### Moderadas (Recomendadas para produção)

- ⚠️ **Logs**: Apenas Console.WriteLine
  - **Solução**: Serilog/NLog com níveis apropriados

- ⚠️ **Criptografia em repouso**: Dados não criptografados
  - **Solução**: TDE (Transparent Data Encryption)

- ⚠️ **CORS**: Configurado para aceitar qualquer origem
  - **Solução**: Restringir origens específicas

### Baixas (Opcionais)

- 💡 **2FA**: Não implementado
- 💡 **Auditoria**: Logs básicos
- 💡 **Refresh Tokens**: Não implementados

---

## 🔐 Checklist de Segurança para Produção

Antes de colocar em produção, garanta:

### Infraestrutura
- [ ] HTTPS habilitado (certificado SSL/TLS)
- [ ] Firewall configurado
- [ ] Banco de dados com acesso restrito
- [ ] Backup automático configurado
- [ ] Monitoramento ativo

### Aplicação
- [ ] Senhas com bcrypt/Argon2
- [ ] Rate limiting implementado
- [ ] CORS restrito a domínios conhecidos
- [ ] Validação de entrada em todos os endpoints
- [ ] Logs estruturados (sem dados sensíveis)
- [ ] Variáveis de ambiente para segredos
- [ ] Dependências atualizadas
- [ ] Testes de segurança realizados

### Compliance
- [ ] LGPD - Política de privacidade
- [ ] Termos de uso
- [ ] Consentimento de dados
- [ ] Direito ao esquecimento implementado

---

## 📚 Recursos de Segurança

### Referências
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [ASP.NET Core Security](https://docs.microsoft.com/aspnet/core/security/)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)

### Ferramentas Recomendadas
- **OWASP ZAP**: Testes de segurança
- **SonarQube**: Análise de código
- **Snyk**: Vulnerabilidades em dependências
- **Azure Security Center**: Monitoramento

---

## 📝 Histórico de Vulnerabilidades

Nenhuma vulnerabilidade reportada até o momento.

---

## 🙏 Agradecimentos

Agradecemos a todos que reportam vulnerabilidades de forma responsável!

---

**Última atualização**: Novembro 2025
