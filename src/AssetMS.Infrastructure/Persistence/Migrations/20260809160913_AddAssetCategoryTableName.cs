using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssetMS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAssetCategoryTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assets_AssetCategories_CategoryId",
                table: "assets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AssetCategories",
                table: "AssetCategories");

            migrationBuilder.RenameTable(
                name: "AssetCategories",
                newName: "asset_categories");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "asset_categories",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "asset_categories",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_asset_categories",
                table: "asset_categories",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_IsActive",
                table: "asset_categories",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_asset_categories_Name",
                table: "asset_categories",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_assets_asset_categories_CategoryId",
                table: "assets",
                column: "CategoryId",
                principalTable: "asset_categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_assets_asset_categories_CategoryId",
                table: "assets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_asset_categories",
                table: "asset_categories");

            migrationBuilder.DropIndex(
                name: "IX_asset_categories_IsActive",
                table: "asset_categories");

            migrationBuilder.DropIndex(
                name: "IX_asset_categories_Name",
                table: "asset_categories");

            migrationBuilder.RenameTable(
                name: "asset_categories",
                newName: "AssetCategories");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AssetCategories",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "AssetCategories",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AssetCategories",
                table: "AssetCategories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_assets_AssetCategories_CategoryId",
                table: "assets",
                column: "CategoryId",
                principalTable: "AssetCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
