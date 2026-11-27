using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ScpPortal.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixPasswordResetExpiryType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "PasswordResetTokenExpiresAt",
                table: "User",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "PasswordResetTokenExpiresAt",
                table: "User",
                type: "integer",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
