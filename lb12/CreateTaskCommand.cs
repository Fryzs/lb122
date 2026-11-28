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
        private TodoTask task;

        public CreateTaskCommand(TaskManager manager, TodoTask task)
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
