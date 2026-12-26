using System;

namespace Text_Based_Adventure_Game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Start();
        }

        static void Start()
        {
            Console.WriteLine("=== The Sunken Bell ===");
            Console.WriteLine("You are standing on a foggy dock at dawn. A ferry bell rings");
            Console.WriteLine("somewhere out in the mist, and a lantern swings from a post");
            Console.WriteLine("beside you. A narrow path leads into the marsh.");
            Console.WriteLine();

            bool hasLantern = false;

            while (true)
            {
                Console.WriteLine("What do you do?");
                Console.WriteLine("  1. Take the lantern");
                Console.WriteLine("  2. Follow the path into the marsh");
                Console.WriteLine("  3. Wait on the dock for the ferry");
                Console.Write("> ");

                string choice = ReadChoice();
                if (choice == null) return;

                if (choice == "1")
                {
                    if (hasLantern)
                    {
                        Console.WriteLine("\nYou already have the lantern.\n");
                    }
                    else
                    {
                        hasLantern = true;
                        Console.WriteLine("\nYou take the lantern. Its light cuts a small,");
                        Console.WriteLine("steady circle through the fog.\n");
                    }
                }
                else if (choice == "2")
                {
                    if (ExploreMarsh(hasLantern))
                    {
                        return;
                    }
                }
                else if (choice == "3")
                {
                    Console.WriteLine("\nYou wait. The bell rings twice more, then stops.");
                    Console.WriteLine("No ferry comes. Cold and stiff, you walk home as the");
                    Console.WriteLine("fog lifts. Some mornings are not meant for crossings.");
                    Console.WriteLine("\n*** The End ***");
                    return;
                }
                else
                {
                    Console.WriteLine("\nPlease enter 1, 2, or 3.\n");
                }
            }
        }

        // Returns true when the game has ended.
        static bool ExploreMarsh(bool hasLantern)
        {
            Console.WriteLine("\nThe path winds between black pools and tall reeds.");

            if (!hasLantern)
            {
                Console.WriteLine("Without a light, you soon lose the path. You turn back");
                Console.WriteLine("while you still can and reach the dock muddy, but safe.\n");
                return false;
            }

            Console.WriteLine("By lantern light you spot a half-sunken rowboat tied to a");
            Console.WriteLine("post, and beyond it, a stone causeway crossing the marsh.");
            Console.WriteLine();
            Console.WriteLine("What do you do?");
            Console.WriteLine("  1. Untie the rowboat and row toward the bell");
            Console.WriteLine("  2. Walk the stone causeway");
            Console.Write("> ");

            string choice = ReadChoice();
            if (choice == null) return true;

            if (choice == "1")
            {
                Console.WriteLine("\nThe boat leaks, but slowly. You row toward the bell");
                Console.WriteLine("until a ferry looms out of the fog, lanterns blazing.");
                Console.WriteLine("The ferryman hauls you aboard without a word, then nods");
                Console.WriteLine("at your lantern. \"Good. You came prepared.\"");
                Console.WriteLine("\n*** The End - you made the crossing ***");
                return true;
            }

            if (choice == "2")
            {
                Console.WriteLine("\nThe causeway is slick, and halfway across the stones");
                Console.WriteLine("give way to open water. You wade back, soaked to the");
                Console.WriteLine("knees, and return to the dock.\n");
                return false;
            }

            Console.WriteLine("\nPlease enter 1 or 2. You head back to the dock.\n");
            return false;
        }

        // Returns null on end-of-input so scripted or piped runs exit cleanly.
        static string ReadChoice()
        {
            string line = Console.ReadLine();
            if (line == null)
            {
                return null;
            }
            return line.Trim();
        }
    }
}
