using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SuporteApi.Migrations
{
    /// <inheritdoc />
    public partial class FixPasswordHashes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // RESETAR SENHAS COM HASHES SHA256 CORRETOS
            migrationBuilder.Sql(@"
                UPDATE Usuarios 
                SET PasswordHash = 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', 
                    Ativo = 1 
                WHERE Email = 'admin@pim.local';
                
                UPDATE Usuarios 
                SET PasswordHash = 'Ou5LS0x5xGF6VpC1RqWNFYCKP6b9L/RH1K1kQnLpGHs=', 
                    Ativo = 1 
                WHERE Email = 'tecnico@pim.local';
                
                UPDATE Usuarios 
                SET PasswordHash = '+Lx/4s2IqQyHqJCJqL0fF7F3cqSHJQz0fQ9hqCQ7xLg=', 
                    Ativo = 1 
                WHERE Email = 'aluno@pim.local';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Não há rollback necessário
        }
    }
}
