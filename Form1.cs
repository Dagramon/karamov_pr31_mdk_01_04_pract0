namespace karamov_pr31
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Form2 addingForm;

        public void UpdateList()
        {
            listBox1.Items.Clear();
            labelAmount.Text = $"Количество: {Student.students.Count}";

            foreach (Student student in Student.students)
            {
                listBox1.Items.Add(student.Info());
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            do
            {

                addingForm = new Form2();
                addingForm.ShowDialog();

                if (addingForm.textBoxName.Text != string.Empty)
                {
                    string errors = Student.CheckName(addingForm.textBoxName.Text);
                    if (errors == string.Empty)
                    {
                        new Student(addingForm.textBoxName.Text, Convert.ToInt16(addingForm.numericUpDownAge.Value));
                    }

                    else
                    {
                        MessageBox.Show($"Не удалось добавить студента\n{errors}");
                    }
                }

                UpdateList();

            } while (!addingForm.stop);
        }

        private void FindOldestAndYoungest_Click(object sender, EventArgs e)
        {
            if (Student.students.Count > 0)
            {
                Student oldest = Student.students[0];
                Student youngest = Student.students[0];

                foreach (Student std in Student.students)
                {
                    if (std.Age > oldest.Age)
                    {
                        oldest = std;
                    }

                    else if (std.Age < youngest.Age)
                    {
                        youngest = std;
                    }
                }

                MessageBox.Show($"Самый младший: {youngest.Info()}\nСамый старший: {oldest.Info()}");
            }

            else
            {
                MessageBox.Show("Список пуст");
            }
        }

        private void CountAverageAge_Click(object sender, EventArgs e)
        {
            if (Student.students.Count > 0)
            {
                int sum = 0;

                foreach (Student std in Student.students)
                {
                    sum += std.Age;
                }

                MessageBox.Show($"Средний возраст = {sum / Student.students.Count}");
            }

            else
            {
                MessageBox.Show("Список пуст");
            }
        }

        private void SortByAlphabet_Click(object sender, EventArgs e)
        {
            Student.students.Sort();
            UpdateList();
        }

        private void FindButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Student.FindByName(textBoxNameToFind.Text));
        }
    }
}
