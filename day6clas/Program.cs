using System;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList brands = new ArrayList();

        Console.Write("How many smartphone brands do you want to enter (max 10): ");
        int n = Convert.ToInt32(Console.ReadLine());

        if (n > 10)
        {
            n = 10;
        }

        for (int i = 0; i < n; i++)
        {
            Console.Write("Enter brand name " + (i + 1) + ": ");
            string name = Console.ReadLine();

            if (name == "")
            {
                Console.WriteLine("Empty name skipped!");
                i--; 
                continue;
            }

            brands.Add(name);
        }

        Console.Write("\nEnter brand name to search: ");
        string search = Console.ReadLine();

        bool found = false;

        foreach (string b in brands)
        {
            if (b.ToLower() == search.ToLower())
            {
                Console.WriteLine("Available");
                found = true;
                break;
            }
        }

        if (!found)
        {
            Console.WriteLine("Not Available");
        }
    }
}

