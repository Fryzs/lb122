namespace lb12
{
    public partial class Form1 : Form
    {
        private readonly TaskManager manager = new TaskManager();
        private readonly CommandManager commandManager = new CommandManager();

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            UpdateList(null);
        }

        private TodoTask? SelectedTask => listBox1.SelectedItem as TodoTask;

        /// <summary>
        /// Оновлює список, зберігаючи виділення (раніше після кожної дії його
        /// доводилось шукати знову), і вмикає Undo/Redo лише коли є що скасувати.
        /// </summary>
        private void UpdateList(TodoTask? select)
        {
            listBox1.BeginUpdate();
            listBox1.Items.Clear();
            foreach (var task in manager.Tasks)
                listBox1.Items.Add(task);
            if (select != null && listBox1.Items.Contains(select))
                listBox1.SelectedItem = select;
            listBox1.EndUpdate();

            btnUndo.Enabled = commandManager.CanUndo;
            btnRedo.Enabled = commandManager.CanRedo;
        }

        private void Run(ICommand command, TodoTask? select)
        {
            commandManager.ExecuteCommand(command);
            UpdateList(select);
        }

        private string? ReadTitle()
        {
            string title = textBoxTitle.Text.Trim();
            if (title.Length > 0) return title;

            MessageBox.Show(this, "Введіть назву завдання.", "Завдання", MessageBoxButtons.OK, MessageBoxIcon.Information);
            textBoxTitle.Focus();
            return null;
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (ReadTitle() is not { } title) return;
            var task = new TodoTask(title, (int)numericPriority.Value);
            Run(new CreateTaskCommand(manager, task), task);
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (SelectedTask is not { } task || ReadTitle() is not { } title) return;
            Run(new EditTaskCommand(task, title), task);
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (SelectedTask is not { } task) return;
            Run(new DeleteTaskCommand(manager, task), null);
        }

        private void btnPriority_Click(object sender, EventArgs e)
        {
            if (SelectedTask is not { } task) return;
            Run(new ChangePriorityCommand(manager, task, (int)numericPriority.Value), task);
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (SelectedTask is not { } task) return;
            Run(new CompleteTaskCommand(manager, task), task);
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            var selected = SelectedTask;
            commandManager.Undo();
            UpdateList(selected);
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            var selected = SelectedTask;
            commandManager.Redo();
            UpdateList(selected);
        }
    }
}
