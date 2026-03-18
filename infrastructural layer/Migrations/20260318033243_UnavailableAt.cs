using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence_Layer.Migrations
{
    /// <inheritdoc />
    public partial class UnavailableAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "WeekendDays",
                table: "Places",
                newName: "UnavailableAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UnavailableAt",
                table: "Places",
                newName: "WeekendDays");
        }
    }
}
