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
            btnAdd.Location = new Point(86, 270);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add Task";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(167, 270);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(75, 23);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click_1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(248, 270);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnPriority
            // 
            btnPriority.Location = new Point(329, 260);
            btnPriority.Name = "btnPriority";
            btnPriority.Size = new Size(75, 42);
            btnPriority.TabIndex = 3;
            btnPriority.Text = "Change Priority";
            btnPriority.UseVisualStyleBackColor = true;
            btnPriority.Click += btnPriority_Click;
            // 
            // btnComplete
            // 
            btnComplete.Location = new Point(410, 262);
            btnComplete.Name = "btnComplete";
            btnComplete.Size = new Size(75, 38);
            btnComplete.TabIndex = 4;
            btnComplete.Text = "Complete";
            btnComplete.UseVisualStyleBackColor = true;
            btnComplete.Click += btnComplete_Click;
            // 
            // btnUndo
            // 
            btnUndo.Location = new Point(491, 270);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(75, 23);
            btnUndo.TabIndex = 5;
            btnUndo.Text = "Undo";
            btnUndo.UseVisualStyleBackColor = true;
            btnUndo.Click += btnUndo_Click;
            // 
            // btnRedo
            // 
            btnRedo.Location = new Point(572, 270);
            btnRedo.Name = "btnRedo";
            btnRedo.Size = new Size(75, 23);
            btnRedo.TabIndex = 6;
            btnRedo.Text = "Redo";
            btnRedo.UseVisualStyleBackColor = true;
            btnRedo.Click += btnRedo_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(74, 94);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(283, 94);
            listBox1.TabIndex = 8;
            // 
            // textBoxTitle
            // 
            textBoxTitle.Location = new Point(385, 94);
            textBoxTitle.Name = "textBoxTitle";
            textBoxTitle.Size = new Size(100, 23);
            textBoxTitle.TabIndex = 9;
            // 
            // numericPriority
            // 
            numericPriority.Location = new Point(542, 95);
            numericPriority.Name = "numericPriority";
            numericPriority.Size = new Size(120, 23);
            numericPriority.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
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
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericPriority).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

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
