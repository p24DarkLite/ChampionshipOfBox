using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChampionshipOfBox.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Boxers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Boxers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Battles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Rounds = table.Column<int>(type: "int", nullable: false),
                    WinnerBoxerId = table.Column<int>(type: "int", nullable: false),
                    LoserBoxerId = table.Column<int>(type: "int", nullable: false),
                    RefereePoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Battles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Battles_Boxers_LoserBoxerId",
                        column: x => x.LoserBoxerId,
                        principalTable: "Boxers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Battles_Boxers_WinnerBoxerId",
                        column: x => x.WinnerBoxerId,
                        principalTable: "Boxers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Battles_LoserBoxerId",
                table: "Battles",
                column: "LoserBoxerId");

            migrationBuilder.CreateIndex(
                name: "IX_Battles_WinnerBoxerId",
                table: "Battles",
                column: "WinnerBoxerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Battles");

            migrationBuilder.DropTable(
                name: "Boxers");
        }
    }
}
