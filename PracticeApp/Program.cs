using System;

namespace PracticeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            //string[] names = { "Rena", "Leyla", "Selcan", "Nargiz", "Kenan", "Mehemmed", "Cahangir" };

            //for (int i = 0; i < names.Length; i++)
            //{
            //    Console.WriteLine("Name: " + names[i]);

            //    Console.Write("Letters: ");
            //    for (int j = 0; j < names[i].Length; j++)
            //    {
            //        Console.Write(names[i][j] + " ");
            //    }

            //    Console.WriteLine("\n");
            //}

            //Console.WriteLine("The program is over.");


            //Console.WriteLine("Class of PA501");
            //string[] students = new string[]
            //{
            //    "Selcan",
            //    "Rena",
            //    "Leyla",
            //    "Nergiz",
            //    "Mehemmed",
            //    "Kenan",
            //    "Cahangir"
            //};
            //for (int i = 0; i < students.Length; i++)
            //{
            //    Console.WriteLine(students[i]);
            //    for (int j = 0; j < students[i].Length; j++)
            //    {
            //        Console.WriteLine($"  {students[i][j]}");
            //    }
            //}
            //Console.WriteLine("Thanks!");

            Console.Write("How many classes do you want to enter? ");
            int classCount = int.Parse(Console.ReadLine());

            string[] classes = new string[classCount];
            string[][] allStudents = new string[classCount][];

            for (int i = 0; i < classCount; i++)
            {
                Console.Write($"\nEnter the name of class #{i + 1} (e.g., PA501): ");
                classes[i] = Console.ReadLine().Trim().ToUpper();

                Console.Write($"How many students are in {classes[i]}? ");
                int studentCount = int.Parse(Console.ReadLine());

                allStudents[i] = new string[studentCount];

                for (int j = 0; j < studentCount; j++)
                {
                    Console.Write($"Enter the name of student #{j + 1}: ");
                    allStudents[i][j] = Console.ReadLine().Trim();
                }
            }

            Console.WriteLine("\nAvailable classes: ");
            for (int i = 0; i < classes.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {classes[i]}");
            }

            Console.Write("\nEnter the class you want to see students for (e.g., PA501): ");
            string selectedClass = Console.ReadLine().Trim().ToUpper();

            string[] selectedStudents = null;

            for (int i = 0; i < classes.Length; i++)
            {
                if (selectedClass == classes[i])
                {
                    selectedStudents = allStudents[i];
                    break;
                }
            }

            if (selectedStudents != null)
            {
                Console.WriteLine($"\nClass: {selectedClass}");
                Console.Write("Students: ");
                for (int i = 0; i < selectedStudents.Length; i++)
                {
                    Console.Write(selectedStudents[i]);
                    if (i < selectedStudents.Length - 1)
                        Console.Write(", ");
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Such a class does not exist.");
            }

            Console.WriteLine("\nThe program is over.");
        }
    }
}