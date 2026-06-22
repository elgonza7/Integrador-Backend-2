using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Integrador.Migrations
{
    /// <inheritdoc />
    public partial class AddFactionToScore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Faction",
                table: "Scores",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                "UPDATE Scores SET Faction = CASE (ScoreId % 4) WHEN 0 THEN 'Dragones' WHEN 1 THEN 'Guardianes' WHEN 2 THEN 'Águilas' ELSE 'Sombras' END WHERE Faction IS NULL OR Faction = '';");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_Faction",
                table: "Scores",
                column: "Faction");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scores_Faction",
                table: "Scores");

            migrationBuilder.DropColumn(
                name: "Faction",
                table: "Scores");
        }
    }
}
