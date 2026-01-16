using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Module_13_1
{
    internal class JournalManager
    {
        public string FilePath { get; set; } = "journals.json";
        public List<Journal> Journals { get; private set; } = new List<Journal>();

        public JournalManager() { }

        public void InputJournals()
        {
            Journal journal = new Journal();

            Console.WriteLine("Enter journal name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter journal firma: ");
            string firma = Console.ReadLine();

            Console.WriteLine("Enter journal publication year: ");
            int year = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter journal publication month: ");
            int month = int.Parse(Console.ReadLine());
            Console.WriteLine("Enter journal publication day: ");
            int day = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter journal pages count: ");
            int pagesCount = int.Parse(Console.ReadLine());

            journal.Name = name;
            journal.Firma = firma;
            journal.Year = year;
            journal.Month = month;
            journal.Day = day;
            journal.PagesCount = pagesCount;
            Journals.Add(journal);
        }

        public void DisplayJournals()
        {
            foreach (var journal in Journals)
            {
                Console.WriteLine($"" +
                    $"Name: {journal.Name}," +
                    $" Firma: {journal.Firma}," +
                    $" Date: {journal.Year}-{journal.Month}-{journal.Day}," +
                    $" Pages: {journal.PagesCount}");
            }
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }

        public void LoadJournals(string filePath)
        {
            if (File.Exists(filePath))
            {
                string jsonFromFile = File.ReadAllText(filePath);
                Journals = JsonConvert.DeserializeObject<List<Journal>>(jsonFromFile) ?? new List<Journal>();
                Console.WriteLine($"Loaded {Journals.Count} journals from {filePath}");
            }
            else
            {
                Console.WriteLine($"File {filePath} not found.");
            }
        }

        public void SaveJournals(string filePath)
        {
            string json = JsonConvert.SerializeObject(Journals, Formatting.Indented);
            File.WriteAllText(filePath, json);
            Console.WriteLine($"Written to {filePath}");
        }

        public void Menu()
        {
            while (true)
            {
                string code = "";
                Console.WriteLine("Journal Manager Menu:");
                Console.WriteLine("1. Input Journal");
                Console.WriteLine("2. Display Journals");
                Console.WriteLine("3. Load Journals from File");
                Console.WriteLine("4. Save Journals to File");
                Console.WriteLine("Enter option number: ");
                code = Console.ReadLine();
                switch (code)
                {
                    case "1":
                        InputJournals();
                        break;
                    case "2":
                        DisplayJournals();
                        
                        break;
                    case "3":
                        LoadJournals(FilePath);
                        break;
                    case "4":
                        SaveJournals(FilePath);
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
                Console.Clear();
            }
        }
    }
}
