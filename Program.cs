using System;

namespace TemperatureConverter
{
    // Step 1: Declare the delegate
    delegate double Converter(double temperature);

    class Program
    {
        // Step 2: Conversion methods
        static double CelsiusToFahrenheit(double c)
        {
            return (c * 9.0 / 5.0) + 32;
        }

        static double FahrenheitToCelsius(double f)
        {
            return (f - 32) * 5.0 / 9.0;
        }

        // Step 3: Main method
        static void Main(string[] args)
        {
            Console.WriteLine("=== Temperature Converter ===\n");

            // Ask user for temperature input
            Console.Write("Enter a temperature: ");
            double temperature = double.Parse(Console.ReadLine());

            // Ask user for conversion choice
            Console.WriteLine("\nChoose conversion:");
            Console.WriteLine("  1 → Celsius to Fahrenheit");
            Console.WriteLine("  2 → Fahrenheit to Celsius");
            Console.Write("\nYour choice: ");
            int choice = int.Parse(Console.ReadLine());

            // Declare the delegate variable
            Converter converter;
            string fromUnit, toUnit;

            // Assign the correct method to the delegate
            if (choice == 1)
            {
                converter = CelsiusToFahrenheit;
                fromUnit = "°C";
                toUnit = "°F";
            }
            else if (choice == 2)
            {
                converter = FahrenheitToCelsius;
                fromUnit = "°F";
                toUnit = "°C";
            }
            else
            {
                Console.WriteLine("Invalid choice. Exiting.");
                return;
            }

            // Use the delegate to perform the conversion
            double result = converter(temperature);

            // Display the result
            Console.WriteLine($"\nResult: {temperature}{fromUnit} = {result:F2}{toUnit}");
        }
    }
}