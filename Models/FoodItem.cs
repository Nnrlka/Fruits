namespace FruitsAndVeggies.Models
{
    public enum FoodType
    {
        Vegetable,
        Fruit
    }

    public class FoodItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public FoodType Type { get; set; }
        public string Color { get; set; }
        public int Calories { get; set; }
    }
}