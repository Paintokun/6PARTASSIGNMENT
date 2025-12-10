using System;
using System.Collections.Generic;

namespace SixPartAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // PART 1
            // Create a one dimensional array of strings
            string[] words = { "Luffy", "Zoro", "Yamato", "Loki" };

            // Ask for a texr
            Console.WriteLine("Please enter some text to append to each string:");
            string userInput = Console.ReadLine();

            for (int i = 0; i < words.Length; i++)
            {
                words[i] += userInput;
            }

            // Print updated strings
            Console.WriteLine("\nUpdated strings from Part 1:");
            for (int i = 0; i < words.Length; i++)
            {
                Console.WriteLine(words[i]);
            }

            // PART 2
            Console.WriteLine("\nPART 2: Fixing an infinite loop example");

            int counter = 0;

            // Fixed loop  condition eventually becomes false
            while (counter < 5)
            {
                Console.WriteLine("Loop iteration: " + counter);
                counter++; // this is to prevent the loop from running forever
            }

            // PART 3
            Console.WriteLine("\nPART 3: Loop using '<' operator");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Less-than loop i = {i}");
            }

            Console.WriteLine("\nPART 3: Loop using '<=' operator");
            for (int j = 0; j <= 3; j++)
            {
                Console.WriteLine($"Less-than-or-equal loop j = {j}");
            }

            // PART 4
            // List with all unique values
            List<string> items = new List<string>()
            {
                "Straw Hats",
                "Yonkos",
                "Red Haired Pirates",
                "Whiteebeard Pirates",
                "Navy"
            };

            Console.WriteLine("\nPART 4: Enter text to search for in the unique list:");
            string searchInput = Console.ReadLine();

            bool foundMatch = false;

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].ToLower() == searchInput.ToLower())
                {
                    Console.WriteLine($"Match found! '{items[i]}' is at index {i}");
                    foundMatch = true;
                    break; // Stop after FIRST match
                }
            }

            if (!foundMatch)
            {
                Console.WriteLine("Your input is not on the list.");
            }

            // PART 5
            // List containing duplicates
            List<string> duplicatesList = new List<string>()
            {
                "Navy",
                "Nami",
                "Red",
                "Sanji",
                "Yonkos",
                "Cross Guild"
            };

            Console.WriteLine("\nPART 5: Enter text to search for in the duplicate list:");
            string dupSearch = Console.ReadLine();

            bool foundDuplicates = false;

            // Loop through entire list and find ALL matches
            for (int i = 0; i < duplicatesList.Count; i++)
            {
                if (duplicatesList[i].ToLower() == dupSearch.ToLower())
                {
                    Console.WriteLine($"Match found at index {i}");
                    foundDuplicates = true;
                }
            }

            if (!foundDuplicates)
            {
                Console.WriteLine("Your input is not on the list.");
            }

            // PART 6
            // List with duplicates
            List<string> part6List = new List<string>()
            {
                "Hi",
                "Hello",
                "Hey",
                "Howdy",
                "Hello", // duplicate
                "Hi"  // duplicate
            };

            // HashSet to track items we've seen already
            HashSet<string> seenItems = new HashSet<string>();

            Console.WriteLine("\nPART 6: Checking each item for uniqueness:");

            // Foreach loop that checks uniqueness
            foreach (string item in part6List)
            {
                if (seenItems.Contains(item))
                {
                    Console.WriteLine($"{item} - this item is a duplicate");
                }
                else
                {
                    Console.WriteLine($"{item} - this item is unique");
                    seenItems.Add(item);
                }
            }

            Console.WriteLine("\nProgram complete! Press Enter to exit.");
            Console.ReadLine();
        }
    }
}
