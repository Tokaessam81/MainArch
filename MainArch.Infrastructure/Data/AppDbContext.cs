using MainArch.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MainArch.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
          : base(options) { }
        public DbSet<Product> Products { get; set; } 
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id=Guid.NewGuid(),
                Name = "Product 1",
                Price = 100,
                PictureUrl = "https://files.magic-eg.net/file?path=%2Fhome%2Fapiuser%2Fapps%2FKing-Story%2FStories%2FBoys%2FName-and-the-Moon-Kings%2FHead_swap%2Fcropped_0110b135a6c647809be4572eaf79bd9e_character%2Fslide_01_try1.jpg",
                Sku = "sku-1",
                CreatedAt = DateTime.Now,
                IsActive = true,
                Quantity = 1,
            });
        }
    }
}
