using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace karamov_pr31
{
    public class Student : IComparable<Student>
    {

        public static List<Student> students = new List<Student>();

        private string name;
        private int age;

        public int Age
        {
            get { return age; }
            set { age = value; }
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;

            students.Add(this);
        }

        public string Info()
        {
            return $"Имя: {name} Возраст: {age}";
        }

        public static string FindByName(string name)
        {
            if (name != string.Empty && students.Count > 0)
            {

                foreach (Student std in students)
                {

                    if (std.name == name)
                    {
                        return $"Возраст найденного студента: {std.age}";
                    }

                }

                return $"Студент по имени {name} не найден";

            }

            {

                return "Нельзя найти студента";
            }

        }

        public static string CheckName(string name)
        {

            string errors = "";

            if (name.Length > 50 || name.Length < 3)
            {
                errors += "Имя должно быть длинной от 3 символов до 50\n";
            }

            if (char.IsLower(name[0]))
            {
                errors += "Первая буква имени должна быть заглавной\n";
            }

            foreach (char c in name)
            {
                if (!char.IsLetter(c))
                {
                    errors += "Имя должно состоять только из букв\n";
                    break;
                }
            }

            for (int i = 1; i < name.Length; i++)
            {
                if (char.IsUpper(name[i]))
                {
                    errors += "Только первая буква должна быть заглавной\n";
                    break;
                }
            }

            return errors;

        }

        public int CompareTo(Student std)
        {
            return this.name.CompareTo(std.name);
        }
    }
}
