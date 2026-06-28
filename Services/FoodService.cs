using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using FruitsAndVeggies.Data;
using FruitsAndVeggies.Models;

namespace FruitsAndVeggies.Services
{
    public class FoodService : IFoodService
    {
        private readonly DbContextOptions<AppDbContext> _options;
        private AppDbContext _context;

        public bool IsConnected => _context != null;

        public FoodService(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public bool Connect()
        {
            try
            {
                _context = new AppDbContext(_options);
                _context.Database.EnsureCreated();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Disconnect()
        {
            _context?.Dispose();
            _context = null;
        }

        private void EnsureConnected()
        {
            if (!IsConnected)
                throw new InvalidOperationException("Сначала подключитесь к базе данных.");
        }

        public IEnumerable<FoodItem> GetAll()
        {
            EnsureConnected();
            return _context.FoodItems.ToList();
        }

        public IEnumerable<string> GetAllNames()
        {
            EnsureConnected();
            return _context.FoodItems.Select(x => x.Name).ToList();
        }

        public IEnumerable<string> GetAllColors()
        {
            EnsureConnected();
            return _context.FoodItems.Select(x => x.Color).Distinct().ToList();
        }

        public int GetMaxCalories()
        {
            EnsureConnected();
            return _context.FoodItems.Max(x => x.Calories);
        }

        public int GetMinCalories()
        {
            EnsureConnected();
            return _context.FoodItems.Min(x => x.Calories);
        }

        public double GetAverageCalories()
        {
            EnsureConnected();
            return _context.FoodItems.Average(x => x.Calories);
        }

        public int GetVegetableCount()
        {
            EnsureConnected();
            return _context.FoodItems.Count(x => x.Type == FoodType.Vegetable);
        }

        public int GetFruitCount()
        {
            EnsureConnected();
            return _context.FoodItems.Count(x => x.Type == FoodType.Fruit);
        }

        public int GetCountByColor(string color)
        {
            EnsureConnected();
            return _context.FoodItems.Count(x => x.Color.ToLower() == color.ToLower());
        }

        public IDictionary<string, int> GetCountByEachColor()
        {
            EnsureConnected();
            return _context.FoodItems
                .GroupBy(x => x.Color)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public IEnumerable<FoodItem> GetBelowCalories(int calories)
        {
            EnsureConnected();
            return _context.FoodItems.Where(x => x.Calories < calories).ToList();
        }

        public IEnumerable<FoodItem> GetAboveCalories(int calories)
        {
            EnsureConnected();
            return _context.FoodItems.Where(x => x.Calories > calories).ToList();
        }

        public IEnumerable<FoodItem> GetInRangeCalories(int min, int max)
        {
            EnsureConnected();
            return _context.FoodItems.Where(x => x.Calories >= min && x.Calories <= max).ToList();
        }

        public IEnumerable<FoodItem> GetYellowOrRed()
        {
            EnsureConnected();
            return _context.FoodItems.Where(x =>
                x.Color.ToLower() == "yellow" ||
                x.Color.ToLower() == "redd").ToList();
        }
    }
}