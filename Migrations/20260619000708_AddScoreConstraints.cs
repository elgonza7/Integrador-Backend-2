using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Integrador.Migrations
{
    /// <inheritdoc />
    public partial class AddScoreConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Points",
                table: "Scores",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "Scores",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_PlayerName",
                table: "Scores",
                column: "PlayerName");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Scores_Level_Min1",
                table: "Scores",
                sql: "Level >= 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Scores_Points_NonNegative",
                table: "Scores",
                sql: "Points >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Scores_PlayerName",
                table: "Scores");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Scores_Level_Min1",
                table: "Scores");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Scores_Points_NonNegative",
                table: "Scores");

            migrationBuilder.AlterColumn<int>(
                name: "Points",
                table: "Scores",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldDefaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Level",
                table: "Scores",
                type: "INTEGER",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldDefaultValue: 1);
        }
    }
}
