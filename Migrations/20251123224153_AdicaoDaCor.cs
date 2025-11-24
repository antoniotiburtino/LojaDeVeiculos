using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LojaDeVeiculos.Migrations
{
    /// <inheritdoc />
    public partial class AdicaoDaCor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Cor",
                table: "Veiculos",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cor",
                table: "Veiculos");
        }
    }
}
