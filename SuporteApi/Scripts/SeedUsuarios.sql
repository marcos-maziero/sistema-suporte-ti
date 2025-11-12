-- Script para inserir usuários padrão no sistema de suporte
-- Executar após criar o banco de dados

USE SuporteDb;
GO

-- Inserir Admin
-- Senha: Admin@123
-- Hash SHA256: jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=
INSERT INTO Usuarios (Nome, Email, PasswordHash, Role, CriadoEm)
VALUES ('Administrador', 'admin@pim.local', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 'Admin', GETDATE());

-- Inserir User
-- Senha: Aluno@123
-- Hash SHA256: +Lx/4s2IqQyHqJCJqL0fF7F3cqSHJQz0fQ9hqCQ7xLg=
INSERT INTO Usuarios (Nome, Email, PasswordHash, Role, CriadoEm)
VALUES ('Aluno', 'aluno@pim.local', '+Lx/4s2IqQyHqJCJqL0fF7F3cqSHJQz0fQ9hqCQ7xLg=', 'User', GETDATE());

GO

SELECT * FROM Usuarios;
GO
