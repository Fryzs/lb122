using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lb12
{
    public class EditTaskCommand : ICommand
    {
        private TodoTask task;
        private string newTitle;
        private string oldTitle;

        public EditTaskCommand(TodoTask task, string newTitle)
        {
            this.task = task;
            this.newTitle = newTitle;
            oldTitle = task.Title;
        }

        public void Execute()
        {
            task.Title = newTitle;
        }

        public void Undo()
        {
            task.Title = oldTitle;
        }
    }
}
