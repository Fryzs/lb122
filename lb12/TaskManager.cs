using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    using System.Collections.Generic;

    public class TaskManager
    {
        public List<Task> Tasks = new List<Task>();

        public void CreateTask(Task task)
        {
            Tasks.Add(task);
        }

        public void DeleteTask(Task task)
        {
            Tasks.Remove(task);
        }

        public void ChangePriority(Task task, int priority)
        {
            task.Priority = priority;
        }

        public void CompleteTask(Task task)
        {
            task.IsCompleted = true;
        }
    }
}
