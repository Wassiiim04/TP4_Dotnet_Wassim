using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DotnetTP.Migrations;

/// <inheritdoc />
public partial class _20261126192023_SeedCatalog : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Genres",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Genres",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Genres",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Movies",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.InsertData(
            table: "Genres",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 6, "Action" },
                { 7, "Drame" },
                { 8, "Science-fiction" }
            });

        migrationBuilder.InsertData(
            table: "Movies",
            columns: new[] { "Id", "GenreId", "IsAvailable", "Name" },
            values: new object[,]
            {
                { 1, 8, true, "Inception" },
                { 2, 6, true, "Gladiator" },
                { 3, 8, true, "Interstellar" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "Genres",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Movies",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Movies",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Movies",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Genres",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Genres",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "Movies",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.InsertData(
            table: "Genres",
            columns: new[] { "Id", "Name" },
            values: new object[,]
            {
                { 1, "Action" },
                { 2, "Drame" },
                { 3, "Comédie" }
            });
    }
}
