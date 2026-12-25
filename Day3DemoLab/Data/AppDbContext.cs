


namespace Day3DemoLab.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
        {

        }
        //1- Constructor
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        //Properties for the DbSets representing the tables in the database
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        //2- Override OnModelCreating method to configure the model
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //full configuration for the Category entity
            //fulent API configuration for the Category entity
            //fulent aPI
            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.Price).HasColumnType("decimal(9,2)");
            });
            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            });
            //seeding data for Categories
            //Inserting initial data into the Categories table using HasData method
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Electronics", Description = "Electronic devices and gadgets" },
                new Category { CategoryId = 2, Name = "Clothing", Description = "Apparel and fashion items" },
                new Category { CategoryId = 3, Name = "Books", Description = "Books and literature" },
                new Category { CategoryId = 4, Name = "SmartPhone", Description = "Latest smartphones with advanced features" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Name = "Smartphone", Description = "Latest smartphone with advanced features", Price = 699.99m, CategoryId = 4 },
                new Product { ProductId = 2, Name = "Laptop", Description = "High-performance laptop for work and gaming", Price = 1299.99m, CategoryId = 1 },
                new Product { ProductId = 3, Name = "Headphones", Description = "Wireless headphones with noise cancellation", Price = 199.99m, CategoryId = 1 },
                new Product { ProductId = 4, Name = "T-Shirt", Description = "Comfortable cotton t-shirt in various colors", Price = 19.99m, CategoryId = 2 },
                new Product { ProductId = 5, Name = "Jeans", Description = "Stylish denim jeans for casual wear", Price = 49.99m, CategoryId = 2 },
                new Product { ProductId = 6, Name = "Novel", Description = "Bestselling fiction novel by a renowned author", Price = 14.99m, CategoryId = 3 }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
