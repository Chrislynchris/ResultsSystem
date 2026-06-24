using System;

namespace StudentResultsProcessingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            const int NUMBER_OF_STUDENTS = 3;

            string[] names = new string[NUMBER_OF_STUDENTS];
            string[] studentIds = new string[NUMBER_OF_STUDENTS];
            string[] programmes = new string[NUMBER_OF_STUDENTS];
            string[] levels = new string[NUMBER_OF_STUDENTS];

            int[,] scores = new int[NUMBER_OF_STUDENTS, 5];

            bool dataEntered = false;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("===== STUDENT RESULTS PROCESSING SYSTEM =====");
                Console.WriteLine("1. Enter Student Results");
                Console.WriteLine("2. View Student Report");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        EnterStudentResults(
                            names,
                            studentIds,
                            programmes,
                            levels,
                            scores
                        );

                        dataEntered = true;

                        Console.WriteLine("\nResults successfully recorded.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.Clear();

                        if (!dataEntered)
                        {
                            Console.WriteLine("No student records available.");
                        }
                        else
                        {
                            DisplayStudentReport(
                                names,
                                studentIds,
                                programmes,
                                levels,
                                scores
                            );
                        }

                        Console.WriteLine("\nPress any key to continue...");
                        Console.ReadKey();
                        break;

                    case "3":
                        Console.WriteLine("\nThank you for using the Student Results Processing System.");
                        return;

                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void EnterStudentResults(
            string[] names,
            string[] studentIds,
            string[] programmes,
            string[] levels,
            int[,] scores)
        {
            string[] courses =
            {
                "Programming with C#",
                "Database Systems",
                "Computer Networks",
                "Web Development",
                "Mathematics for Computing"
            };

            Console.Clear();

            for (int i = 0; i < names.Length; i++)
            {
                Console.WriteLine($"\nEnter details for Student {i + 1}");

                Console.Write("Enter full name: ");
                names[i] = Console.ReadLine();

                Console.Write("Enter student ID: ");
                studentIds[i] = Console.ReadLine();

                Console.Write("Enter programme: ");
                programmes[i] = Console.ReadLine();

                Console.Write("Enter level: ");
                levels[i] = Console.ReadLine();

                for (int j = 0; j < courses.Length; j++)
                {
                    while (true)
                    {
                        Console.Write($"Enter score for {courses[j]}: ");

                        if (int.TryParse(Console.ReadLine(), out int score)
                            && score >= 0
                            && score <= 100)
                        {
                            scores[i, j] = score;
                            break;
                        }

                        Console.WriteLine("Invalid score. Score must be between 0 and 100.");
                    }
                }
            }
        }

        static void DisplayStudentReport(
            string[] names,
            string[] studentIds,
            string[] programmes,
            string[] levels,
            int[,] scores)
        {
            string[] courses =
            {
                "Programming with C#",
                "Database Systems",
                "Computer Networks",
                "Web Development",
                "Mathematics for Computing"
            };

            Console.WriteLine("===== STUDENT RESULTS REPORT =====\n");

            for (int i = 0; i < names.Length; i++)
            {
                int total = 0;

                for (int j = 0; j < 5; j++)
                {
                    total += scores[i, j];
                }

                double average = total / 5.0;

                string grade = GetGrade(average);
                string status = average >= 50 ? "Passed" : "Failed";

                Console.WriteLine("-------------------------------------");
                Console.WriteLine($"Student Name: {names[i]}");
                Console.WriteLine($"Student ID: {studentIds[i]}");
                Console.WriteLine($"Programme: {programmes[i]}");
                Console.WriteLine($"Level: {levels[i]}");
                Console.WriteLine();

                for (int j = 0; j < courses.Length; j++)
                {
                    Console.WriteLine($"{courses[j]}: {scores[i, j]}");
                }

                Console.WriteLine();
                Console.WriteLine($"Total Score: {total}");
                Console.WriteLine($"Average Score: {average:F1}");
                Console.WriteLine($"Grade: {grade}");
                Console.WriteLine($"Status: {status}");
                Console.WriteLine("-------------------------------------\n");
            }
        }

        static string GetGrade(double average)
        {
            if (average >= 80)
                return "A";
            else if (average >= 70)
                return "B";
            else if (average >= 60)
                return "C";
            else if (average >= 50)
                return "D";
            else
                return "F";
        }
    }
}