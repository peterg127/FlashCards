using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlashCards.Api.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddLectureTimingFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardResults_Cards_CardId",
                table: "CardResults");

            migrationBuilder.AddForeignKey(
                name: "FK_CardResults_Cards_CardId",
                table: "CardResults",
                column: "CardId",
                principalTable: "Cards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardResults_Cards_CardId",
                table: "CardResults");

            migrationBuilder.AddForeignKey(
                name: "FK_CardResults_Cards_CardId",
                table: "CardResults",
                column: "CardId",
                principalTable: "Cards",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
