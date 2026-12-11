using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace DeveloperTraining
{
    class Program
    {
        static void Main(string[] args)
        {
            TaskManager manager = new TaskManager();

            while (true)
            {
                Console.Write("\n===== TASK TRACKER =====\n1. View Tasks\n2. Add Task\n3. Complete Task\n4. Exit\n5. About\n\nEnter your choice: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PrintTasks(manager.GetTasks());
                        break;

                    case "2":
                        AddTask(manager);
                        break;

                    case "3":
                        CompleteTask(manager);
                        break;

                    case "4":
                        return;

                    case "5":
                        Console.WriteLine("Task Tracker v1.0\r\nCreated as part of my C# developer training.");
                        break;

                    default:
                        Console.WriteLine("\nInvalid input, please enter 1, 2, or 3.");
                        break;

                }
            }

        }

        public static void PrintTasks(IReadOnlyList<TaskItem> tasks)
        {

            for (int i = 0; i < tasks.Count; i++)
            {
                if (tasks[i].IsCompleted)
                {
                    Console.WriteLine((i + 1) + ". [x] " + tasks[i].Title);
                }
                else
                {
                    Console.WriteLine((i + 1) + ". [ ] " + tasks[i].Title);
                }
            }

        }
        public static void AddTask(TaskManager manager)
        {

            Console.Write("Please Enter A Task: ");
            string? title = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Invalid task name.");
                Console.Write("Please Enter A Task: ");
                title = Console.ReadLine();
            }

            manager.AddTask(title);
        }

        public static void CompleteTask(TaskManager manager)
        {
            PrintTasks(manager.GetTasks());
            Console.Write("Enter the task number to complete: ");
            string? input = Console.ReadLine();
            bool success = int.TryParse(input, out int taskNumber);

            if (!success || taskNumber < 1 || taskNumber > manager.GetTasks().Count)
            {
                Console.WriteLine("Invalid task number");
                return;
            }

            manager.CompleteTask(taskNumber);
            Console.WriteLine("Task is completed successfully!");

        }
    }
}

    


