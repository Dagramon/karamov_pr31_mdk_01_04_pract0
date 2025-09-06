namespace karamov_pr31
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
            buttonAdd = new Button();
            listBox1 = new ListBox();
            label1 = new Label();
            labelAmount = new Label();
            menuStrip1 = new MenuStrip();
            FindOldestAndYoungest = new ToolStripMenuItem();
            CountAverageAge = new ToolStripMenuItem();
            SortByAlphabet = new ToolStripMenuItem();
            FindByName = new ToolStripMenuItem();
            textBoxNameToFind = new ToolStripTextBox();
            FindButton = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(307, 90);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(146, 23);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Добавить студентов";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(234, 164);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(294, 274);
            listBox1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(330, 129);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 3;
            label1.Text = "Список студентов";
            // 
            // labelAmount
            // 
            labelAmount.AutoSize = true;
            labelAmount.Location = new Point(339, 146);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(84, 15);
            labelAmount.TabIndex = 4;
            labelAmount.Text = "Количество: 0";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { FindOldestAndYoungest, CountAverageAge, SortByAlphabet, FindByName });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // FindOldestAndYoungest
            // 
            FindOldestAndYoungest.Name = "FindOldestAndYoungest";
            FindOldestAndYoungest.Size = new Size(179, 20);
            FindOldestAndYoungest.Text = "Найти младшего и старшего";
            FindOldestAndYoungest.Click += FindOldestAndYoungest_Click;
            // 
            // CountAverageAge
            // 
            CountAverageAge.Name = "CountAverageAge";
            CountAverageAge.Size = new Size(215, 20);
            CountAverageAge.Text = "Посчитать средний возраст группы";
            CountAverageAge.Click += CountAverageAge_Click;
            // 
            // SortByAlphabet
            // 
            SortByAlphabet.Name = "SortByAlphabet";
            SortByAlphabet.Size = new Size(219, 20);
            SortByAlphabet.Text = "Сортировать в алфавитном порядке";
            SortByAlphabet.Click += SortByAlphabet_Click;
            // 
            // FindByName
            // 
            FindByName.DropDownItems.AddRange(new ToolStripItem[] { textBoxNameToFind, FindButton });
            FindByName.Name = "FindByName";
            FindByName.Size = new Size(110, 20);
            FindByName.Text = "Поиск по имени";
            // 
            // textBoxNameToFind
            // 
            textBoxNameToFind.Name = "textBoxNameToFind";
            textBoxNameToFind.Size = new Size(100, 23);
            // 
            // FindButton
            // 
            FindButton.Name = "FindButton";
            FindButton.Size = new Size(180, 22);
            FindButton.Text = "Найти";
            FindButton.Click += FindButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelAmount);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Controls.Add(buttonAdd);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Список студентов";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericUpDown1;
        private Button buttonAdd;
        private ListBox listBox1;
        private Label label1;
        private Label labelAmount;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem FindOldestAndYoungest;
        private ToolStripMenuItem CountAverageAge;
        private ToolStripMenuItem SortByAlphabet;
        private ToolStripMenuItem FindByName;
        private ToolStripTextBox textBoxNameToFind;
        private ToolStripMenuItem FindButton;
    }
}
