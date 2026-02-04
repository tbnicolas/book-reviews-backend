using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace book_reviews_backend.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Title = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Author = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Category = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Summary = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CoverUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Username = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BookId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UserId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Username = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "Author", "Category", "CoverUrl", "CreatedAt", "Summary", "Title" },
                values: new object[,]
                {
                    { "1", "J. R. R. Tolkien", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780261103344-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bilbo Baggins is pulled into an unexpected adventure filled with dwarves, dragons, and ancient treasure.", "The Hobbit" },
                    { "18", "Neal Stephenson", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780553380958-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A fast, weird ride through a hyper-connected world where language and code become weapons.", "Snow Crash" },
                    { "17", "Dan Simmons", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780553283686-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Seven pilgrims travel to a deadly world to face the Shrike and the secrets of Hyperion.", "Hyperion" },
                    { "16", "William Gibson", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780441569595-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A washed-up hacker is hired for a final job that reshaped the cyberpunk genre.", "Neuromancer" },
                    { "15", "Orson Scott Card", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780812550702-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A gifted child is trained through brutal simulations to defend humanity from alien invasion.", "Ender's Game" },
                    { "14", "Isaac Asimov", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780553293357-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A visionary mathematician attempts to preserve knowledge as a galactic empire collapses.", "Foundation" },
                    { "13", "Frank Herbert", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780441172719-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Politics, prophecy, and ecology collide on Arrakis, the desert world that controls the spice.", "Dune" },
                    { "12", "Terry Pratchett", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780552124751-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A hapless wizard and a tourist stumble through Discworld in a satirical fantasy adventure.", "The Colour of Magic" },
                    { "11", "J. K. Rowling", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780590353427-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A boy discovers he is a wizard and enters a world of magic, mystery, and friendship.", "Harry Potter and the Sorcerer's Stone" },
                    { "10", "Neil Gaiman", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780062572233-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Old gods and new idols collide across America as Shadow is pulled into a hidden war.", "American Gods" },
                    { "9", "Scott Lynch", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780553588941-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A brilliant thief navigates a dangerous underworld of cons, gangs, and revenge in Camorr.", "The Lies of Locke Lamora" },
                    { "8", "Robin Hobb", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780553573398-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A royal bastard is trained as an assassin while court intrigue threatens the kingdom.", "Assassin's Apprentice" },
                    { "7", "Robert Jordan", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780812511819-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A rural youth is swept into a vast conflict where fate and prophecy reshape the world.", "The Eye of the World" },
                    { "6", "Brandon Sanderson", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780765326355-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "On a storm-lashed world, broken people and ancient oaths collide with a coming cataclysm.", "The Way of Kings" },
                    { "5", "Brandon Sanderson", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780765311788-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A crew of rebels challenges an immortal tyrant using a unique metal-based magic system.", "Mistborn: The Final Empire" },
                    { "4", "Patrick Rothfuss", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780756404741-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Kvothe recounts his rise from tragedy to legend—musician, magician, and notorious hero.", "The Name of the Wind" },
                    { "3", "George R. R. Martin", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780553593716-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Noble houses clash for power as winter approaches and ancient threats awaken beyond the Wall.", "A Game of Thrones" },
                    { "2", "J. R. R. Tolkien", "Fantasy", "https://covers.openlibrary.org/b/isbn/9780261102354-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Frodo begins a perilous journey to destroy the One Ring before darkness consumes Middle-earth.", "The Fellowship of the Ring" },
                    { "19", "James S. A. Corey", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780316129084-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A captain and a detective unravel a solar-system conspiracy that could ignite war.", "Leviathan Wakes" },
                    { "20", "Andy Weir", "Sci-Fi", "https://covers.openlibrary.org/b/isbn/9780593135204-L.jpg", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "A lone astronaut wakes up far from Earth with one mission: save humanity from extinction.", "Project Hail Mary" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_BookId",
                table: "Reviews",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
