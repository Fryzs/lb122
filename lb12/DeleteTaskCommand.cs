namespace lb12
{
    public class DeleteTaskCommand : ICommand
    {
        private readonly TaskManager manager;
        private readonly TodoTask task;
        private int index = -1;

        public DeleteTaskCommand(TaskManager manager, TodoTask task)
        {
            this.manager = manager;
            this.task = task;
        }

        public void Execute()
        {
            index = manager.DeleteTask(task);
        }

        // Завдання повертається на своє місце, а не в кінець списку.
        public void Undo()
        {
            if (index >= 0)
                manager.InsertTask(index, task);
        }
    }
}
