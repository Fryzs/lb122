using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    public class CreateTaskCommand : ICommand
    {
        private TaskManager manager;
        private Task task;

        public CreateTaskCommand(TaskManager manager, Task task)
        {
            this.manager = manager;
            this.task = task;
        }

        public void Execute()
        {
            manager.CreateTask(task);
        }

        public void Undo()
        {
            manager.DeleteTask(task);
        }
    }
}
