namespace ConsoleApp27
{
    class Student
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime Birthday { get; set; }
        public List<int> Marks { get; set; }

        public Student(string name, string surname, DateTime birthday)
        {
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Marks = new List<int>();
        }

        public void Show_students()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Surname: {Surname}");
            Console.WriteLine($"Birthday: {Birthday.ToShortDateString()}");
            Console.Write("Marks: ");
            foreach (var item in Marks)
                Console.Write(item + " ");
            Console.WriteLine();
        }
    }

    class University
    {
        List<Student> students;
        public string Name { get; set; }

        public University(string name)
        {
            Name = name;
            students = new List<Student>();
        }

        public void AddNewStudent(Student student)
        {
            students.Add(student);
        }

        public void PrintAllStudents()
        {
            foreach (Student item in students)
                item.Show_students();
        }

        public void PrintStudentsAlphabetically()
        {
            for (int i = 0; i < students.Count - 1; i++)
            {
                for (int j = i + 1; j < students.Count; j++)
                {
                    if (string.Compare(students[i].Surname, students[j].Surname) > 0 ||
                       (students[i].Surname == students[j].Surname &&
                        string.Compare(students[i].Name, students[j].Name) > 0))
                    {
                        Student temp = students[i];
                        students[i] = students[j];
                        students[j] = temp;
                    }
                }
            }

            PrintAllStudents();
        }

        public Student GetBestStudent()
        {
            Student best = null;
            double bestAvg = 0;

            foreach (Student item in students)
            {
                if (item.Marks.Count == 0)
                    continue;

                int sum = 0;
                foreach (int mark in item.Marks)
                    sum += mark;

                double avg = (double)sum / item.Marks.Count;

                if (best == null || avg > bestAvg)
                {
                    best = item;
                    bestAvg = avg;
                }
            }

            return best;
        }

        public List<Student> FindStudentsByName(string name)
        {
            List<Student> result = new List<Student>();

            foreach (Student item in students)
            {
                if (item.Name == name)
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public List<Student> FindBirthdayStudents(DateTime date)
        {
            List<Student> result = new List<Student>();

            foreach (Student item in students)
            {
                if (item.Birthday.Day == date.Day &&
                    item.Birthday.Month == date.Month)
                {
                    result.Add(item);
                }
            }

            return result;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            University uni = new University("University");

            Student s1 = new Student("Sasha", "Dubinchuk", new DateTime(2003, 10, 23));
            s1.Marks.Add(10);
            s1.Marks.Add(11);
            s1.Marks.Add(12);

            Student s2 = new Student("Oleg", "Kovalchuk", new DateTime(2002, 8, 20));
            s2.Marks.Add(9);
            s2.Marks.Add(10);
            s2.Marks.Add(11);

            Student s3 = new Student("Ivan", "Urchuk", new DateTime(2003, 5, 10));
            s3.Marks.Add(12);
            s3.Marks.Add(12);
            s3.Marks.Add(11);

            Student s4 = new Student("Sasha", "Kornichuk", new DateTime(2003, 5, 10));
            s4.Marks.Add(9);
            s4.Marks.Add(10);
            s4.Marks.Add(7);

            Student s5 = new Student("Dmytro", "Dubinchuk", new DateTime(2003, 6, 15));
            s5.Marks.Add(9);
            s5.Marks.Add(7);
            s5.Marks.Add(5);

            Student s6 = new Student("Kolia", "Koval", new DateTime(2002, 12, 20));
            s6.Marks.Add(2);
            s6.Marks.Add(4);
            s6.Marks.Add(1);

            uni.AddNewStudent(s1);
            uni.AddNewStudent(s2);
            uni.AddNewStudent(s3);
            uni.AddNewStudent(s4);
            uni.AddNewStudent(s5);
            uni.AddNewStudent(s6);

            Console.WriteLine("ALL STUDENTS");
            uni.PrintAllStudents();

            Console.WriteLine();
            Console.WriteLine("STUDENTS IN ALPHABETICAL ORDER");
            uni.PrintStudentsAlphabetically();

            Console.WriteLine();
            Console.WriteLine("BEST STUDENT");
            Student best = uni.GetBestStudent();
            best.Show_students();

            Console.WriteLine();
            Console.WriteLine("FIND STUDENTS BY NAME");
            foreach (Student item in uni.FindStudentsByName("Sasha"))
            {
                item.Show_students();
            }

            Console.WriteLine();
            Console.WriteLine("BIRTHDAY STUDENTS");
            foreach (Student item in uni.FindBirthdayStudents(
                new DateTime(2026, 5, 10)))
            {
                item.Show_students();
            }

        }
    }
}

