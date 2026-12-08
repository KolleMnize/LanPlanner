using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LanPlanner.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGameNameUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "games",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.CreateIndex(
                name: "IX_games_NameNormalized",
                table: "games",
                column: "NameNormalized",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_games_NameNormalized",
                table: "games");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "games");
        }
    }
}
