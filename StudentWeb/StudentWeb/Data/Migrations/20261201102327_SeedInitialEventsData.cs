#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentWeb.Migrations
{
    using System;
    using Microsoft.EntityFrameworkCore.Migrations;
    /// <inheritdoc />
    public partial class SeedInitialEventsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Description", "ImageUrl", "IsDeleted", "Location", "Name", "StartDate" },
                values: new object[,]
                {
                    { new Guid("a1111111-1111-1111-1111-111111111111"), "Conference dedicated to modern technologies, software development and innovation.", "/images/events/tech-conference.png", false, "Plovdiv, Bulgaria", "Tech Conference 2027", new DateTime(2027, 3, 15, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("a2222222-2222-2222-2222-222222222222"), "A practical workshop covering HTML, CSS, JavaScript and ASP.NET Core.", "/images/events/web-workshop.png", false, "Sofia, Bulgaria", "Web Development Workshop", new DateTime(2027, 4, 10, 11, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("a3333333-3333-3333-3333-333333333333"), "A programming competition where students can demonstrate their coding and problem-solving skills.", "/images/events/programming-contest.png", false, "Plovdiv University, Bulgaria", "Student Programming Contest", new DateTime(2027, 5, 5, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("a4444444-4444-4444-4444-444444444444"), "An introductory seminar about artificial intelligence, machine learning and their real-world applications.", "/images/events/ai-seminar.png", false, "Varna, Bulgaria", "AI and Machine Learning Seminar", new DateTime(2027, 6, 12, 14, 0, 0, 0, DateTimeKind.Unspecified) },
                    { new Guid("a5555555-5555-5555-5555-555555555555"), "A meetup for game development enthusiasts interested in Unity, C# and modern game design.", "/images/events/game-development.png", false, "Burgas, Bulgaria", "Game Development Meetup", new DateTime(2027, 7, 20, 16, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("a1111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("a2222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("a3333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("a4444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Events",
                keyColumn: "Id",
                keyValue: new Guid("a5555555-5555-5555-5555-555555555555"));
        }
    }
}
