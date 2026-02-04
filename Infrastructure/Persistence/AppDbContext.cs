using book_reviews_backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace book_reviews_backend.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Book> Books => Set<Book>();
        public DbSet<Review> Reviews => Set<Review>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(30);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.PasswordHash).IsRequired();
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Author).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Summary).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.CoverUrl).IsRequired().HasMaxLength(500);
                entity.Property(e => e.CreatedAt).IsRequired();
            });

            modelBuilder.Entity<Review>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Rating).IsRequired();
                entity.Property(e => e.Comment).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(30);
                entity.Property(e => e.CreatedAt).IsRequired();

                entity.HasOne(e => e.Book)
                    .WithMany()
                    .HasForeignKey(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.User)
                    .WithMany()
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            var createdAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<Book>().HasData(
                new
                {
                    Id = "1",
                    Title = "The Hobbit",
                    Author = "J. R. R. Tolkien",
                    Category = "Fantasy",
                    Summary = "Bilbo Baggins is pulled into an unexpected adventure filled with dwarves, dragons, and ancient treasure.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780261103344-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "2",
                    Title = "The Fellowship of the Ring",
                    Author = "J. R. R. Tolkien",
                    Category = "Fantasy",
                    Summary = "Frodo begins a perilous journey to destroy the One Ring before darkness consumes Middle-earth.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780261102354-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "3",
                    Title = "A Game of Thrones",
                    Author = "George R. R. Martin",
                    Category = "Fantasy",
                    Summary = "Noble houses clash for power as winter approaches and ancient threats awaken beyond the Wall.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780553593716-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "4",
                    Title = "The Name of the Wind",
                    Author = "Patrick Rothfuss",
                    Category = "Fantasy",
                    Summary = "Kvothe recounts his rise from tragedy to legend—musician, magician, and notorious hero.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780756404741-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "5",
                    Title = "Mistborn: The Final Empire",
                    Author = "Brandon Sanderson",
                    Category = "Fantasy",
                    Summary = "A crew of rebels challenges an immortal tyrant using a unique metal-based magic system.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780765311788-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "6",
                    Title = "The Way of Kings",
                    Author = "Brandon Sanderson",
                    Category = "Fantasy",
                    Summary = "On a storm-lashed world, broken people and ancient oaths collide with a coming cataclysm.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780765326355-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "7",
                    Title = "The Eye of the World",
                    Author = "Robert Jordan",
                    Category = "Fantasy",
                    Summary = "A rural youth is swept into a vast conflict where fate and prophecy reshape the world.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780812511819-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "8",
                    Title = "Assassin's Apprentice",
                    Author = "Robin Hobb",
                    Category = "Fantasy",
                    Summary = "A royal bastard is trained as an assassin while court intrigue threatens the kingdom.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780553573398-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "9",
                    Title = "The Lies of Locke Lamora",
                    Author = "Scott Lynch",
                    Category = "Fantasy",
                    Summary = "A brilliant thief navigates a dangerous underworld of cons, gangs, and revenge in Camorr.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780553588941-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "10",
                    Title = "American Gods",
                    Author = "Neil Gaiman",
                    Category = "Fantasy",
                    Summary = "Old gods and new idols collide across America as Shadow is pulled into a hidden war.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780062572233-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "11",
                    Title = "Harry Potter and the Sorcerer's Stone",
                    Author = "J. K. Rowling",
                    Category = "Fantasy",
                    Summary = "A boy discovers he is a wizard and enters a world of magic, mystery, and friendship.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780590353427-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "12",
                    Title = "The Colour of Magic",
                    Author = "Terry Pratchett",
                    Category = "Fantasy",
                    Summary = "A hapless wizard and a tourist stumble through Discworld in a satirical fantasy adventure.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780552124751-L.jpg",
                    CreatedAt = createdAt
                },

                new
                {
                    Id = "13",
                    Title = "Dune",
                    Author = "Frank Herbert",
                    Category = "Sci-Fi",
                    Summary = "Politics, prophecy, and ecology collide on Arrakis, the desert world that controls the spice.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780441172719-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "14",
                    Title = "Foundation",
                    Author = "Isaac Asimov",
                    Category = "Sci-Fi",
                    Summary = "A visionary mathematician attempts to preserve knowledge as a galactic empire collapses.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780553293357-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "15",
                    Title = "Ender's Game",
                    Author = "Orson Scott Card",
                    Category = "Sci-Fi",
                    Summary = "A gifted child is trained through brutal simulations to defend humanity from alien invasion.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780812550702-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "16",
                    Title = "Neuromancer",
                    Author = "William Gibson",
                    Category = "Sci-Fi",
                    Summary = "A washed-up hacker is hired for a final job that reshaped the cyberpunk genre.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780441569595-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "17",
                    Title = "Hyperion",
                    Author = "Dan Simmons",
                    Category = "Sci-Fi",
                    Summary = "Seven pilgrims travel to a deadly world to face the Shrike and the secrets of Hyperion.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780553283686-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "18",
                    Title = "Snow Crash",
                    Author = "Neal Stephenson",
                    Category = "Sci-Fi",
                    Summary = "A fast, weird ride through a hyper-connected world where language and code become weapons.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780553380958-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "19",
                    Title = "Leviathan Wakes",
                    Author = "James S. A. Corey",
                    Category = "Sci-Fi",
                    Summary = "A captain and a detective unravel a solar-system conspiracy that could ignite war.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780316129084-L.jpg",
                    CreatedAt = createdAt
                },
                new
                {
                    Id = "20",
                    Title = "Project Hail Mary",
                    Author = "Andy Weir",
                    Category = "Sci-Fi",
                    Summary = "A lone astronaut wakes up far from Earth with one mission: save humanity from extinction.",
                    CoverUrl = "https://covers.openlibrary.org/b/isbn/9780593135204-L.jpg",
                    CreatedAt = createdAt
                }
            );
        }

    }
}
