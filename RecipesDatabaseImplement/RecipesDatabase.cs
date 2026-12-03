using Microsoft.EntityFrameworkCore;
using RecipesDatabaseImplement.Models;

namespace RecipesDatabaseImplement
{
    public class RecipesDatabase : DbContext
    {
        public RecipesDatabase() { }

        public RecipesDatabase(DbContextOptions<RecipesDatabase> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    System.Environment.GetEnvironmentVariable("RECIPES_DB_CONNECTION") ?? @"Data Source=.\SQLEXPRESS;Initial Catalog=RecipesDatabase;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True");
            }

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UNIQUE
            modelBuilder.Entity<Rating>()
                .HasIndex(x => new { x.UserId, x.RecipeId })
                .IsUnique();

            modelBuilder.Entity<Favorite>()
                .HasIndex(x => new { x.UserId, x.RecipeId })
                .IsUnique();

            // Recipe → Category (Restrict)
            modelBuilder.Entity<Recipe>()
                .HasOne(x => x.Category)
                .WithMany(c => c.Recipes)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Recipe → Author (User) (Cascade)
            modelBuilder.Entity<Recipe>()
                .HasOne(x => x.Author)
                .WithMany(u => u.Recipes)
                .HasForeignKey(x => x.AuthorId)
                .OnDelete(DeleteBehavior.Cascade);

            // RecipeIngredient → Recipe (Cascade)
            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(ri => ri.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            // RecipeIngredient → Ingredient (Cascade)
            modelBuilder.Entity<RecipeIngredient>()
                .HasOne(ri => ri.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(ri => ri.IngredientId)
                .OnDelete(DeleteBehavior.Cascade);

            // Comment → User (БЕЗ каскада, чтобы не было двойного пути)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Comment → Recipe (Cascade)
            modelBuilder.Entity<Comment>()
                .HasOne(c => c.Recipe)
                .WithMany(r => r.Comments)
                .HasForeignKey(c => c.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Rating → User (Restrict)
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.User)
                .WithMany(u => u.Ratings)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Rating → Recipe (Cascade)
            modelBuilder.Entity<Rating>()
                .HasOne(r => r.Recipe)
                .WithMany(rc => rc.Ratings)
                .HasForeignKey(r => r.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Favorite → User (Restrict)
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Favorite → Recipe (Cascade)
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Recipe)
                .WithMany(r => r.Favorites)
                .HasForeignKey(f => f.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);

            // Для предупреждения по decimal Quantity (явно зададим тип)
            modelBuilder.Entity<RecipeIngredient>()
                .Property(ri => ri.Quantity)
                .HasColumnType("decimal(18,2)");
        }



        public virtual DbSet<AppUser> Users { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Recipe> Recipes { get; set; }
        public virtual DbSet<Ingredient> Ingredients { get; set; }
        public virtual DbSet<RecipeIngredient> RecipeIngredients { get; set; }
        public virtual DbSet<Rating> Ratings { get; set; }
        public virtual DbSet<Comment> Comments { get; set; }
        public virtual DbSet<Favorite> Favorites { get; set; }
    }
}
