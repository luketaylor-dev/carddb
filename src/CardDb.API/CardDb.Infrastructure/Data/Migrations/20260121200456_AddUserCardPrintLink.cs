using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CardDb.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserCardPrintLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserCards_UserId_CardId_CardSetId",
                table: "UserCards");

            migrationBuilder.AddColumn<Guid>(
                name: "CardPrintId",
                table: "UserCards",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserCards_CardPrintId",
                table: "UserCards",
                column: "CardPrintId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCards_UserId_CardId_CardPrintId",
                table: "UserCards",
                columns: new[] { "UserId", "CardId", "CardPrintId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_UserCards_CardPrints_CardPrintId",
                table: "UserCards",
                column: "CardPrintId",
                principalTable: "CardPrints",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserCards_CardPrints_CardPrintId",
                table: "UserCards");

            migrationBuilder.DropIndex(
                name: "IX_UserCards_CardPrintId",
                table: "UserCards");

            migrationBuilder.DropIndex(
                name: "IX_UserCards_UserId_CardId_CardPrintId",
                table: "UserCards");

            migrationBuilder.DropColumn(
                name: "CardPrintId",
                table: "UserCards");

            migrationBuilder.CreateIndex(
                name: "IX_UserCards_UserId_CardId_CardSetId",
                table: "UserCards",
                columns: new[] { "UserId", "CardId", "CardSetId" },
                unique: true);
        }
    }
}
