using System.Threading.Channels;

namespace student_sharp
{
    internal class Program
    {

        
        static void Main(string[] args)
        {
            
            Student_Array students = new Student_Array();

            bool running = true;

            while (running) {
                Console.Clear();
                Console.WriteLine(@"1. Create Student
2. Delete Last Student
3. Work with Student
4. Print out Students
5. Exit");
                int selection = Convert.ToInt32(Console.ReadLine());
                if (selection == 1)
                {
                    Console.Clear();
                    bool created = students.CreateStudent();
                    if (created) Console.WriteLine("Student Created.");
                    Student.SystemPause();
                }
                else if (selection == 2)
                {
                    Console.Clear();
                    students.RemoveStudent();
                    Console.WriteLine("Student Deleted.");
                    Student.SystemPause();
                }
                else if (selection == 3)
                {
                    Console.Clear();
                    Console.WriteLine(students);
                    bool correct = false;
                    int select = 0;

                    while (!correct)
                    {
                        try
                        {
                            Console.WriteLine("Enter the number of the student you wish to work with: ");
                            select = Convert.ToInt32(Console.ReadLine());
                            if (select < 1 || select > 10)
                            {
                                throw new IndexOutOfRangeException("Out of range Selection!");
                            }
                            correct = true;
                        }
                        catch (IndexOutOfRangeException oore)
                        {
                            Console.WriteLine(oore.Message);
                        }
                    }
                    select--;
                    bool student_work = true;
                    while (student_work)
                    {
                        Console.Clear();
                        Console.WriteLine(@"1. Add Grades
2. Change Name
3. Change Surname
4. Change Family name
5. Change Age
6. Change Grade
7. Remove Grade
8. Print Student Info
9. Exit");
                        int sel = Convert.ToInt32(Console.ReadLine());
                        if (sel == 1)
                        {
                            Console.Clear();
                            Console.WriteLine("Grade theme:\n1.Programming\n2.Administration\n3.Design ");
                            int grade_theme = Convert.ToInt32(Console.ReadLine());
                            grade_theme--;
                            Console.Clear();
                            students[select].print_grades(grade_theme);
                            Console.WriteLine();
                            Console.WriteLine("One grade or three grades?");
                            int grade_ammount = Convert.ToInt32(Console.ReadLine());
                            if (grade_ammount == 1)
                            {
                                Console.Clear();
                                Console.WriteLine("Enter the new grade: ");
                                int grade = Convert.ToInt32(Console.ReadLine());
                                students[select].Add_Grade(grade, grade_theme);
                            }
                            else if (grade_ammount == 3)
                            {
                                Console.Clear();
                                int[] new_Grades = new int[grade_ammount];
                                for (int i = 0; i < new_Grades.Length; i++)
                                {
                                    Console.WriteLine("Enter grade number {0} :", i + 1);
                                    new_Grades[i] = Convert.ToInt32(Console.ReadLine());
                                }
                                students[select].Add_Grades(grade_theme, new_Grades);
                            }
                            Student.SystemPause();
                        }
                        else if (sel == 2)
                        {
                            bool changed = false;
                            while (!changed)
                            {
                                try
                                {
                                    Console.Clear();
                                    Console.WriteLine("Original Name: {0}", students[select].Name);
                                    Console.WriteLine("Enter new name: ");
                                    string name = Console.ReadLine();
                                    students[select].Name = name;
                                    changed = true;
                                }
                                catch (WrongInitialization ex)
                                {
                                    Console.Clear();
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            Console.WriteLine("Changed name :D");
                            Student.SystemPause();
                        }
                        else if (sel == 3)
                        {
                            bool changed = false;
                            while (!changed)
                            {
                                try
                                {
                                    Console.Clear();
                                    Console.WriteLine("Original Surname: {0}", students[select].Surname);
                                    Console.WriteLine("Enter new surname: ");
                                    string surname = Console.ReadLine();
                                    students[select].Surname = surname;
                                    changed = true;
                                }
                                catch (WrongInitialization ex)
                                {
                                    Console.Clear();
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            Console.WriteLine("Changed surname :D");
                            Student.SystemPause();
                        }

                        else if (sel == 4)
                        {
                            bool changed = false;
                            while (!changed)
                            {
                                try
                                {
                                    Console.Clear();
                                    Console.WriteLine("Original Family name: {0}", students[select].Family_Name);
                                    Console.WriteLine("Enter new surname: ");
                                    string fam_name = Console.ReadLine();
                                    students[select].Family_Name = fam_name;
                                    changed = true;
                                }
                                catch (WrongInitialization ex)
                                {
                                    Console.Clear();
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            Console.WriteLine("Changed family name :D");
                            Student.SystemPause();
                        }

                        else if (sel == 5)
                        {
                            bool changed = false;
                            while (!changed)
                            {
                                try
                                {
                                    Console.Clear();
                                    Console.WriteLine("Original Family name: {0}", students[select].age);
                                    Console.WriteLine("Enter new age: ");
                                    int age = Convert.ToInt32(Console.ReadLine());
                                    students[select].age = age;
                                    changed = true;
                                }
                                catch (WrongInitialization ex)
                                {
                                    Console.Clear();
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            Console.WriteLine("Changed age :D");
                            Student.SystemPause();
                        }
                        else if (sel == 6)
                        {
                            Console.Clear();
                            Console.WriteLine("Grade theme:\n1.Programming\n2.Administration\n3.Design ");
                            int grade_theme = Convert.ToInt32(Console.ReadLine());
                            grade_theme--;
                            Console.Clear();
                            students[select].print_grades(grade_theme);
                            for (int i = 0; i < students[select][grade_theme].Length; i++)
                            {
                                Console.Write($"{i + 1} ");
                            }
                            Console.WriteLine();
                            Console.WriteLine("Enter the number of the grade you wish to change: ");
                            int index = Convert.ToInt32(Console.ReadLine());
                            index--;
                            Console.WriteLine("Enter the new Grade");
                            int grade = Convert.ToInt32(Console.ReadLine());
                            students[select][grade_theme][index] = grade;
                            Student.SystemPause();
                        }
                        else if (sel == 7)
                        {
                            Console.Clear();
                            Console.WriteLine("Grade theme:\n1.Programming\n2.Administration\n3.Design ");
                            int grade_theme = Convert.ToInt32(Console.ReadLine());
                            grade_theme--;
                            Console.Clear();
                            students[select].print_grades(grade_theme);
                            Console.WriteLine();
                            for (int i = 0; i < students[select][grade_theme].Length; i++)
                            {
                                if (i + 1 != students[select][grade_theme].Length)
                                {
                                    if (students[select][grade_theme][i + 1] == 0)
                                    {
                                        students[select][grade_theme][i] = 0;
                                        break;
                                    }
                                }
                            }
                            Console.WriteLine("Last added grade removed :D");
                            Student.SystemPause();
                        }
                        else if (sel == 8)
                        {
                            Console.Clear();
                            students[select].Print();
                            Student.SystemPause();
                        }
                        else if (sel == 9)
                        {
                            Console.Clear();
                            Console.WriteLine("Returning to Student array Menu...");
                            student_work = false;
                            Student.SystemPause();
                        }
                        else
                        {
                            Console.Clear();
                            Console.WriteLine("Incorrect Value");
                            Student.SystemPause();
                        }
                    }

                }
                else if (selection == 4)
                {
                    Console.Clear();
                    Console.WriteLine(students);
                    Student.SystemPause();
                }
                else if (selection == 5) {
                    Console.Clear();
                    Console.WriteLine("Thanks for using the program!");
                    running = false;
                    Student.SystemPause();
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Incorrect selection.");
                    Student.SystemPause();
                }
            }

        }
    }
}
