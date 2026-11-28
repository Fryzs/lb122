namespace lb12
{
    public class CompleteTaskCommand : ICommand
    {
        private readonly TaskManager manager;
        private readonly TodoTask task;
        private readonly bool oldState;

        public CompleteTaskCommand(TaskManager manager, TodoTask task)
        {
            this.manager = manager;
            this.task = task;
            oldState = task.IsCompleted;
        }

        public void Execute() => manager.SetCompleted(task, true);

        public void Undo() => manager.SetCompleted(task, oldState);
    }
}
