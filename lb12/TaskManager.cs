namespace lb12
{
    /// <summary>Отримувач команд: список завдань та операції над ним.</summary>
    public class TaskManager
    {
        private readonly List<TodoTask> tasks = new List<TodoTask>();

        public IReadOnlyList<TodoTask> Tasks => tasks;

        public void CreateTask(TodoTask task) => tasks.Add(task);

        /// <summary>Вставляє завдання на задану позицію (для скасування видалення).</summary>
        public void InsertTask(int index, TodoTask task) =>
            tasks.Insert(Math.Clamp(index, 0, tasks.Count), task);

        /// <summary>Видаляє завдання і повертає позицію, на якій воно було (-1, якщо не знайдено).</summary>
        public int DeleteTask(TodoTask task)
        {
            int index = tasks.IndexOf(task);
            if (index >= 0) tasks.RemoveAt(index);
            return index;
        }

        public void ChangePriority(TodoTask task, int priority) => task.Priority = priority;

        public void SetCompleted(TodoTask task, bool completed) => task.IsCompleted = completed;
    }
}
