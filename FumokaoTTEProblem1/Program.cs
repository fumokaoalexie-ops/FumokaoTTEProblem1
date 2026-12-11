using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

class program
{
    static HashSet<string> ids = new HashSet<string>();
    static Dictionary<string, int> scores = new Dictionary<string, int>();
    static Dictionary<string, string> names = new Dictionary<string, string>();

    static void Main()
    {
        int choice = 0;

        while (choice != 5)
        {
            Console.WriteLine("============================================");
            Console.WriteLine("\n===TOURNAMENT RANKING MANAGEMENT SYSTEM===");
            Console.WriteLine("============================================");
            Console.WriteLine("[1]REGISTER PARTICIPANT");
            Console.WriteLine("[2]SEARCH PARTICIPANT");
            Console.WriteLine("[3]DISPLAY ALL PARTICIPANT");
            Console.WriteLine("[4]DISPLAY TOP SCORER");
            Console.WriteLine("[5]EXIT");
            Console.Write("Enter Choice: ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    RegisterParticipant();
                    break;

                case 2:
                    SearchParticipant();
                    break;

                case 3:
                    DisplayAllParticipants();
                    break;

                case 4:
                    DisplayTopScorer();
                    break;

                case 5:
                    Console.WriteLine("Thank you for using the program.");
                    break;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;

            }
        }
    }
    static void RegisterParticipant()
    {
        Console.Write("Enter ID: ");
        string id = Console.ReadLine();

        if (ids.Contains(id))
        {
            Console.WriteLine("Duplicate ID not allowed.");
            return;
        }

        ids.Add(id);

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Score: ");
        int score = Convert.ToInt32(Console.ReadLine());

        names.Add(id, name);
        scores.Add(id, score);

        Console.WriteLine("Participant registered successfully.");
    }

    static void SearchParticipant()
    {
        Console.Write("Enter ID to search: ");
        string id = Console.ReadLine();

        if (scores.ContainsKey(id))
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Name: " + names[id]);
            Console.WriteLine("Score: " + scores[id]);
        }
        else
        {
            Console.WriteLine("Participant not found.");
        }
    }

    static void DisplayAllParticipants()
    {
        Console.WriteLine("\nList of Participants:");

        foreach (string id in ids)
        {
            Console.WriteLine("ID: " + id +
                              " | Name: " + names[id] +
                              " | Score: " + scores[id]);
        }

        Console.WriteLine("Total Participants: " + ids.Count);
    }

    static void DisplayTopScorer()
    {
        if (scores.Count == 0)
        {
            Console.WriteLine("No participants available.");
            return;
        }

        int highest = -1;

        foreach (var item in scores)
        {
            if (item.Value > highest)
            {
                highest = item.Value;
            }
        }

        Console.WriteLine("\nTop Scorer(s):");

        foreach (var item in scores)
        {
            if (item.Value == highest)
            {
                Console.WriteLine("ID: " + item.Key +
                                  " | Name: " + names[item.Key] +
                                  " | Score: " + item.Value);
            }
        }
    }
}