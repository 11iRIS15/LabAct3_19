using System;

class Activity19
{
    static void Main()
    {
        string[] categories = { "Food", "Rent", "Utilities", "Transport", "Others" };
        float[] expenses = new float[5];
        float total = 0, income = 25000;

        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Enter budget for {categories[i]}: ");
            expenses[i] = float.Parse(Console.ReadLine());
            total += expenses[i];
        }

        Console.WriteLine($"\nTotal Budget: {total}");

        if (total > income)
        {
            float highest = expenses[0];
            int index = 0;
            for (int i = 1; i < 5; i++)
            {
                if (expenses[i] > highest)
                {
                    highest = expenses[i];
                    index = i;
                }
            }
            Console.WriteLine("⚠ Over budget! Consider reducing: " + categories[index]);
        }
        else
        {
            Console.WriteLine("✅ Within budget.");
        }
    }
}
