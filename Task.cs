//Factorial - by recursion

//using System;
//namespace factorial
//{
//    class Program
//    {
//        static int Factorial(int n)
//        {
//            if (n == 0) return 1;
//            else return n * Factorial(n - 1);
//        }
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a Number:");
//            int num = int.Parse(Console.ReadLine());
//            int result = Factorial(num);
//            Console.WriteLine($"{num}! = {result}");
//        }
//    }
//}

//2) Factorial - by For Loop
//using System;
//namespace factorial
//{
//    class program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a Number");
//            int num = int.Parse(Console.ReadLine());
//            int fact = 1;
//            for (int i = 1; i <= num; i++)
//            {
//                fact = fact * i;
//            }
//            Console.WriteLine($"{num}! =  {fact}");
//        }
//    }
//}

//3) Factorial - by While Loop
//using System;
//namespace factorial
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a number");
//            int num = int.Parse(Console.ReadLine());
//            int fact = 1;
//            int i = 1;

//            while (i <= num)
//            {
//                fact = fact * i;
//                i++;
//            }
//            Console.WriteLine($"{num}! {fact}");
//        }
//    }
//}

//4) Patterns - Triangle (equilateral)
//using System;
//namespace pattern
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a Number");
//            int num = int.Parse(Console.ReadLine());
//            for (int i = 1; i <= num; i++)
//            {
//                for (int j = 1; j <= num - i; j++)
//                {
//                    Console.Write(" ");
//                }

//                for (int k = 1; k <= 2 * i - 1; k++)
//                {
//                    Console.Write("*");
//                }
//                Console.WriteLine();
//            }
//        }
//    }
//}


//5) Patterns - 2 Pyramids
//using System;
//namespace patterns
//{
//    class program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Enter a number");
//            int num = int.Parse(Console.ReadLine());
//            for (int i = 1; i <= num; i++)
//            {
//                for (int j = 1; j <= num - i; j++)
//                {
//                    Console.Write(" ");
//                }
//                for (int k = 1; k <= 2 * i - 1; k++)
//                {
//                    Console.Write("*");
//                }
//                Console.WriteLine();
//            }
//            for (int i = num - 1; i >= 1; i--)
//            {
//                for (int j = 1; j <= num - i; j++)
//                {
//                    Console.Write(" ");

//                }
//                for (int k = 1; k <= 2 * i - 1; k++)
//                {
//                    Console.Write("*");
//                }
//                Console.WriteLine();

//            }
//            Console.WriteLine();
//        }
//    }
//}

//6) Power from 1 till 10 of N number

//using System;
//namespace power
//{
//    class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("ENTER A NUMBER");
//            int num = int.Parse(Console.ReadLine());

//            for (int i = 1; i <= 10; i++)
//            {
//                int power = (int)Math.Pow(num, i);
//                Console.WriteLine($"{num} ^ {i} = {power}");
//            }
//        }
//    }
//}

//7) Add very large numbers (same length) - using Strings and Char arrays
//NumberA = 12349872892389423897234789234987234892348972348972389742
//NumberB = 12349872892389423897234789234987234892348972348972389742

//using System;
//namespace add
//{
//    class program
//    {
//        static void Main(string[] args)
//        {
//            string num1 = "12349872892389423897234789234987234892348972348972389742";
//            string num2 = "12349872892389423897234789234987234892348972348972389742";

//            int carry = 0;
//            string result = " ";

//            for (int i = num1.Length - 1; i >= 0; i--)
//            {
//                int digitA = num1[i] - '0';
//                int digitB = num2[i] - '0';

//                int sum = digitA + digitB + carry;
//                result = (sum % 10) + result;
//                carry = sum / 10;
//            }
//            if (carry > 0)
//            {
//                result = result + carry;
//            }
//            Console.WriteLine(result);
//        }
//    }
//}

//8) Add very large numbers (different length)
//NumberA = 12349872892389423897234789234987234892348972348972389742
//NumberB = 88900878766309097877089089989

//using System;
//namespace add
//{
//    class program
//    {
//        static void Main(string[] args)
//        {
//            string num1 = "12349872892389423897234789234987234892348972348972389742";
//            string num2 = "88900878766309097877089089989";

//            if (num2.Length > num1.Length)
//            {
//                string t = num1; num1 = num2; num2 = t;
//            }

//            int i = num1.Length - 1, j = num2.Length - 1, carry = 0;
//            string result = "";

//            while (i >= 0 || j >= 0 || carry > 0)
//            {
//                int a = (i >= 0) ? num1[i--] - '0' : 0;
//                int b = (j >= 0) ? num2[j--] - '0' : 0;
//                int sum = a + b + carry;
//                result = (sum % 10) + result;
//                carry = sum / 10;
//            }
//            if (carry > 0)
//            {
//                result = result + carry;
//            }
//            Console.WriteLine(result);
//        }
//    }
//}

//9) Subtract very large numbers (B - A)
//NumberA = 12349872892389423897234789234987234892348972348972389742
//NumberB = 1234987289238942389723478923498723489234897

//using System;

//class Program
//{
//    static void Main()
//    {
//        string A = "12349872892389423897234789234987234892348972348972389742";
//        string B = "1234987289238942389723478923498723489234897";

//        if (B.Length > A.Length || (B.Length == A.Length && string.Compare(B, A) > 0))
//        {
//            string t = A; A = B; B = t;
//            Console.Write("-");
//        }

//        int i = A.Length - 1, j = B.Length - 1, borrow = 0;
//        string result = "";

//        while (i >= 0)
//        {
//            int x = A[i--] - '0' - borrow;
//            int y = (j >= 0) ? B[j--] - '0' : 0;
//            if (x < y) { x += 10; borrow = 1; } else borrow = 0;
//            result = (x - y) + result;
//        }

//        Console.WriteLine(result.TrimStart('0'));
//    }
//}

//10) Implement Concepts of OOP - Real time example of Mobile Phones

using oop;
using System;

namespace oop
{
    class mobilePhone
    {
        private string brand;
        private string model;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }
        public string Model
        {
            get { return model; }
            set { model = value; }
        }
        public mobilePhone(string brand, string model)
        {
            this.brand = brand;
            this.model = model;
        }

        public virtual void Features()
        {
            Console.WriteLine($"{brand} {model} has basic calling and sms features.");
        }
    }
    class SmartPhone : mobilePhone
    {
        public SmartPhone(string brand, string model) : base(brand, model) { }

        public override void Features()
        {
            Console.WriteLine($"{Brand}{Model} has Internet,camera,Apps,and TouchScreen");
        }


    }
    class BasicPhone : mobilePhone
    {
        public BasicPhone(string brand, string model) : base(brand, model) { }

        public override void Features()
        {
            Console.WriteLine($"{Brand}{Model} has only calling and SMS features");
        }
    }
}

class program
{
    static void Main(string[] args)
    {
        mobilePhone phone1 = new SmartPhone("Samsung", "A35");
        mobilePhone phone2 = new BasicPhone("Nokia", "3310");

        phone1.Features();
        phone2.Features();
    }
}

