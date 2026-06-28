using Microsoft.EntityFrameworkCore;
using FruitsAndVeggies.Models;

namespace FruitsAndVeggies.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<FoodItem> FoodItems { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FoodItem>().HasData(
                new FoodItem { Id = 1, Name = "Apple", Type = FoodType.Fruit, Color = "Red", Calories = 52 },
                new FoodItem { Id = 2, Name = "Banana", Type = FoodType.Fruit, Color = "Yellow", Calories = 96 },
                new FoodItem { Id = 3, Name = "Tomato", Type = FoodType.Vegetable, Color = "Red", Calories = 18 },
                new FoodItem { Id = 4, Name = "Cucumber", Type = FoodType.Vegetable, Color = "Green", Calories = 16 },
                new FoodItem { Id = 5, Name = "Orange", Type = FoodType.Fruit, Color = "Orange", Calories = 47 },
                new FoodItem { Id = 6, Name = "Carrot", Type = FoodType.Vegetable, Color = "Orange", Calories = 41 },
                new FoodItem { Id = 7, Name = "Lemon", Type = FoodType.Fruit, Color = "Yellow", Calories = 29 }
            );
        }
    }
}