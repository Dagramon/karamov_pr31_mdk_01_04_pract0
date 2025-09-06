namespace karamov_pr31
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxName = new TextBox();
            numericUpDownAge = new NumericUpDown();
            label1 = new Label();
            buttonAdd = new Button();
            buttonStop = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).BeginInit();
            SuspendLayout();
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(46, 46);
            textBoxName.Name = "textBoxName";
            textBoxName.PlaceholderText = "Имя";
            textBoxName.Size = new Size(100, 23);
            textBoxName.TabIndex = 0;
            // 
            // numericUpDownAge
            // 
            numericUpDownAge.Location = new Point(46, 91);
            numericUpDownAge.Maximum = new decimal(new int[] { 35, 0, 0, 0 });
            numericUpDownAge.Minimum = new decimal(new int[] { 16, 0, 0, 0 });
            numericUpDownAge.Name = "numericUpDownAge";
            numericUpDownAge.Size = new Size(100, 23);
            numericUpDownAge.TabIndex = 2;
            numericUpDownAge.Value = new decimal(new int[] { 16, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 73);
            label1.Name = "label1";
            label1.Size = new Size(50, 15);
            label1.TabIndex = 3;
            label1.Text = "Возраст";
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(58, 129);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(75, 23);
            buttonAdd.TabIndex = 4;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(58, 169);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(75, 23);
            buttonStop.TabIndex = 5;
            buttonStop.Text = "Стоп";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(200, 251);
            Controls.Add(buttonStop);
            Controls.Add(buttonAdd);
            Controls.Add(label1);
            Controls.Add(numericUpDownAge);
            Controls.Add(textBoxName);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)numericUpDownAge).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public TextBox textBoxName;
        public NumericUpDown numericUpDownAge;
        private Label label1;
        private Button buttonAdd;
        private Button buttonStop;
    }
}