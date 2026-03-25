using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Persistence_Layer.Migrations
{
    /// <inheritdoc />
    public partial class smallModifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReaction_AspNetUsers_UserId",
                table: "ReviewReaction");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReaction_Reviews_ReviewId",
                table: "ReviewReaction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReviewReaction",
                table: "ReviewReaction");

            migrationBuilder.RenameTable(
                name: "ReviewReaction",
                newName: "ReviewReactions");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReaction_UserId_Type",
                table: "ReviewReactions",
                newName: "IX_ReviewReactions_UserId_Type");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReaction_ReviewId",
                table: "ReviewReactions",
                newName: "IX_ReviewReactions_ReviewId");

            migrationBuilder.AlterColumn<Guid>(
                name: "Id",
                table: "ReviewReactions",
                type: "uuid",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer")
                .OldAnnotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReviewReactions",
                table: "ReviewReactions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReactions_AspNetUsers_UserId",
                table: "ReviewReactions",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReactions_Reviews_ReviewId",
                table: "ReviewReactions",
                column: "ReviewId",
                principalTable: "Reviews",
                principalColumn: "ReviewId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReactions_AspNetUsers_UserId",
                table: "ReviewReactions");

            migrationBuilder.DropForeignKey(
                name: "FK_ReviewReactions_Reviews_ReviewId",
                table: "ReviewReactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReviewReactions",
                table: "ReviewReactions");

            migrationBuilder.RenameTable(
                name: "ReviewReactions",
                newName: "ReviewReaction");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReactions_UserId_Type",
                table: "ReviewReaction",
                newName: "IX_ReviewReaction_UserId_Type");

            migrationBuilder.RenameIndex(
                name: "IX_ReviewReactions_ReviewId",
                table: "ReviewReaction",
                newName: "IX_ReviewReaction_ReviewId");

            migrationBuilder.AlterColumn<int>(
                name: "Id",
                table: "ReviewReaction",
                type: "integer",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uuid")
                .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReviewReaction",
                table: "ReviewReaction",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReaction_AspNetUsers_UserId",
                table: "ReviewReaction",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReviewReaction_Reviews_ReviewId",
                table: "ReviewReaction",
                column: "ReviewId",
                principalTable: "Reviews",
                principalColumn: "ReviewId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
