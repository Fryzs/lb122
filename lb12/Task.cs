using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    public class Task
    {
        public string Title { get; set; }
        public int Priority { get; set; }
        public bool IsCompleted { get; set; }

        public Task(string title, int priority)
        {
            Title = title;
            Priority = priority;
            IsCompleted = false;
        }

        public override string ToString()
        {
            return $"{Title} | Priority: {Priority} | Completed: {IsCompleted}";
        }
    }
}
