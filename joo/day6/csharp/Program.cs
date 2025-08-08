using System;
using System.IO;

namespace FileManagerApp
{
    class Program
    {
      
        static string fileName = "data.txt";

        static void Main(string[] args)
        {
            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n===== Simple File Manager =====");
                Console.WriteLine("1. Write to file");
                Console.WriteLine("2. Read file");
                Console.WriteLine("3. Edit file content");
                Console.WriteLine("4. Delete file");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option (1-5): ");

                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        WriteToFile();
                        break;
                    case "2":
                        ReadFromFile();
                        break;
                    case "3":
                        EditFileContent();
                        break;
                    case "4":
                        DeleteFile();
                        break;
                    case "5":
                        isRunning = false;
                        Console.WriteLine("Exiting the program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
                        break;
                }
            }
        }

        static void WriteToFile()
        {
            StreamWriter writer = new StreamWriter(fileName);
            writer.WriteLine("Hello! This is a new file.");
            writer.Close();
            Console.WriteLine(" File written successfully.");
        }

        static void ReadFromFile()
        {
            if (File.Exists(fileName))
            {
                string content = File.ReadAllText(fileName);
                Console.WriteLine(" File Content:\n" + content);
            }
            else
            {
                Console.WriteLine(" File does not exist.");
            }
        }

        static void EditFileContent()
        {
            if (File.Exists(fileName))
            {
                Console.WriteLine("Enter new content for the file:");
                string newText = Console.ReadLine();
                File.WriteAllText(fileName, newText);
                Console.WriteLine(" File updated successfully.");
            }
            else
            {
                Console.WriteLine(" File does not exist.");
            }
        }

        static void DeleteFile()
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                Console.WriteLine(" File deleted successfully.");
            }
            else
            {
                Console.WriteLine(" File does not exist.");
            }
        }
    }
}
