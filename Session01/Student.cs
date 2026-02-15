using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session01
{
	internal class Student
	{
		public string? _name; // field by default private

		public int Age { get; set; } // property by default private


		public Student(string name , int age)
		{
			_name = name;
			Age = age;

		}
		public Student(int age) : this("unknown",age)
		{
			//_name = "Unknown";
			//Age = age;

		}
		public Student() : this("unknown", 20)
		{ 
			//_name = "Unknown";
			//Age = 20;


		}
		//method
		public void Introduce()
		{
			Console.WriteLine($"Hello {_name}, Age  { Age}");
		}
		public int GetBirthYear()
		{
			return DateTime.Now.Year - Age;
		}
		public override string ToString()
		{
			return $"Name = {_name}, Age = {Age}";
		}
	}
}
