namespace Session01
{
	
    internal class Program
    {
        static void Main(string[] args)
        {
			#region Function Parameters Passing By Value

			#region Value Type 
			//int a = 10, b = 20;
			//Console.WriteLine($"A = {a}");
			//Console.WriteLine($"B = {b}");
			//Swap(a, b); //passing by value copy value 
			//Console.WriteLine("After swap ");
			//Console.WriteLine($"A = {a}");
			//Console.WriteLine($"B = {b}");

			#endregion

			#region Reference Type
			//int[] numbers = { 1, 2, 3 };
			//Console.WriteLine($"Numer[0] = {numbers[0]}");//1
			//int result= SumArray(numbers);//passing by value [copy from address]
			//Console.WriteLine($"Numer[0] = {numbers[0]}");

			//Console.WriteLine($"Sum of array is {result}");

			#endregion

			#endregion

			#region Function Parameters Passing By Ref

			#region Value Type 
			//int a = 10, b = 20;
			//Console.WriteLine($"A = {a}");
			//Console.WriteLine($"B = {b}");
			//Swap(ref a,ref  b);//passing by ref [Location]
			//Console.WriteLine("After swap ");
			//Console.WriteLine($"A = {a}");
			//Console.WriteLine($"B = {b}");


			#endregion

			#region Reference Type
			//int[] numbers= { 1, 2, 3 };
			//Console.WriteLine($"Numer[0] {numbers[0]}");
			//int result = SumArray(ref numbers);//passing by ref [Location]
			//Console.WriteLine("After swap");
			//Console.WriteLine($"Numer[0] {numbers[0]}");


			#endregion

			#endregion

			#region Function Parameters [Reference Type] Example 02 

			#region Passing By Value 
			//int[] numbers= {1,2, 3 };
			//Console.WriteLine($"Numer[0] = {numbers[0]}");

			//int result = SumarrayV02(ref numbers); //passing by ref (Location)
			//Console.WriteLine($"Numer[0] = {numbers[0]}");

			#endregion

			#region Passing By Ref 


			#endregion

			#endregion

			#region Function Parameters [Passing By out]

			//int[] numbers = { 2, 6, 8, 4, 3, 9 };
			//int max=0, min=0;
			//GetMaxMin(numbers, ref max, ref min);
			//Console.WriteLine($"Max is {max}");
			//Console.WriteLine($"Min is {min}");

			#endregion

			#region Function Parameters Optional & Named Parameters

			//PrintMessage("Hello World");
			//Console.WriteLine("======================================");
			//PrintMessage("Hello World", 3);
			//Console.WriteLine("======================================");

			//PrintMessage("Hello World", 2, true);
			//Console.WriteLine("======================================");

			//PrintMessage(isUpper: true, message: "hi");


			#endregion

			#region Function Parameters [Params]
			//int[] numbers = { 10, 20, 30 };
			//int result = SumArrayV03(new int[] {10,20});
			//int first =10 , secound =20, third = 30;
			//int result= SumArrayV03(first, secound, third);
			//Console.WriteLine(result);

			#endregion

			#region Class 

			#region Declaring a variable from class
			//Student student = new Student();

			//student._name = "mariam";
			//student.Age = 25;
			//student.Introduce();

			#endregion

			#region Reference Type Behavior

			//Student std01= new Student("mariam", 25);
			//Student std02 = std01; //std02 is refrence to same object of std01
			//Console.WriteLine(std01._name);
			//Console.WriteLine(std02._name);
			//std02._name = "Ahmed";
			//Console.WriteLine(std01._name);
			//Console.WriteLine(std02._name);


			#endregion

			Student student= new Student();
			Console.WriteLine(student);

			#endregion

			#region Struct 

			#region Declaring a variable from struct



			#endregion

			#region Value Type Behavior 



			#endregion

			#endregion

			#region Class Library 



			#endregion

			#region Access Modifiers 



			#endregion
		}

		#region HelperMethod
		//passing value type by REference
		static void Swap(ref int x,ref int y)
		{
			int temp = x;
			x = y;
			y = temp;
		}
		//passing refrence type by value

		static int SumArray(ref int[] arr)
		{
			int sum = 0;
			arr[0] = 100;
			foreach (var item in arr)
				sum += item;
			return sum;
		}

		//passing by value
		static int SumarrayV02(ref int[] arr)
		{
			int sum = 0;
			arr = new int[] { 100, 200, 300 };
			foreach (var item in arr)
				sum += item;
			return sum;
		}

		static void GetMaxMin(int[] arr, ref int max, ref int min)
		{
			max = arr[0];
			min = arr[0];
			foreach (var item in arr)
			{
				if (item > max)
					max = item;
				if(item< min)
					min = item;
			}
		}

		static void PrintMessage (string message , int times = 1 , bool isUpper = false)
		{
			for(int i =0; i< times; i++)
			{
				if(isUpper)
					Console.WriteLine(message.ToUpper());
				else
					Console.WriteLine(message);
			}
		}

		static int SumArrayV03(string lable,params int[] numbers)
		{
			int sum = 0;
			foreach (var item in numbers)
				sum += item;
			return sum;
		}
			#endregion
		}
}
