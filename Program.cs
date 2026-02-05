using System;

class NumberOperations
{
    const int MinValue = 100;
    const int NumberBase = 10;

    static void Main()
    {
        CalculatePower();
        TransformNumber();
        Console.ReadKey();
    }

    static void CalculatePower()
    {
        Console.Write("Основание: ");
        int baseNumber = Convert.ToInt32(Console.ReadLine());
        Console.Write("Степень: ");
        int exponent = Convert.ToInt32(Console.ReadLine());
        
        int result = 1;
        for (int counter = 0; counter < exponent; ++counter)
        {
            result *= baseNumber;
        }
        
        Console.WriteLine($"{baseNumber}^{exponent} = {result}\n");
    }

    static void TransformNumber()
    {
        Console.Write($"Число (≥{MinValue}): ");
        int number = Convert.ToInt32(Console.ReadLine());
        
        if (number < MinValue)
        {
            Console.WriteLine("Ошибка");
            return;
        }
        
        int digitCount = (int)Math.Log10(number) + 1;
        int secondDigit = (number / (int)Math.Pow(NumberBase, digitCount - 2)) % NumberBase;
        int leftPart = number / (int)Math.Pow(NumberBase, digitCount - 1);
        int rightPart = number % (int)Math.Pow(NumberBase, digitCount - 2);
        int finalNumber = (leftPart * (int)Math.Pow(NumberBase, digitCount - 2) + rightPart) * 10 + secondDigit;
        
        Console.WriteLine($"Результат: {finalNumber}");
    }
}