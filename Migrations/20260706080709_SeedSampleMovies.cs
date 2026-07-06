using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MovieReviewAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedSampleMovies : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "AverageRating", "CreatedAt", "Description", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, 0.00m, new DateTime(2026, 7, 6, 8, 7, 8, 98, DateTimeKind.Utc).AddTicks(8449), "A thief who steals corporate secrets through the use of dream-sharing technology is given the inverse task of planting an idea into the mind of a C.E.O.", 2010, "Inception" },
                    { 2, 0.00m, new DateTime(2026, 7, 6, 8, 7, 8, 98, DateTimeKind.Utc).AddTicks(9435), "When Earth becomes uninhabitable, a team of explorers travels through a wormhole in space in an attempt to ensure humanity's survival.", 2014, "Interstellar" },
                    { 3, 0.00m, new DateTime(2026, 7, 6, 8, 7, 8, 98, DateTimeKind.Utc).AddTicks(9438), "When the menace known as the Joker wreaks havoc and chaos on the people of Gotham, Batman must accept one of the greatest psychological and physical tests of his ability to fight injustice.", 2008, "The Dark Knight" },
                    { 4, 0.00m, new DateTime(2026, 7, 6, 8, 7, 8, 98, DateTimeKind.Utc).AddTicks(9440), "A paraplegic Marine dispatched to the moon Pandora on a unique mission becomes torn between following his orders and protecting the world he feels is his home.", 2009, "Avatar" },
                    { 5, 0.00m, new DateTime(2026, 7, 6, 8, 7, 8, 98, DateTimeKind.Utc).AddTicks(9441), "A seventeen-year-old aristocrat falls in love with a kind but poor artist aboard the luxurious, ill-fated R.M.S. Titanic.", 1997, "Titanic" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                table: "Movies",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Movies",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
