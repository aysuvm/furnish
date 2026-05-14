using Furnish.Models;
using Microsoft.EntityFrameworkCore;

using System.Security.Cryptography.X509Certificates;

namespace Furnish.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> option):base(option)
        {
            
        }


        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Slider> Sliders { get; set; }







    }
}
