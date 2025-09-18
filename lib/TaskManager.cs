using System.ComponentModel.Design;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace ToDo_List_Manager.lib
{
    public class TaskManager
    {
        private List<TaskItem> TaskItems { get; set; } = [];
        private JsonSerializerOptions JsonSerializerOptions { get; } = new JsonSerializerOptions() {WriteIndented = true};
        public void Start()
        {
            TaskItems = FetchTasks();
            TaskMenu();
        }

        public void TaskMenu()
        {   
            Console.Clear();
            Console.WriteLine("Main Menu:");
            
            Console.WriteLine("1. Add a task.\n2. View all Tasks.\n3. Mark Task As Complete.\n4. Delete task.\n5. Exit.");
            try
            {
                string input = Console.ReadLine()!.Trim();
                switch (input)
                {
                    case "1":
                        Addtask();
                        break;
                    case "2":
                        Viewtasks();
                        break;
                    case "3":
                        MarkAsComplete();
                        break;
                    case "4":
                        DeleteTask();
                        break;
                    case "5":
                        Console.WriteLine("Good bye");
                        Thread.Sleep(1000);
                        break;

                    default:
                        Console.WriteLine("Invalid input!");
                        Thread.Sleep(1000);
                        TaskMenu();
                        break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
        }

        private void DeleteTask()
        {
            int index = GetIndex();
            string check = Check();

            if (check.Equals("y", StringComparison.CurrentCultureIgnoreCase))
            {
                TaskItems.RemoveAt(index);
                Save();
                Console.WriteLine("Done.");
            }
            else
            {
                Console.WriteLine("Did not delete task.");
            }
            Thread.Sleep(1000);
            Viewtasks();
        }

        private string Check()
        {
            string input2 = "";
            List<string> inputList = ["y", "Y", "n", "N"];
            do
            {
                try
                {
                    Console.WriteLine("Are you sure you wanna save (y/n)?");
                    input2 = Console.ReadLine()!.Trim();

                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }
            } while (!inputList.Contains(input2));

            return input2;
        }

        private int GetIndex()
        {
            int index = 0;
            do
            {
                try
                {
                    DisplayTasks();
                    Console.WriteLine($"Select the task (0-{TaskItems.Count - 1})");
                    string input = Console.ReadLine()!.Trim();
                    index = int.Parse(input);
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }
            } while (index < 0 || index >= TaskItems.Count);
            return index;
        }

        private void MarkAsComplete()
        {
            int index = GetIndex();
            string input2 = Check();

            if (input2.Equals("y", StringComparison.CurrentCultureIgnoreCase))
            {
                TaskItems[index].IsComplete = true;
                Console.WriteLine("Done.");
                Save();
            }
            else
            {
                Console.WriteLine("Did not change completion status.");
            }
            Thread.Sleep(1000);
            Viewtasks();
        }

        private void Viewtasks()
        {
            string input = "";
            do
            {
                DisplayTasks();

                Console.WriteLine("Press (e) to exit.");
                input = Console.ReadLine()!.Trim();
            } while (!input.Equals("e", StringComparison.CurrentCultureIgnoreCase));
            TaskMenu();
        }

        private void Addtask()
        {
            Console.Clear();
            string description = GetDescription();
            string? dueDate = GetDueDate();
            string? priority = GetPriority();

            string input = Check();

            if (input.Equals("y", StringComparison.CurrentCultureIgnoreCase))
            {
                TaskItems.Add(new TaskItem(description: description, dueDate, priority));
                Save();
            }
            else
            {
                Console.WriteLine("Did not save the task!");
            }
            Thread.Sleep(1000);
            TaskMenu();

        }

        private void DisplayTasks()
        {
            Console.Clear();
            foreach (var taskItem in TaskItems)
            {
                Console.WriteLine("Tasks: ");
                Console.Write(TaskItems.IndexOf(taskItem) + " ");
                Console.WriteLine(taskItem.ToString());
            }
        }

        private string? GetPriority()
        {
            string? priority = "";
            do
            {
                try
                {
                    Console.WriteLine("Enter the priority (optional):");
                    Console.WriteLine("Select between [low, medium, high]");
                    priority = Console.ReadLine();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }
                List<string> stuff = ["low", "high", "medium"];
                if (stuff.Contains(priority!.ToLower()))
                {
                    break;
                }

                if (string.IsNullOrEmpty(priority))
                {
                    break;
                }
            } while (true);


            return string.IsNullOrEmpty(priority) ? null : priority;
        }

        private string? GetDueDate()
        {
            string? date = "";
            try
            {
                Console.WriteLine("Enter the dueDate (optional):");
                Console.WriteLine("use the format (year-month-day)");
                date = Console.ReadLine();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error: {e.Message}");
            }
            string temp = date!;
            return string.IsNullOrEmpty(date) ? null : temp;
        }

        private string GetDescription()
        {
            string description = "";
            do
            {
                try
                {
                    Console.WriteLine("Enter the task description:");
                    description = Console.ReadLine()!.Trim();
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Error: {e.Message}");
                }
            } while (string.IsNullOrEmpty(description));
            return description;
        }

        private List<TaskItem> FetchTasks()
        {
            try
            {
                var data = File.ReadAllText("assets/tasks.json");
                return JsonSerializer.Deserialize<List<TaskItem>>(data)!;
            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.Message}");
                return [];
            }
        }

        public void Save()
        {
            try
            {
                var UpdatedJson = JsonSerializer.Serialize(TaskItems, JsonSerializerOptions);
                File.WriteAllText("assets/tasks.json", UpdatedJson);
                Console.WriteLine("Task has been saved.");
                FetchTasks();
            }
            catch (Exception e)
            {
                Console.WriteLine($"{e.Message}");
                throw new Exception();
            }
        }
    }

}