using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Persistence_Layer.Migrations
{
    /// <inheritdoc />
    public partial class Deleted_PlaceDetails_For_Good : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Favourites_AspNetUsers_IdentityUserId",
                table: "Favourites");

            migrationBuilder.DropForeignKey(
                name: "FK_PhoneNumbers_PlaceDetails_PlaceDetailsId",
                table: "PhoneNumbers");

            migrationBuilder.DropForeignKey(
                name: "FK_PlaceImages_PlaceDetails_PlaceDetailsId",
                table: "PlaceImages");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_PlaceDetails_PlaceDetailsId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Requests_RequestId",
                table: "Places");

            migrationBuilder.DropTable(
                name: "PlaceDetails");

            migrationBuilder.DropIndex(
                name: "IX_Places_PlaceDetailsId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_RequestId",
                table: "Places");

            migrationBuilder.RenameColumn(
                name: "PlaceDetailsId",
                table: "Places",
                newName: "SubCategoryId");

            migrationBuilder.RenameColumn(
                name: "PlaceDetailsId",
                table: "PlaceImages",
                newName: "PlaceId");

            migrationBuilder.RenameIndex(
                name: "IX_PlaceImages_PlaceDetailsId",
                table: "PlaceImages",
                newName: "IX_PlaceImages_PlaceId");

            migrationBuilder.RenameColumn(
                name: "PlaceDetailsId",
                table: "PhoneNumbers",
                newName: "PlaceId");

            migrationBuilder.RenameIndex(
                name: "IX_PhoneNumbers_PlaceDetailsId",
                table: "PhoneNumbers",
                newName: "IX_PhoneNumbers_PlaceId");

            migrationBuilder.RenameColumn(
                name: "IdentityUserId",
                table: "Favourites",
                newName: "UserId");

            migrationBuilder.AlterColumn<int>(
                name: "PlaceId",
                table: "Places",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Places",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Places",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "City",
                table: "Places",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CommericalRegisterationId",
                table: "Places",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Places",
                type: "text",
                maxLength: -1,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Places",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlaceName",
                table: "Places",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WorkingHours",
                table: "Places",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Places_CategoryId",
                table: "Places",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Places_CommericalRegisterationId",
                table: "Places",
                column: "CommericalRegisterationId");

            migrationBuilder.CreateIndex(
                name: "IX_Places_Email",
                table: "Places",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Places_SubCategoryId",
                table: "Places",
                column: "SubCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Favourites_AspNetUsers_UserId",
                table: "Favourites",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhoneNumbers_Places_PlaceId",
                table: "PhoneNumbers",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "PlaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceImages_Places_PlaceId",
                table: "PlaceImages",
                column: "PlaceId",
                principalTable: "Places",
                principalColumn: "PlaceId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Categories_CategoryId",
                table: "Places",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Registerations_CommericalRegisterationId",
                table: "Places",
                column: "CommericalRegisterationId",
                principalTable: "Registerations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Requests_PlaceId",
                table: "Places",
                column: "PlaceId",
                principalTable: "Requests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_SubCategory_SubCategoryId",
                table: "Places",
                column: "SubCategoryId",
                principalTable: "SubCategory",
                principalColumn: "SubCategoryId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Favourites_AspNetUsers_UserId",
                table: "Favourites");

            migrationBuilder.DropForeignKey(
                name: "FK_PhoneNumbers_Places_PlaceId",
                table: "PhoneNumbers");

            migrationBuilder.DropForeignKey(
                name: "FK_PlaceImages_Places_PlaceId",
                table: "PlaceImages");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Categories_CategoryId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Registerations_CommericalRegisterationId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_Requests_PlaceId",
                table: "Places");

            migrationBuilder.DropForeignKey(
                name: "FK_Places_SubCategory_SubCategoryId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_CategoryId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_CommericalRegisterationId",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_Email",
                table: "Places");

            migrationBuilder.DropIndex(
                name: "IX_Places_SubCategoryId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "CommericalRegisterationId",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "PlaceName",
                table: "Places");

            migrationBuilder.DropColumn(
                name: "WorkingHours",
                table: "Places");

            migrationBuilder.RenameColumn(
                name: "SubCategoryId",
                table: "Places",
                newName: "PlaceDetailsId");

            migrationBuilder.RenameColumn(
                name: "PlaceId",
                table: "PlaceImages",
                newName: "PlaceDetailsId");

            migrationBuilder.RenameIndex(
                name: "IX_PlaceImages_PlaceId",
                table: "PlaceImages",
                newName: "IX_PlaceImages_PlaceDetailsId");

            migrationBuilder.RenameColumn(
                name: "PlaceId",
                table: "PhoneNumbers",
                newName: "PlaceDetailsId");

            migrationBuilder.RenameIndex(
                name: "IX_PhoneNumbers_PlaceId",
                table: "PhoneNumbers",
                newName: "IX_PhoneNumbers_PlaceDetailsId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Favourites",
                newName: "IdentityUserId");

            migrationBuilder.AlterColumn<int>(
                name: "PlaceId",
                table: "Places",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.CreateTable(
                name: "PlaceDetails",
                columns: table => new
                {
                    PlaceDetailsId = table.Column<int>(type: "integer", nullable: false),
                    CommericalRegisterationId = table.Column<int>(type: "integer", nullable: false),
                    SubCategoryId = table.Column<int>(type: "integer", nullable: false),
                    Address = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    CategoryId = table.Column<int>(type: "integer", nullable: true),
                    City = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "text", maxLength: -1, nullable: true),
                    Email = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    PlaceName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    RequestId = table.Column<int>(type: "integer", nullable: false),
                    WorkingHours = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlaceDetails", x => x.PlaceDetailsId);
                    table.ForeignKey(
                        name: "FK_PlaceDetails_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId");
                    table.ForeignKey(
                        name: "FK_PlaceDetails_Registerations_CommericalRegisterationId",
                        column: x => x.CommericalRegisterationId,
                        principalTable: "Registerations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlaceDetails_Requests_PlaceDetailsId",
                        column: x => x.PlaceDetailsId,
                        principalTable: "Requests",
                        principalColumn: "RequestId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlaceDetails_SubCategory_SubCategoryId",
                        column: x => x.SubCategoryId,
                        principalTable: "SubCategory",
                        principalColumn: "SubCategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Places_PlaceDetailsId",
                table: "Places",
                column: "PlaceDetailsId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Places_RequestId",
                table: "Places",
                column: "RequestId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlaceDetails_CategoryId",
                table: "PlaceDetails",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PlaceDetails_CommericalRegisterationId",
                table: "PlaceDetails",
                column: "CommericalRegisterationId");

            migrationBuilder.CreateIndex(
                name: "IX_PlaceDetails_Email",
                table: "PlaceDetails",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlaceDetails_SubCategoryId",
                table: "PlaceDetails",
                column: "SubCategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Favourites_AspNetUsers_IdentityUserId",
                table: "Favourites",
                column: "IdentityUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhoneNumbers_PlaceDetails_PlaceDetailsId",
                table: "PhoneNumbers",
                column: "PlaceDetailsId",
                principalTable: "PlaceDetails",
                principalColumn: "PlaceDetailsId");

            migrationBuilder.AddForeignKey(
                name: "FK_PlaceImages_PlaceDetails_PlaceDetailsId",
                table: "PlaceImages",
                column: "PlaceDetailsId",
                principalTable: "PlaceDetails",
                principalColumn: "PlaceDetailsId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_PlaceDetails_PlaceDetailsId",
                table: "Places",
                column: "PlaceDetailsId",
                principalTable: "PlaceDetails",
                principalColumn: "PlaceDetailsId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Places_Requests_RequestId",
                table: "Places",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "RequestId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
