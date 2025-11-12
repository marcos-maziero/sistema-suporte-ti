-- Script para RESETAR senhas dos usuários
-- Hash SHA256 já calculado

USE SuporteDb;
GO

-- RESETAR SENHA DO ADMIN
UPDATE Usuarios 
SET PasswordHash = 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=',
    Ativo = 1,
    SenhaHash = ''
WHERE Email = 'admin@pim.local';

-- RESETAR SENHA DO TÉCNICO  
UPDATE Usuarios 
SET PasswordHash = 'Ou5LS0x5xGF6VpC1RqWNFYCKP6b9L/RH1K1kQnLpGHs=',
    Ativo = 1,
    SenhaHash = ''
WHERE Email = 'tecnico@pim.local';

-- RESETAR SENHA DO ALUNO
UPDATE Usuarios 
SET PasswordHash = '+Lx/4s2IqQyHqJCJqL0fF7F3cqSHJQz0fQ9hqCQ7xLg=',
    Ativo = 1,
    SenhaHash = ''
WHERE Email = 'aluno@pim.local';

GO

-- Verificar usuários
SELECT 
    Id,
    Nome,
    Email,
    Role,
    Ativo,
    CASE Email
        WHEN 'admin@pim.local' THEN 'Admin@123'
        WHEN 'tecnico@pim.local' THEN 'Tecnico@123'
        WHEN 'aluno@pim.local' THEN 'Aluno@123'
    END AS Senha,
    CriadoEm
FROM Usuarios
ORDER BY Id;

GO

PRINT '✅ Senhas resetadas com sucesso!';
PRINT '   admin@pim.local -> Admin@123';
PRINT '   tecnico@pim.local -> Tecnico@123';
PRINT '   aluno@pim.local -> Aluno@123';
GO
