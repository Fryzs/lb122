using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    public class ChangePriorityCommand : ICommand
    {
        private TaskManager manager;
        private TodoTask task;
        private int newPriority;
        private int oldPriority;

        public ChangePriorityCommand(TaskManager manager, TodoTask task, int priority)
        {
            this.manager = manager;
            this.task = task;
            newPriority = priority;
            oldPriority = task.Priority;
        }

        public void Execute()
        {
            manager.ChangePriority(task, newPriority);
        }

        public void Undo()
        {
            manager.ChangePriority(task, oldPriority);
        }
    }
}
