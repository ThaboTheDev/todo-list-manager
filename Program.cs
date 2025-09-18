using ToDo_List_Manager.lib;

namespace ToDo_List_Manager
{
    public class Program
    {
        public static void Main(String[] args)
        {
            var Task = new TaskManager();
            Task.Start();
        }
    }
}