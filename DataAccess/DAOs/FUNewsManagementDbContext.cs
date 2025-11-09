using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; // Required for IConfiguration

namespace DataAccess.DAOs
{
    public class FUNewsManagementDbContext : DbContext
    {
        public FUNewsManagementDbContext() { }

        public FUNewsManagementDbContext(DbContextOptions<FUNewsManagementDbContext> options)
            : base(options)
        {
        }

        // Define DbSets for your entities
        public virtual DbSet<Category> Categories { get; set; } = null!;
        public virtual DbSet<NewsArticle> NewsArticles { get; set; } = null!;
        public virtual DbSet<NewsTag> NewsTags { get; set; } = null!;
        public virtual DbSet<SystemAccount> SystemAccounts { get; set; } = null!;
        public virtual DbSet<Tag> Tags { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // This method is primarily for design-time tools (like migrations)
            // In a real application, the connection string is usually configured in Program.cs
            // For simplicity in development, you can put a default here, but it's better to use DI.
            if (!optionsBuilder.IsConfigured)
            {
                // Fallback for design-time tools if not configured via DI
                // In Program.cs, we will configure this using appsettings.json
                optionsBuilder.UseSqlServer("Server=localhost;Database=FUNewsManagement;User Id=sa;Password=123456;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Explicitly map entity names to table names if they differ from DbSet names (e.g., singular vs plural)
            // Please adjust these table names to match your actual database table names.
            modelBuilder.Entity<Category>().ToTable("Category");
            modelBuilder.Entity<NewsArticle>().ToTable("NewsArticle");
            modelBuilder.Entity<NewsTag>().ToTable("NewsTag");
            modelBuilder.Entity<SystemAccount>().ToTable("SystemAccount");
            modelBuilder.Entity<Tag>().ToTable("Tag");

            // Configure Category entity
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.CategoryID);
                entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CategoryDesciption).IsRequired().HasMaxLength(250);
                entity.Property(e => e.IsActive).HasColumnType("bit");

                entity.HasOne(d => d.ParentCategory)
                      .WithMany(p => p.InverseParentCategory)
                      .HasForeignKey(d => d.ParentCategoryID)
                      .OnDelete(DeleteBehavior.Restrict); // Prevent circular cascade delete
            });

            // Configure NewsArticle entity
            modelBuilder.Entity<NewsArticle>(entity =>
            {
                entity.HasKey(e => e.NewsArticleID);
                entity.Property(e => e.NewsArticleID).HasMaxLength(20);
                entity.Property(e => e.NewsTitle).HasMaxLength(400);
                entity.Property(e => e.Headline).IsRequired().HasMaxLength(150);
                entity.Property(e => e.CreatedDate).HasColumnType("datetime");
                entity.Property(e => e.NewsContent).HasMaxLength(4000);
                entity.Property(e => e.NewsSource).HasMaxLength(400);
                entity.Property(e => e.NewsStatus).HasColumnType("bit");
                entity.Property(e => e.ModifiedDate).HasColumnType("datetime");

                entity.HasOne(d => d.Category)
                      .WithMany(p => p.NewsArticles)
                      .HasForeignKey(d => d.CategoryID)
                      .OnDelete(DeleteBehavior.Cascade); // As per SQL script

                entity.HasOne(d => d.CreatedBy)
                      .WithMany(p => p.NewsArticlesCreated)
                      .HasForeignKey(d => d.CreatedByID)
                      .OnDelete(DeleteBehavior.Cascade); // As per SQL script

                entity.HasOne(d => d.UpdatedBy)
                      .WithMany(p => p.NewsArticlesUpdated)
                      .HasForeignKey(d => d.UpdatedByID)
                      .OnDelete(DeleteBehavior.Restrict); // Assuming UpdatedBy should not cascade delete SystemAccount
            });

            // Configure NewsTag entity (Many-to-Many join table)
            modelBuilder.Entity<NewsTag>(entity =>
            {
                entity.HasKey(e => new { e.NewsArticleID, e.TagID });

                entity.HasOne(d => d.NewsArticle)
                      .WithMany(p => p.NewsTags)
                      .HasForeignKey(d => d.NewsArticleID)
                      .OnDelete(DeleteBehavior.Cascade); // As per SQL script

                entity.HasOne(d => d.Tag)
                      .WithMany(p => p.NewsTags)
                      .HasForeignKey(d => d.TagID)
                      .OnDelete(DeleteBehavior.Cascade); // As per SQL script
            });

