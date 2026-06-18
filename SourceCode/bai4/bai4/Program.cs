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
            // Khai báo hằng số PI
            const double PI = 3.14159;

            // Nhập bán kính
            Console.Write("Nhập bán kính r = ");
            double r = double.Parse(Console.ReadLine());

            // Kiểm tra dữ liệu hợp lệ
            if (r <= 0)
            {
                Console.WriteLine("Bán kính không hợp lệ!");
            }
            else
            {
                // Tính chu vi
                double chuVi = 2 * PI * r;

                // Tính diện tích
                double dienTich = PI * r * r;

                // Hiển thị kết quả
                Console.WriteLine("Chu vi hình tròn = {0}", chuVi);
                Console.WriteLine("Diện tích hình tròn = {0}", dienTich);
            }

            Console.ReadLine();
        }
    }
}