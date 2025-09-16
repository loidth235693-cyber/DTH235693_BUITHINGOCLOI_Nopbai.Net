using System;

namespace Bai8
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
           PhuongTrinhBac2 pt = new PhuongTrinhBac2();
            Console.WriteLine("Giải phương trình bậc 2 dạng ax^2 + bx + c = 0");
            Console.Write("Nhập hệ số a: ");
            pt.Soa = int.Parse(Console.ReadLine());
            Console.Write("Nhập hệ số b: ");
            pt.Sob = int.Parse(Console.ReadLine());
            Console.Write("Nhập hệ số c: ");
            pt.Soc = int.Parse(Console.ReadLine());
            pt.HienThi();
            pt.GiaiPT();
        }
    }

}



