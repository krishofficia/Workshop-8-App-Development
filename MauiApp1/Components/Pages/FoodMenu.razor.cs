using Microsoft.AspNetCore.Components;
using MauiApp1.Models;

namespace MauiApp1.Components.Pages
{
    public partial class FoodMenu : ComponentBase
    {
        // List of food items
        private List<Item> menuItems = new List<Item>
        {
            new Item { Name = "Margherita Pizza", Ingredients = "Tomato, Mozzarella, Basil, Olive Oil", Price = 12.99m },
            new Item { Name = "Caesar Salad", Ingredients = "Romaine Lettuce, Parmesan, Croutons, Caesar Dressing", Price = 8.99m },
            new Item { Name = "Grilled Chicken", Ingredients = "Chicken Breast, Herbs, Garlic, Olive Oil", Price = 15.99m },
            new Item { Name = "Pasta Carbonara", Ingredients = "Pasta, Eggs, Bacon, Parmesan, Black Pepper", Price = 13.99m },
            new Item { Name = "Chocolate Cake", Ingredients = "Chocolate, Flour, Sugar, Eggs, Butter", Price = 6.99m },
            new Item { Name = "Greek Salad", Ingredients = "Tomatoes, Cucumber, Olives, Feta, Onion", Price = 9.99m },
            new Item { Name = "Beef Burger", Ingredients = "Beef Patty, Lettuce, Tomato, Cheese, Bun", Price = 11.99m }
        };

        // Sort by Name using LINQ
        private void SortByName()
        {
            menuItems = menuItems.OrderBy(item => item.Name).ToList();
            StateHasChanged(); // Notify Blazor to re-render
        }

        // Sort by Price using LINQ
        private void SortByPrice()
        {
            menuItems = menuItems.OrderBy(item => item.Price).ToList();
            StateHasChanged(); // Notify Blazor to re-render
        }
    }
}