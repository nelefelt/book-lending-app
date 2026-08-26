using BookLending.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookLending.Api.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260825183500_RenameActiveLoanIndex")]
    public partial class RenameActiveLoanIndex : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Loans_OneActivePerCopy",
                table: "Loans");

            migrationBuilder.CreateIndex(
                name: "UX_Loans_Active_BookCopyId",
                table: "Loans",
                column: "BookCopyId",
                unique: true,
                filter: "ReturnedAt IS NULL");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Loans_Active_BookCopyId",
                table: "Loans");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_OneActivePerCopy",
                table: "Loans",
                column: "BookCopyId",
                unique: true,
                filter: "ReturnedAt IS NULL");
        }
    }
}
