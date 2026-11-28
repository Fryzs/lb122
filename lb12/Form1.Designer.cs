namespace lb12
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblPriority = new System.Windows.Forms.Label();
            lblTitle = new System.Windows.Forms.Label();
            lblTasks = new System.Windows.Forms.Label();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnPriority = new Button();
            btnComplete = new Button();
            btnUndo = new Button();
            btnRedo = new Button();
            listBox1 = new ListBox();
            textBoxTitle = new TextBox();
            numericPriority = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numericPriority).BeginInit();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Location = new System.Drawing.Point(460, 134);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(115, 32);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Task";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new System.Drawing.Point(585, 134);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(115, 32);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new System.Drawing.Point(460, 174);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(115, 32);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnPriority
            // 
            btnPriority.Location = new System.Drawing.Point(585, 174);
            btnPriority.Name = "btnPriority";
            btnPriority.Size = new System.Drawing.Size(115, 32);
            btnPriority.TabIndex = 3;
            btnPriority.Text = "Change priority";
            btnPriority.UseVisualStyleBackColor = true;
            btnPriority.Click += btnPriority_Click;
            // 
            // btnComplete
            // 
            btnComplete.Location = new System.Drawing.Point(460, 214);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new System.Drawing.Size(240, 32);
            btnComplete.TabIndex = 4;
            btnComplete.Text = "Complete";
            btnComplete.UseVisualStyleBackColor = true;
            btnComplete.Click += btnComplete_Click;
            // 
            // btnUndo
            // 
            btnUndo.Location = new System.Drawing.Point(460, 330);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new System.Drawing.Size(115, 32);
            btnUndo.TabIndex = 5;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += btnUndo_Click;
            // 
            // btnRedo
            // 
            btnRedo.Location = new System.Drawing.Point(585, 330);
            btnRedo.Name = "btnRedo";
            btnRedo.Size = new System.Drawing.Size(115, 32);
            btnRedo.TabIndex = 6;
            btnRedo.Text = "Redo";
            btnRedo.UseVisualStyleBackColor = true;
            btnRedo.Click += btnRedo_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new System.Drawing.Point(20, 38);
            listBox1.Name = "listBox1";
            listBox1.Size = new System.Drawing.Size(420, 324);
            listBox1.TabIndex = 8;
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new System.Drawing.Point(460, 38);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new System.Drawing.Size(240, 23);
            textBoxTitle.TabIndex = 9;
            // 
            // numericPriority
            // 
            numericPriority.Location = new System.Drawing.Point(460, 92);
            numericPriority.Name = "numericPriority";
            numericPriority.Size = new System.Drawing.Size(240, 23);
            numericPriority.TabIndex = 10;
            // 
            // lblTasks
            // 
            lblTasks.AutoSize = true;
            lblTasks.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTasks.Location = new System.Drawing.Point(20, 16);
            lblTasks.Name = "lblTasks";
            lblTasks.Text = "Завдання";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(460, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Назва";
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblPriority.Location = new System.Drawing.Point(460, 70);
            lblPriority.Name = "lblPriority";
            lblPriority.Text = "Пріоритет";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(720, 382);
            Controls.Add(lblPriority);
            Controls.Add(lblTitle);
            Controls.Add(lblTasks);
            Controls.Add(numericPriority);
            Controls.Add(textBoxTitle);
            Controls.Add(listBox1);
            Controls.Add(btnRedo);
            Controls.Add(btnUndo);
            Controls.Add(btnComplete);
            Controls.Add(btnPriority);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Name = "Form1";
            Text = "Менеджер завдань";
            ((System.ComponentModel.ISupportInitialize)numericPriority).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTasks;

        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnPriority;
        private Button btnComplete;
        private Button btnUndo;
        private Button btnRedo;
        private ListBox listBox1;
        private TextBox textBoxTitle;
        private NumericUpDown numericPriority;
    }
}
