using System.Text;

namespace ToDo_List_Manager.lib
{
    public class TaskItem(string description, string? dueDate, string? priority, bool isComplete = false)
    {
        public string Description { get; set; } = description;
        public bool IsComplete { get; set; } = isComplete;
        public string? DueDate { get; set; } = dueDate;
        public string? Priority { get; set; } = priority;

        public override string ToString()
        {
            StringBuilder sb = new();
            sb.AppendLine($"Description: {Description}");
            sb.AppendLine($"isComplete: {IsComplete}");
            sb.AppendLine($"DueDate: {DueDate ?? "-"}");
            sb.AppendLine($"Priority: {Priority ?? "-"}");
            return sb.ToString();
        }
    }
}