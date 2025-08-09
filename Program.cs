using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ARRAY_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float[] scores = new float[5];
            char[] grades = new char[5];

            Console.WriteLine("Enter 5 percentage scores");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Score {i + 1}: ");
                while (!float.TryParse(Console.ReadLine(), out scores[i]) || scores[i] < 0 || scores[i] > 100)
                {
                    Console.WriteLine("Invalid input.");
                    Console.Write($"Score {i + 1}: ");
                }
                if (scores[i] >= 90)
                {
                    grades[i] = 'A';
                }
                else if (scores[i] >= 80)
                {
                    grades[i] = 'B';
                }
                else if (scores[i] >= 70)
                {
                    grades[i] = 'C';
                }
                else if (scores[i] >= 60)
                {
                    grades[i] = 'D';
                }
                else
                {
                    grades[i] = 'F';
                }
            }
            Console.WriteLine("\nResults:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Score: {scores[i]} - Grade: {grades[i]}");

                switch (grades[i])
                {
                    case 'A':
                        Console.WriteLine("Excellent work!");
                        break;
                    case 'B':
                        Console.WriteLine("Great job!");
                        break;
                    case 'C':
                        Console.WriteLine("Good effort!");
                        break;
                    case 'D':
                        Console.WriteLine("You passed, but there's room for improvement.");
                        break;
                    case 'F':
                        Console.WriteLine("Unfortunately, you failed. Keep trying!");
                        break;
                }
            }
        }
    }
}

                    