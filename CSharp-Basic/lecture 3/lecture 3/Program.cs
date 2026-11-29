namespace lecture_3
{
    class Student {
        public string Name;
        public int Age;
        public void print_pattern()
        {
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++");
        }
        public int sumTwoNumbers(int a, int b)
        {
            return a + b;
        }
    }
    struct employee { 
        public string Name;
        public double Salary;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //class - Struct 
            Student s1 = new Student();
            s1.Name= "mostafa";
            s1.Age = 21;
            Console.WriteLine($"Name: {s1.Name} Age: {s1.Age}");
            
            s1.print_pattern();
            int a = 10;
            int b = 20;
            int sum = s1.sumTwoNumbers(a, b);
            Console.WriteLine($"Sum of {a} and {b} is: {sum}");

            employee e1 = new employee();
            e1.Name = "ahmed";
            e1.Salary = 1000;
            Console.WriteLine($"Name: {e1.Name} Salary: {e1.Salary}");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++");

            //function void  - function return


        }
    }
}
