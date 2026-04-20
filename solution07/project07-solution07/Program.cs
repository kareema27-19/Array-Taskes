namespace project07_solution07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[5];
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine("enter any numbers");
                numbers[i] = Convert.ToInt32(Console.ReadLine());

            }
            Console.WriteLine("==================");
            foreach (int i in numbers)
            {
                Console.WriteLine(i);
            }


            اكتب برنامج يعمل Array5 ارقام ويطبعهم باستخدام for فيها

            int[] numbers = new int[5];

            for (int x = 0; x < numbers.Length; x++)
                {
                    Console.WriteLine("enter any numbers");
                    numbers[x] = Convert.ToInt32(Console.ReadLine());

                }


            اكتب برنامج يعمل Array5 ارقام ويطبعهم باستخدام for فيها


            int[] numbers = new int[5];

            for (int x = 0; x < numbers.Length; x++)
                {
                    Console.WriteLine("enter any numbers");
                    numbers[x] = Convert.ToInt32(Console.ReadLine());

                }
            Console.WriteLine("===========");
            foreach (int x in numbers)
            {
                Console.WriteLine(x);
            }


            اكتب برنامج يطلب من المستخدم ادخال 5 ارقام ويخزنهم في Array ثم يطبعهم


            int[] numbers = new int[5];


            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write($"Enter number {i + 1}: ");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("----- Numbers you entered -----");


            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine(numbers[i]);
            }

            اكتب برنامج يطلب المستخدم ادخال 5ارقام ثم يحسب مجموعهم

            int sum = 0;
            for (int i = 1; i <= 5; i++)
            {

                Console.WriteLine($"enter your numbers{i}");
                int num = Convert.ToInt32(Console.ReadLine());
                sum += num;
            }
            Console.WriteLine("the sum is" + sum);

            اكتب برنامج يطلب من المستخدم ادخال 5 ارقام ثم يطبع اكبرهم


            int max;


            Console.WriteLine("enter number 1");
            max = Convert.ToInt32(Console.ReadLine());
            for (int i = 2; i <= 5; i++)
            {
                Console.WriteLine("$enter number{i}");
                int num = Convert.ToInt32(Console.ReadLine());
                if (num > max)
                {
                    max = num;
                }

            }
            Console.WriteLine("the largest number is" + max);



            اكتب برنامج يطلب من المستخدم ادخال 5 ارقام ثم يطبع اصغرهم

            int min;
            Console.WriteLine("enter number 1");
            min = Convert.ToInt32(Console.ReadLine());
            for (int i = 2; i <= 5; i++)
            {

                Console.WriteLine("$enter number{i}");
                int num = Convert.ToInt32(Console.ReadLine());
                if (num < min)
                {

                    min = num;
                }
            }
            Console.WriteLine("the smallest number is" + min);



            اكتب برنامج يطلب من المستخدم ادخال 10 ارقام ثم يطبع الارقام الزوجيه فقط


            int num;
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine("enter number{i}");
                num = Convert.ToInt32(Console.ReadLine());

                if (num % 2 == 0)
                {
                    Console.WriteLine("the number is even");
                }
            }

            اكتب برنامج يطلب من المستحدم ادخال 5 ارقام ثم يحسب متوسطهم



            int sum = 0;

            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"Enter number {i}: ");
                int num = Convert.ToInt32(Console.ReadLine());
                sum += num;
            }

            double average = sum / 5.0;

            Console.WriteLine("The average is: " + average);



            اكتب برنامج يعمل فيهاArray فيها 5 ارقام ثم يعكس ترتيبها


            int[] numbers = new int[5];
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.WriteLine($"enter number {i + 1}");
                numbers[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("oiginal array");
            foreach (int num in numbers)
            {
                Console.Write(num + "");
            }
            Array.Reverse(numbers);
            Console.WriteLine("\nReversed array");
            foreach (int num in numbers)
            {
                Console.Write(num + "");



                اكتب برنامج يبحث عن رقم داخل Arrayلو الرقم موجود يطبع



            int[] numbers = { 10, 20, 30, 40, 50 };

            Console.Write("Enter number to search: ");
            int search = Convert.ToInt32(Console.ReadLine());

            bool found = false;

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == search)
                {
                    found = true;
                    break;
                }
            }

            if (found)
            {
                Console.WriteLine("the number is in the array");
            }
            else
            {
                Console.WriteLine("Number not found");
            }
        }


    }
    
    }
