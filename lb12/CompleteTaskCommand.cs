using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    public class CompleteTaskCommand : ICommand
    {
        private Task task;
        private bool oldState;

        public CompleteTaskCommand(Task task)
        {
            this.task = task;
            oldState = task.IsCompleted;
        }

        public void Execute()
        {
            task.IsCompleted = true;
        }

        public void Undo()
        {
            task.IsCompleted = oldState;
        }
    }
}