            // Configure SystemAccount entity
            modelBuilder.Entity<SystemAccount>(entity =>
            {
                entity.HasKey(e => e.AccountID);
                entity.Property(e => e.AccountID).ValueGeneratedNever(); // Not identity
                entity.Property(e => e.AccountName).HasMaxLength(100);
                entity.Property(e => e.AccountEmail).HasMaxLength(70);
                entity.Property(e => e.AccountPassword).HasMaxLength(70);
            });

            // Configure Tag entity
            modelBuilder.Entity<Tag>(entity =>
            {
                entity.HasKey(e => e.TagID);
                entity.Property(e => e.TagID).ValueGeneratedNever(); // Not identity
                entity.Property(e => e.TagName).HasMaxLength(50);
                entity.Property(e => e.Note).HasMaxLength(400);
            });

            // Seed initial data (optional, but good for testing)
            // You can also use migrations for seeding
            // If you have an existing database, you might not need this here,
            // or you might need to adjust it to avoid inserting duplicate data.
            // I'm commenting out the seeding for now, assuming your existing DB has data.
            /*
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryID = 1, CategoryName = "Academic news", CategoryDesciption = "This category can include articles about research findings, faculty appointments and promotions, and other academic-related announcements.", ParentCategoryID = 1, IsActive = true },
                new Category { CategoryID = 2, CategoryName = "Student Affairs", CategoryDesciption = "This category can include articles about student activities, events, and initiatives, such as student clubs, organizations and sports.", ParentCategoryID = 2, IsActive = true },
                new Category { CategoryID = 3, CategoryName = "Campus Safety", CategoryDesciption = "This category can include articles about incidents and safety measures implemented on campus to ensure the safety of students and faculty.", ParentCategoryID = 3, IsActive = true },
                new Category { CategoryID = 4, CategoryName = "Alumni News", CategoryDesciption = "This category can include articles about the achievements and accomplishments of former students and alumni, such as graduations, job promotions and career successes.", ParentCategoryID = 4, IsActive = true },
                new Category { CategoryID = 5, CategoryName = "Capstone Project News", CategoryDesciption = "This category is typically a comprehensive and detailed report created as part of an academic or professional capstone project. ", ParentCategoryID = 5, IsActive = false }
            );

            modelBuilder.Entity<SystemAccount>().HasData(
                new SystemAccount { AccountID = 1, AccountName = "Emma William", AccountEmail = "EmmaWilliam@FUNewsManagement.org", AccountRole = 2, AccountPassword = "@1" },
                new SystemAccount { AccountID = 2, AccountName = "Olivia James", AccountEmail = "OliviaJames@FUNewsManagement.org", AccountRole = 2, AccountPassword = "@1" },
                new SystemAccount { AccountID = 3, AccountName = "Isabella David", AccountEmail = "IsabellaDavid@FUNewsManagement.org", AccountRole = 1, AccountPassword = "@1" },
                new SystemAccount { AccountID = 4, AccountName = "Michael Charlotte", AccountEmail = "MichaelCharlotte@FUNewsManagement.org", AccountRole = 1, AccountPassword = "@1" },
                new SystemAccount { AccountID = 5, AccountName = "Steve Paris", AccountEmail = "SteveParis@FUNewsManagement.org", AccountRole = 1, AccountPassword = "@1" }
            );

            modelBuilder.Entity<Tag>().HasData(
                new Tag { TagID = 1, TagName = "Education", Note = "Education Note" },
                new Tag { TagID = 2, TagName = "Technology", Note = "Technology Note" },
                new Tag { TagID = 3, TagName = "Research", Note = "Research Note" },
                new Tag { TagID = 4, TagName = "Innovation", Note = "Innovation Note" },
                new Tag { TagID = 5, TagName = "Campus Life", Note = "Campus Life Note" },
                new Tag { TagID = 6, TagName = "Faculty", Note = "Faculty Achievements" },
                new Tag { TagID = 7, TagName = "Alumni", Note = "Alumni News" },
                new Tag { TagID = 8, TagName = "Events", Note = "University Events" },
                new Tag { TagID = 9, TagName = "Resources", Note = "Campus Resources" }
            );
            */
        }
    }
}
