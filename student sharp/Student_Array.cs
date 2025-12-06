using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace student_sharp
{
	internal class Student_Array
	{
		Student[] students;
		private Student no = new();
		public Student_Array()
		{
			students = new Student[10];
			for (int i = 0; i < 10; i++)
			{
				students[i] = new Student();
			}
		}

		public bool CreateStudent()
		{
			Console.Clear();
			bool full = true;
			if (students[9] == no)
			{
				full = false;
			}

			if (!full)
			{
				bool created = false;
				Student temp = new Student();
				while (!created)
				{
					try
					{
						Console.Clear();
						Console.WriteLine("Enter the name of the student: ");
						string name = Console.ReadLine();
                        temp.Name = name;
                        Console.WriteLine("Enter the surname of the student: ");
						string surname = Console.ReadLine();
                        temp.Surname = surname;
                        Console.WriteLine("Enter the family name of the student: ");
						string family_name = Console.ReadLine();
						temp.Family_Name = family_name;
						Console.WriteLine("Enter the age of the student: ");
						int age = Convert.ToInt32(Console.ReadLine());
						temp.age = age;
						Console.WriteLine("Enter the max ammount of grades the student will have for programming: ");
						int program_grades = Convert.ToInt32(Console.ReadLine());
						temp[0] = new int[program_grades];
						Console.WriteLine("Enter the max ammount of grades the student will have for administration: ");
						int admin_grades = Convert.ToInt32(Console.ReadLine());
						temp[1] = new int[admin_grades];
						Console.WriteLine("Enter the max ammount of grades the student will have for design: ");
						int des_grades = Convert.ToInt32(Console.ReadLine());
                        temp[2] = new int[des_grades];
						temp.Id = Guid.NewGuid();
                        created = true;
					}
					catch (WrongInitialization ex)
					{
						Console.Clear();
						Console.WriteLine(ex.Message);
                        temp = new Student();
                        Student.SystemPause();
					}
				}
				for (int i = 0; i < students.Length; i++)
				{
					if (students[i] == no)
					{
						students[i] = temp;
						return true;
					}
				}
				return false;
			
			}
			else
			{
				Console.WriteLine("Array is full!");
				return false;
			}
		}

		public void RemoveStudent()
		{
			if (students[9] != no)
			{
				students[9] = new Student();
				return;
			}
			for (int i = 0; i < students.Length; i++) { 
				if (i + 1 != students.Length)
				{
					if (students[i+1] == no)
					{
						students[i] = new Student();
					}
				}
			}
		}

		public override string ToString()
		{
			string result = string.Empty;
			for (int i = 0; i < students.Length; i++)
			{
				
				if (students[i] != no)
				{
					result += $"{i+1}.\n{students[i].ToString()}";
				}
				
			}
			return result; 
		}

		public Student this[int i]
		{
			get
			{
				if (i < 0 || i > 10)
				{
					throw new ArgumentOutOfRangeException("Out of Range");
				}
				return students[i];
			}
		}
	}
}
