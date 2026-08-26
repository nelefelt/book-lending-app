using BookLending.Api.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookLending.Api.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20260825182700_OneActiveLoanPerCopy")]
    public partial class OneActiveLoanPerCopy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Loans_OneActivePerCopy",
                table: "Loans",
                column: "BookCopyId",
                unique: true,
                filter: "ReturnedAt IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Loans_OneActivePerCopy",
                table: "Loans");
        }
    }
}
