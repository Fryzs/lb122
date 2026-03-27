using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    public class DeleteTaskCommand : ICommand
    {
        private TaskManager manager;
        private Task task;

        public DeleteTaskCommand(TaskManager manager, Task task)
        {
            this.manager = manager;
            this.task = task;
        }

        public void Execute()
        {
            manager.DeleteTask(task);
        }

        public void Undo()
        {
            manager.CreateTask(task);
        }
    }
}
