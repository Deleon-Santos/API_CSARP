using BibliotecaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // USO DE STRING EM SQLITE
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entity.GetProperties())
                {
                    if (property.ClrType == typeof(string))
                    {
                        property.SetColumnType("TEXT");
                    }
                }
            }

            // INSERINDO ESTUDANTE
            modelBuilder.Entity<Student>().HasData(new Student
            {
                Id = 1,
                FullName = "Deleon Santos",
                RU = "4556949",
                Course = "DESENVOLVIMENTO API’S PARA BACK-END (MOBILE)"
            });
            // INSERINDO LIVROS
            modelBuilder.Entity<Book>().HasData(
                new Book
                {
                    Id = 1,
                    Author = "LEDUR, Cleverson Lopes",
                    Title = "Programação Back End II",
                    Publisher = "SAGAH",
                    Year = 2019,
                    Notes = "Bibliografia do curso Mobile"
                },
                new Book
                {
                    Id = 2,
                    Author = "FREITAS, Pedro H. Chagas [et al.]",
                    Title = "Programação Back End III",
                    Publisher = "SAGAH",
                    Year = 2021,
                    Notes = "Bibliografia do curso Mobile"
                },
                new Book
                {
                    Id = 3,
                    Author = "DEITEL, Paul J.",
                    Title = "Ajax, RICH Internet Applications e desenvolvimento Web para programadores",
                    Publisher = "Pearson Prentice Hall",
                    Year = 2008,
                    Notes = "Bibliografia do curso Mobile"
                }
            );
            //INSIRINDO O USUARIO
            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                LastName = "Santos",
                Password = "4556949"
            });
        }

    }
}
