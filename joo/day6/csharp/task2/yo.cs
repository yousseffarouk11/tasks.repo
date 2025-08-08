using System;
using System.IO;

namespace FileManagerApp
{

    interface IFileManager
    {
        void WriteToFile();
        void ReadFromFile();
        void EditFileContent();
        void DeleteFile();
    }

  
    class SimpleFileManager : IFileManager
    {
        private string fileName = "data.txt";

        public void WriteToFile()
        {
            File.WriteAllText(fileName, "Hello! This is a new file.");
            Console.WriteLine("File written successfully.");
        }

        public void ReadFromFile()
        {
            if (File.Exists(fileName))
            {
                string content = File.ReadAllText(fileName);
                Console.WriteLine("File content:\n" + content);
            }
            else
            {
                Console.WriteLine("File does not exist.");
            }
        }

        public void EditFileContent()
        {
            if (File.Exists(fileName))
            {
                Console.Write("Enter new content: ");
                string newContent = Console.ReadLine();
                File.WriteAllText(fileName, newContent);
                Console.WriteLine("File edited successfully.");
            }
            else
            {
                Console.WriteLine("File does not exist.");
            }
        }

        public void DeleteFile()
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
                Console.WriteLine("File deleted successfully.");
            }
            else
            {
                Console.WriteLine("File does not exist.");
            }
        }
    }

    // 3. Main program
    class Program
    {
        static void Main(string[] args)
        {
            IFileManager fileManager = new SimpleFileManager(); 

            bool running = true;

            while (running)
            {
                Console.WriteLine("\nMenu:");
                Console.WriteLine("1. Write to file");
                Console.WriteLine("2. Read from file");
                Console.WriteLine("3. Edit file");
                Console.WriteLine("4. Delete file");
                Console.WriteLine("5. Exit");
                Console.Write("Choose (1-5): ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        fileManager.WriteToFile();
                        break;
                    case "2":
                        fileManager.ReadFromFile();
                        break;
                    case "3":
                        fileManager.EditFileContent();
                        break;
                    case "4":
                        fileManager.DeleteFile();
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine("Exiting...");
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
