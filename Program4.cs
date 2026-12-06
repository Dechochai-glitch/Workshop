using System;
using System.Collections.Generic;

namespace Chapter04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Score Processing ===");
            Console.Write("Enter scores (comma-separated, e.g. 75,82,abc,90,79): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("No input provided.");
                return;
            }

            string[] parts = input.Split(',');
            List<int> validScores = new List<int>();
            List<string> invalidItems = new List<string>();

            foreach (string part in parts)
            {
                string cleaned = part.Trim();
                if (int.TryParse(cleaned, out int score) && score >= 0 && score <= 100)
                {
                    validScores.Add(score);
                }
                else
                {
                    invalidItems.Add(cleaned);
                }
            }

            if (validScores.Count == 0)
            {
                Console.WriteLine("No valid scores (0-100) found.");
                return;
            }

            int[] scoreArray = validScores.ToArray();
            int sum = 0;
            int maxScore = scoreArray[0];
            int minScore = scoreArray[0];

            foreach (int score in scoreArray)
            {
                sum += score;
                if (score > maxScore)
                {
                    maxScore = score;
                }
                if (score < minScore)
                {
                    minScore = score;
                }
            }

            double average = (double)sum / scoreArray.Length;

            int[] sortedScores = (int[])scoreArray.Clone();
            Array.Sort(sortedScores);

            Console.WriteLine($"\nValid count : {scoreArray.Length}");
            Console.WriteLine($"Valid scores: {string.Join(", ", scoreArray)}");
            Console.WriteLine($"Sorted      : {string.Join(", ", sortedScores)}");
            Console.WriteLine($"Sum         : {sum}");
            Console.WriteLine($"Average     : {average:F2}");
            Console.WriteLine($"Max         : {maxScore}");
            Console.WriteLine($"Min         : {minScore}");

            if (invalidItems.Count > 0)
            {
                Console.WriteLine($"Ignored     : {string.Join(", ", invalidItems)}");
            }
        }
    }
}