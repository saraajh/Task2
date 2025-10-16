using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();
        char choice;

        do
        {
            Console.WriteLine("\n--- Main Menu ---");
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean of the numbers");
            Console.WriteLine("S - Display smallest number");
            Console.WriteLine("L - Display largest number");
            Console.WriteLine("F - Find a number");
            Console.WriteLine("C - Clear the list");
            Console.WriteLine("Q - Quit");
            Console.Write("Choose an option: ");

            choice = ReadInput();  // method we used in lecture 5
            Console.WriteLine();

            switch (choice)
            {
                case 'A':
                    Console.Write("Enter a number: ");
                    int num = Convert.ToInt32(Console.ReadLine());
                    numbers.Add(num);
                    break;

                case 'P':
                    if (numbers.Count == 0)
                        Console.WriteLine("List is empty.");
                    else
                    {
                        Console.WriteLine("Numbers in the list:");
                        for (int i = 0; i < numbers.Count; i++)
                            Console.Write(numbers[i] + " ");
                        Console.WriteLine();
                    }
                    break;

                case 'M':
                    if (numbers.Count == 0)
                        Console.WriteLine("No numbers to calculate mean.");
                    else
                    {
                        int sum = 0;
                        for (int i = 0; i < numbers.Count; i++)
                            sum += numbers[i];
                        double mean = (double)sum / numbers.Count;
                        Console.WriteLine("Mean: " + mean);
                    }
                    break;

                case 'S':
                    if (numbers.Count == 0)
                        Console.WriteLine("No numbers.");
                    else
                    {
                        int min = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                            if (numbers[i] < min) min = numbers[i];
                        Console.WriteLine("Smallest: " + min);
                    }
                    break;

                case 'L':
                    if (numbers.Count == 0)
                        Console.WriteLine("No numbers.");
                    else
                    {
                        int max = numbers[0];
                        for (int i = 1; i < numbers.Count; i++)
                            if (numbers[i] > max) max = numbers[i];
                        Console.WriteLine("Largest: " + max);
                    }
                    break;

                case 'F':
                    Console.Write("Enter number to find: ");
                    int search = Convert.ToInt32(Console.ReadLine());
                    bool found = false;
                    for (int i = 0; i < numbers.Count; i++)
                    {
                        if (numbers[i] == search)
                        {
                            Console.WriteLine($"Found at index {i}");
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                        Console.WriteLine("Number not found.");
                    break;

                case 'C':
                    numbers.Clear();
                    Console.WriteLine("List cleared.");
                    break;

                case 'Q':
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
        while (choice != 'Q');
    }

    // lecture 5
    static char ReadInput()
    {
        return Char.ToUpper(Console.ReadKey().KeyChar);
    }
}