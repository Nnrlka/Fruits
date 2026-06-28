using FruitsAndVeggies.Models;
using System.Collections.Generic;
using FruitsAndVeggies.Models;

namespace FruitsAndVeggies.Services
{
    public interface IFoodService
    {
        bool Connect();
        void Disconnect();
        bool IsConnected { get; }

        IEnumerable<FoodItem> GetAll();
        IEnumerable<string> GetAllNames();
        IEnumerable<string> GetAllColors();
        int GetMaxCalories();
        int GetMinCalories();
        double GetAverageCalories();

        int GetVegetableCount();
        int GetFruitCount();
        int GetCountByColor(string color);
        IDictionary<string, int> GetCountByEachColor();
        IEnumerable<FoodItem> GetBelowCalories(int calories);
        IEnumerable<FoodItem> GetAboveCalories(int calories);
        IEnumerable<FoodItem> GetInRangeCalories(int min, int max);
        IEnumerable<FoodItem> GetYellowOrRed();
    }
}