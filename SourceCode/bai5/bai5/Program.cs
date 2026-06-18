using System;
using System.Text;

namespace Lab1_ConsoleBasic
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const double PI = 3.14159;

            Console.Write("Nhập bán kính r = ");
            double r = double.Parse(Console.ReadLine());

            Console.Write("Nhập chiều cao h = ");
            double h = double.Parse(Console.ReadLine());

            // Kiểm tra dữ liệu hợp lệ
            if (r <= 0 || h <= 0)
            {
                Console.WriteLine("Bán kính hoặc chiều cao không hợp lệ!");
            }
            else
            {
                double dienTichXQ = 2 * PI * r * h;
                double theTich = PI * r * r * h;

                Console.WriteLine("Diện tích xung quanh = {0}", dienTichXQ);
                Console.WriteLine("Thể tích hình trụ = {0}", theTich);
            }

            Console.ReadLine();
        }
    }
}