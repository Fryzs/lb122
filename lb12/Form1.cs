namespace lb12
{
    public partial class Form1 : Form
    {
        TaskManager manager = new TaskManager();
        CommandManager commandManager = new CommandManager();

        public Form1()
        {
            InitializeComponent();
        }

        private void UpdateList()
        {
            listBox1.Items.Clear();
            foreach (var task in manager.Tasks)
            {
                listBox1.Items.Add(task);
            }
        }


        private void btnPriority_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            Task task = (Task)listBox1.SelectedItem;

            var command = new ChangePriorityCommand(manager, task, (int)numericPriority.Value);
            commandManager.ExecuteCommand(command);

            UpdateList();
        }

        private void btnComplete_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            Task task = (Task)listBox1.SelectedItem;

            var command = new CompleteTaskCommand(task);
            commandManager.ExecuteCommand(command);

            UpdateList();
        }



        private void btnUndo_Click(object sender, EventArgs e)
        {
            commandManager.Undo();
            UpdateList();
        }

        private void btnRedo_Click(object sender, EventArgs e)
        {
            commandManager.Redo();
            UpdateList();
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            Task task = (Task)listBox1.SelectedItem;

            var command = new EditTaskCommand(task, textBoxTitle.Text);
            commandManager.ExecuteCommand(command);

            UpdateList();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            Task task = new Task(textBoxTitle.Text, (int)numericPriority.Value);

            var command = new CreateTaskCommand(manager, task);
            commandManager.ExecuteCommand(command);

            UpdateList();
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            Task task = (Task)listBox1.SelectedItem;

            var command = new DeleteTaskCommand(manager, task);
            commandManager.ExecuteCommand(command);

            UpdateList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
