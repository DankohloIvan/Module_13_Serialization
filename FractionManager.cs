using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Module_13_1
{
    internal class FractionManager
    {
        public string FilePath { get; set; } = "fractions.txt";
        public List<Fraction> Fractions { get; private set; } = new List<Fraction>();

        public FractionManager() { }

        public void InputFractions()
        {
            while (true)
            {
                Console.Write("Enter fraction (numerator/denominator) or 'q' to quit: ");
                string input = Console.ReadLine();
                if (input.ToLower() == "q")
                    break;
                string[] parts = input.Split('/');
                Fraction fraction = new Fraction(int.Parse(parts[0]), int.Parse(parts[1]));
                Fractions.Add(fraction);
            }
        }

        public void DisplayFractions()
        {
            Console.WriteLine("Fractions:");
            foreach (var fraction in Fractions)
            {
                Console.WriteLine($"{fraction.Numerator}/{fraction.Denominator}");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        public void LoadFractions(string filePath)
        {
            var lines = System.IO.File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                string[] parts = line.Split('/');
                Fraction fraction = new Fraction(int.Parse(parts[0]), int.Parse(parts[1]));
                Fractions.Add(fraction);
            }
        }

        public void SaveFractions(string filePath)
        {
            var lines = Fractions.Select(f => $"{f.Numerator}/{f.Denominator}");
            System.IO.File.WriteAllLines(filePath, lines);
        }

        public void Menu()
        {
            while (true)
            {
                Console.WriteLine("1. Input Fractions");
                Console.WriteLine("2. Display Fractions");
                Console.WriteLine("3. Load Fractions from File");
                Console.WriteLine("4. Save Fractions to File");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        InputFractions();
                        break;
                    case "2":
                        DisplayFractions();
                        break;
                    case "3":
                        LoadFractions(FilePath);
                        break;
                    case "4":
                        SaveFractions(FilePath);
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                Console.Clear();
            }
        }
    }
}
