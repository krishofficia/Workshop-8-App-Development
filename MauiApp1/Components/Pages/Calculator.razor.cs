using Microsoft.AspNetCore.Components;

namespace MauiApp1.Components.Pages  // Adjust namespace to match your project
{
    public partial class Calculator : ComponentBase
    {
        // Two-way data binding variables
        private double number1;
        private double number2;
        private string result = "0";

        // Event handlers for button clicks
        private void Add()
        {
            result = (number1 + number2).ToString();
        }

        private void Subtract()
        {
            result = (number1 - number2).ToString();
        }

        private void Multiply()
        {
            result = (number1 * number2).ToString();
        }

        private void Divide()
        {
            if (number2 != 0)
            {
                result = (number1 / number2).ToString("F2");
            }
            else
            {
                result = "Cannot divide by zero";
            }
        }
    }
}