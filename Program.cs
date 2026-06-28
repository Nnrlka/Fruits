using Microsoft.EntityFrameworkCore;
using FruitsAndVeggies.Data;
using FruitsAndVeggies.Services;
using FruitsAndVeggies.UI;

namespace FruitsAndVeggies
{
    class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("FruitsAndVeggiesDb")
                .Options;

            IFoodService service = new FoodService(options);
            ConsoleMenu.Run(service);
        }
    }
}