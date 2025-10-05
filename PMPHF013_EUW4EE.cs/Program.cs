using System;


namespace PMPHF013_EUW4EE.cs
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter 3 integers: ");
            int x = int.Parse(Console.ReadLine());
            int y = int.Parse(Console.ReadLine());
            int z = int.Parse(Console.ReadLine());

            int max = x;    //assuming x as max value
            if (Math.Abs(y) >= Math.Abs(max) || (Math.Abs(y) == Math.Abs(max) && y > max)) //checking whether absolute value of y is greater than x(max value)
            {
                max = y;// if so, now max value is y

            }
            if (Math.Abs(z) >= Math.Abs(max) || (Math.Abs(z) == Math.Abs(max) && z > max)) //checking whether absolute value of z is greater than max value
            {
                max  = z;// if so , max value will change to z
            }

            Console.WriteLine(max);
            
        }
    }
}
