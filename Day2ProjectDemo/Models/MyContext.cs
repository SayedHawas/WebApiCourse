namespace Day2ProjectDemo.Models
{
    public class MyContext : DbContext
    {
        public MyContext()
        {

        }
        public MyContext(DbContextOptions options) : base(options)
        {

        }
        //Dbsets
        public DbSet<Category> Categories { get; set; }

        public DbSet<City> Cities { get; set; }

        //On Model
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        //On Configuring
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //base.OnConfiguring(optionsBuilder);
            //optionsBuilder.UseSqlServer("Data Source=SAYED-HAWAS\\SMART;Initial Catalog=Day2ProjectDemoDB;Integrated Security=True;TrustServerCertificate=True");
        }
    }
}
