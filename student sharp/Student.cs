using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace student_sharp
{
	class WrongInitialization : Exception
	{
		public WrongInitialization(string message) : base(message) { }
	}

	internal class Student
	{
		private string _name;
		private string _surname;
		private string _family_name;
		private int _age = 0;

		public static void SystemPause()
        {
            Console.WriteLine("Press any key to continue..");
            Console.ReadKey();
        }
		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				if (_name != null)
				{
                    if (_name.ToUpper() == value.ToUpper())
                    {
                        throw new WrongInitialization("Name already the same.");
                    }
                    else if (value == string.Empty)
                    {
                        throw new WrongInitialization("Empty string!");
                    }
                }
				_name = value;
			}
		}
		public string Surname
		{
			get
			{
				return _surname;
			}
			set
			{
				if (_surname != null) {
                    if (_surname.ToUpper() == value.ToUpper())
                    {
                        throw new WrongInitialization("Surname already the same.");
                    }
                    else if (value == string.Empty)
                    {
                        throw new WrongInitialization("Empty string!");
                    }
                }
				
				_surname = value;
			}
		}

		public string Family_Name
		{
			get
			{
				return _family_name;
			}
			set
			{
				if (_family_name != null) {
                    if (_family_name.ToUpper() == value.ToUpper() && _family_name != null)
                    {
                        throw new WrongInitialization("Family name already the same.");
                    }
                    else if (value == string.Empty && _family_name != null)
                    {
                        throw new WrongInitialization("Empty string!");
                    }
                }
				_family_name = value;
			}
		}


		public int age
		{
			get {
				return _age;
			}
			set
			{
				if (value < 6 && _age != 0 || value > 24 && _age != 0)
				{
					throw new WrongInitialization("Age out of Range of the usual student");
				}
				_age = value;
			}
		}

		public int[][] grade_array { get; private set; } = new int[3][];

		public Guid Id { get; set; } = Guid.NewGuid();

		public Student(string name, string surname, string family_name, int age, int programming_grade_ammount, int administration_grade_ammount, int design_grade_ammount, Guid id)
		{
			Name = name;
			Surname = surname;
			Family_Name = family_name;
			this.age = age;
			Id = id;
			grade_array[0] = new int[programming_grade_ammount];
			grade_array[1] = new int[administration_grade_ammount];
			grade_array[2] = new int[design_grade_ammount];
		}

		public Student() : this("Empty", "Empty", "Empty", 1, 12, 10, 8, new Guid("00000000000000000000000000000000")) { }


		public int Average_Grade(int grade_select)
		{
			int sum = 0;
			foreach (int grade in grade_array[grade_select])
			{
				sum += grade;
			}
			return sum / grade_array[grade_select].Length;
		}

		public void Add_Grade(int grade, int grade_select)
		{
			bool full = true;
			foreach (int g in grade_array[grade_select])
			{
				if (g == 0)
				{
					full = false;
				}
			}

			if (full)
			{
				int[] temp = new int[grade_array[grade_select].Length];
				for (int i = 0; i < temp.Length; i++)
				{
					temp[i] = grade_array[grade_select][i];
				}
				grade_array[grade_select] = new int[temp.Length * 2];
				for (int i = 0; i < temp.Length; i++)
				{
					grade_array[grade_select][i] = temp[i];
				}
			}
			int index = 0;

			for (int i = 0; i < grade_array[grade_select].Length; i++)
			{
				if (grade_array[grade_select][i] == 0)
				{
					index = i;
					break;
				}
			}
			grade_array[grade_select][index] = grade;
		}

		public void Add_Grades(int grade_select, int[] grades)
		{
			int count = 0;
			for (int i = 0; i < grade_array[grade_select].Length; i++)
			{
				if (grade_array[grade_select][i] != 0)
				{
					count++;
				}
				else
				{
					break;
				}
			}
			if (count + grades.Length > grade_array[grade_select].Length)
			{
				int[] temp = new int[grade_array[grade_select].Length];
				for (int i = 0; i < temp.Length; i++)
				{
					temp[i] = grade_array[grade_select][i];
				}
				grade_array[grade_select] = new int[temp.Length * 2];
				for (int i = 0; i < temp.Length; i++)
				{
					grade_array[grade_select][i] = temp[i];
				}
			}

			int index = 0;
			for (int i = 0; i < grade_array[grade_select].Length; i++)
			{
				if (grade_array[grade_select][i] == 0)
				{
					index = i;
					break;
				}
			}
			for (int i = 0; i < grades.Length; i++)
			{
				grade_array[grade_select][i + index] = grades[i];
			}
		}

		public void Print()
		{
			Console.WriteLine("---------Student Info---------\n{0}------------------------------\n", ToString());
		}
		public override string ToString()
		{
			string result =string.Empty;
			result += $"Full name: {Name} {Surname} {Family_Name}\n";
			result += $"ID: {Id}\n";
			result += $"Age: {age}\n";
			result += "Grades: \nProgramming: { ";
			for (int i = 0; i < grade_array[0].Length; i++)
			{
				result += $"{grade_array[0][i]} ";
			}
			result += "}\nAdministration: {";
			for (int i = 0; i < grade_array[1].Length; i++)
			{
				result += $"{grade_array[1][i]} ";
			}
			result += "}\nDesign: {";
			for (int i = 0; i < grade_array[2].Length; i++)
			{
				result += $"{grade_array[2][i]} ";
			}
			result += "}\n";
			return result;
		}

		public static bool operator ==(Student a, Student b)
		{
			if (a.Name == b.Name)
			{
				if (a.Surname == b.Surname)
				{
					if (a.Family_Name == b.Family_Name)
					{
						if (a.age == b.age)
						{
							if (a.Id == b.Id)
							{

								for (int j = 0; j < a.grade_array.Length; j++)
								{
									bool same = true;
									if (a.grade_array[j].Length == b.grade_array[j].Length)
									{
										for (int i = 0; i < a.grade_array[j].Length; i++)
										{
											if (a.grade_array[j][i] != b.grade_array[j][i])
											{
												same = false;
												break;
											}
										}
										if (!same)
										{
											return false;
										}
									}
									else
									{
										return false;
									}
								}
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		public int[] this[int i]
		{
            get
            {
                if (i < 0 || i > 3)
                {
                    throw new ArgumentOutOfRangeException("Out of Range");
                }
                return grade_array[i];
            }
			set
			{
				if(value.Length != 0)
				{
                    grade_array[i] = value;
                }
				else
				{
					throw new WrongInitialization("No size");
				}
			}
        }

		public static bool operator !=(Student a, Student b)
		{
			if (a.Name == b.Name)
			{
				if (a.Surname == b.Surname)
				{
					if (a.Family_Name == b.Family_Name)
					{
						if (a.age == b.age)
						{
							if (a.Id == b.Id)
							{

								for (int j = 0; j < a.grade_array.Length; j++)
								{
									bool same = true;
									if (a.grade_array[j].Length == b.grade_array[j].Length)
									{
										for (int i = 0; i < a.grade_array[j].Length; i++)
										{
											if (a.grade_array[j][i] != b.grade_array[j][i])
											{
												same = false;
												break;
											}
										}
										if (!same)
										{
											return true;
										}
									}
									else
									{
										return true;
									}
								}
								return false;
							}
						}
					}
				}
			}
			return true;
		}
		public void print_grades(int grade_theme)
		{
			for (int i = 0; i < grade_array[grade_theme].Length; i++) {
				Console.Write($"{grade_array[grade_theme][i]} ");
			}
			Console.WriteLine();
		}
	}

}
