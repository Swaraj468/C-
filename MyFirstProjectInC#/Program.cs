using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstProjectInC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int age = 23;
            //Console.WriteLine(age);
            //long bigNumber = 9000000L;
            //Console.WriteLine("Hello, World!");
            //String x = Console.ReadLine();
            //Console.WriteLine(x);
            //Console.WriteLine(int.MaxValue);
            //Console.WriteLine(int.MinValue);
            //Console.WriteLine(long.MaxValue);
            //Console.WriteLine(long.MinValue);
            //double num = -55.3;
            //Console.WriteLine(num);
            //Console.WriteLine(double.MaxValue);
            //Console.WriteLine(double.MinValue);

            //float percision = 5.000001F;
            //Console.WriteLine(percision);
            //Console.WriteLine(float.MaxValue);
            //Console.WriteLine(float.MinValue);

            //decimal money = 14.99M;
            //Console.WriteLine(money);
            //Console.WriteLine(decimal.MaxValue);
            //Console.WriteLine(decimal.MinValue);

            //int xk = 30,
            //    zk = 40,
            //    yk = 30; 
            //string Name = "Swaraj";
            //char letter = 'a';
            //Console.WriteLine("Your name is ");
            //Console.WriteLine(Name);
            //Console.WriteLine();
            //Console.WriteLine(letter);

            String textAge = "-23";
            int age = Convert.ToInt32(textAge);
            Console.WriteLine(age);

            string textBigNumber = "-9000000";
            long bigNumber = Convert.ToInt64(textBigNumber);
            Console.WriteLine(bigNumber);

            string textNegative = "-55.2";
            double negative = Convert.ToDouble(textNegative);
            Console.WriteLine(negative);

            string textPrecision = "5.000001";
            float precision = Convert.ToSingle(textPrecision);
            Console.WriteLine(precision);

            string textMoney = "14.99";
            decimal money = Convert.ToDecimal(textMoney);
            Console.WriteLine(money);

        }
    }
}
