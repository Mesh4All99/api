using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence_Layer.Migrations
{
    /// <inheritdoc />
    public partial class added_Relation_SubCategory_PlaceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "PlaceDetails",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddColumn<int>(
                name: "SubCategoryId",
                table: "PlaceDetails",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PlaceDetails_SubCategoryId",
                table: "PlaceDetails",
                column: "SubCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceDetails_SubCategory_SubCategoryId",
                table: "PlaceDetails",
                column: "SubCategoryId",
                principalTable: "SubCategory",
                principalColumn: "SubCategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlaceDetails_SubCategory_SubCategoryId",
                table: "PlaceDetails");

            migrationBuilder.DropIndex(
                name: "IX_PlaceDetails_SubCategoryId",
                table: "PlaceDetails");

            migrationBuilder.DropColumn(
                name: "SubCategoryId",
                table: "PlaceDetails");

            migrationBuilder.AlterColumn<int>(
                name: "Type",
                table: "PlaceDetails",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");
        }
    }
}
