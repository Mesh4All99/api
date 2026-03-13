using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Persistence_Layer.Migrations
{
    /// <inheritdoc />
    public partial class EditToRequset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Places_Requests_PlaceId",
                table: "Places");

            migrationBuilder.AddColumn<int>(
                name: "PlaceId1",
                table: "Rates",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "PlaceId",
                table: "Places",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateIndex(
                name: "IX_Rates_PlaceId1",
                table: "Rates",
                column: "PlaceId1");

            migrationBuilder.CreateIndex(
                name: "IX_Places_RequestId",
                table: "Places",
                column: "RequestId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Requests_RequestId",
                table: "Places",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Rates_Places_PlaceId1",
                table: "Rates",
                column: "PlaceId1",
                principalTable: "Places",
                principalColumn: "PlaceId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Places_Requests_RequestId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Rates_Places_PlaceId1",
                table: "Rates");

            migrationBuilder.DropIndex(
                name: "IX_Rates_PlaceId1",
                table: "Rates");

            migrationBuilder.DropIndex(
                name: "IX_Places_RequestId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "PlaceId1",
                table: "Rates");

            migrationBuilder.AlterColumn<int>(
                name: "PlaceId",
                table: "Places",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Requests_PlaceId",
                table: "Places",
                column: "PlaceId",
                principalTable: "Requests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
