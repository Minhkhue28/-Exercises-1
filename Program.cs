using System.Drawing;
using EX_01;

namespace EX_01 
{
    internal class Exercises_buoi02
    {
        static void Main(string[] args)
        {
            Ex01();
            Ex02();
            Ex03();
            Ex04();
            Ex05();
            Ex06();
            Ex07();
            Ex08();
            Ex09();
            Ex10(); 
      
        }
        //1. to Add / Sum Two Numbers
        static void Ex01()
        {
            int So_dau_tien = 5;
            int So_thu_hai = 6;
            int Ket_qua = So_dau_tien + So_thu_hai;
            Console.WriteLine($"Bài 1: {So_dau_tien} + {So_thu_hai} = {Ket_qua}\n ");
        }

        //2. to Swap Values of Two Variables.
        static void Ex02()
        {
            int a = 5;
            int b = 8;
            Console.WriteLine($"Bài 2: Truoc khi doi: a = {a}, b= {b}");

            int c = a;
            a = b;
            Console.WriteLine($"Sau khi doi: a = {a}, b = {c} \n");

        }
        //3. Multiply two Floating Point Numbers
        static void Ex03()
        {
            float a = 3.6f; 
            float b = 2.8f; 
            float c = a * b;
            Console.WriteLine($"Bài 3:Kết quả của {a} * {b} là {c}\n"); 
        }
        //4. to convert feet to meter

        static void Ex04()
        {
            double a = 10;
            Console.WriteLine($"Bài 4: Truoc khi doi: {a}" + " feet");
            double b = a * 0.3048; // 1 feet = 0.3048 meters 
            Console.WriteLine($"Sau khi doi: {b}" + " meter \n ");
        }
        // 5. to convert Celsius to Fahrenheit and vice versa
        static void Ex05()
        {
            Console.Write("Bài 5:\nInput Celcius:"); 
            double Celcius = Convert.ToDouble(Console.ReadLine()); 
            double Fahrenheit = (Celcius* 9 / 5) + 32; 
            Console.WriteLine($"{Celcius}°C = {Fahrenheit}°F \n ");
            Console.Write("Input Fahrenheit:");
            double _Fahrenheit = Convert.ToDouble(Console.ReadLine());
            double _Celcius = (_Fahrenheit - 32) * 5 / 9;
            Console.WriteLine($"{_Fahrenheit}°F = {_Celcius}°C");
            Console.WriteLine("Press any key to continue\n");
            Console.ReadKey(); 

        }
        // 6. to find the Size of data types
        static void Ex06()
        {
            Console.WriteLine("Bài 6:\nsize of byte: " + sizeof(byte) + " byte");
            Console.WriteLine("size of sbyte: " + sizeof(sbyte) + " byte");
            Console.WriteLine("size of ushort: " + sizeof(ushort) + " bytes");
            Console.WriteLine("size of short: " + sizeof(short) + " bytes");
            Console.WriteLine("size of uint: " + sizeof(uint) + " bytes");
            Console.WriteLine("size of ulong: " + sizeof(ulong) + " bytes");
            Console.WriteLine("size of long: " + sizeof(long) + "  bytes");
            Console.WriteLine("size of float: " + sizeof(double) + "  bytes");
            Console.WriteLine("size of double: " + sizeof(double) + "  bytes");
            Console.WriteLine("size of decimal: " + sizeof(decimal) + "  bytes");
            Console.WriteLine("size of char: " + sizeof(char) + "  bytes");
            Console.WriteLine("size of bool: " + sizeof(bool) + " byte" + "\n"  );
        }
        //7 . to Print ASCII Value 
        static void Ex07()
        {
            Console.Write("Bài 7:Type one character: ");
            char character = Console.ReadLine()[0]; // lấy ký tự đầu tiên 
            int ASCII_VALUE = (int)character;
            Console.WriteLine($"Gia tri cua ky tu la: {ASCII_VALUE} \n ");
        }
        // 8. to Calculate Area of Circle
        static void Ex08()
        {
            const double PI = 3.14;
            double R = 3;
            double S = R * R * PI;
            Console.WriteLine($"Bài 8: Dien tich hinh tron có bán kính = {R} la: {R} * {R} * {PI} = {S} \n ");
        }

        // 9. to Calculate Area of Square
        static void Ex09()
        {
            double canh = 4;
            double S_square = canh * canh;
            Console.WriteLine($"Bài 9: Dien tich hinh vuong có cạnh = {canh} la: {S_square} \n ");
        }
        // 10. to convert days to years, weeks and days
        static void Ex10()
        {
            int days = 288; // total number of day 
            double years = days / 365;
            double weeks = (days % 365) / 7;
            double _days = days - (weeks * 7) - (years * 365);
            Console.WriteLine($"Bài 10:\nYears, weeks, days of {days} is: {years} year {weeks} weeks {_days} day ");
            Console.ReadKey(); 
        }
        
      
    }
}
