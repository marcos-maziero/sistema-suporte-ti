-- Script para corrigir coluna Ativo dos usuários existentes
USE SuporteDb;
GO

-- Atualizar todos usuários para Ativo = 1
UPDATE Usuarios SET Ativo = 1;
GO

-- Limpar coluna SenhaHash (é um alias para PasswordHash)
UPDATE Usuarios SET SenhaHash = '';
GO

-- Verificar se há usuário admin
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'admin@pim.local')
BEGIN
    -- Inserir Admin se não existir
    -- Senha: Admin@123
    -- Hash SHA256: jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
    INSERT INTO Usuarios (Nome, Email, PasswordHash, Role, CriadoEm, Ativo, SenhaHash)
    VALUES ('Administrador', 'admin@pim.local', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', GETDATE(), 1, '');
END
ELSE
BEGIN
    -- Atualizar senha do admin se já existir
    UPDATE Usuarios 
    SET PasswordHash = 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 
        Ativo = 1,
        SenhaHash = ''
    WHERE Email = 'admin@pim.local';
END
GO

-- Mostrar todos os usuários
SELECT Id, Nome, Email, Role, Ativo, CriadoEm FROM Usuarios;
GO
