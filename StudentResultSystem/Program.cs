using System;

namespace StudentResultSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=====================================");
                Console.WriteLine("   STUDENT RESULT SYSTEM (CONSOLE)   ");
                Console.WriteLine("=====================================");
                Console.WriteLine("1. Enter Student Record (Input Form)");
                Console.WriteLine("2. Exit");
                Console.Write("\nSelect Option: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    ShowInputForm();
                }
                else if (choice == "2")
                {
                    break;
                }
            }
        }

        static void ShowInputForm()
        {
            Console.Clear();
            Console.WriteLine("--- FORM 1: INPUT DATA ---");
            Console.Write("Enter Student Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Marks (0-100): ");
            double marks;
            if (double.TryParse(Console.ReadLine(), out marks))
            {
                ShowResultForm(name, marks);
            }
            else
            {
                Console.WriteLine("Invalid marks! Press any key to retry...");
                Console.ReadKey();
            }
        }

        static void ShowResultForm(string name, double marks)
        {
            Console.Clear();
            Console.WriteLine("--- FORM 2: DISPLAY RECORD ---");
            Console.WriteLine("------------------------------");
            Console.WriteLine($"Student Name : {name}");
            Console.WriteLine($"Marks Scored : {marks}");

            string status = (marks >= 40) ? "PASS" : "FAIL";

            // Result Display
            if (status == "PASS")
            {
                Console.ForegroundColor = ConsoleColor.Green;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }

            Console.WriteLine($"STATUS       : {status}");
            Console.ResetColor();
            Console.WriteLine("------------------------------");
            Console.WriteLine("\nPress any key to go back to Main Menu...");
            Console.ReadKey();
        }
    }
}