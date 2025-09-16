using System;

namespace Bai7
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            TamGiac tg = new TamGiac();
            Console.WriteLine("nhập độ dài cạnh tam giác :");
            Console.Write("Cạnh 1: ");
            tg.Canh1 = int.Parse(Console.ReadLine());
            Console.Write("Cạnh 2: ");
            tg.Canh2 = int.Parse(Console.ReadLine());
            Console.Write("Cạnh 3: ");
            tg.Canh3 = int.Parse(Console.ReadLine());
            tg.TinhChuVi();
            tg.TinhDienTich();
            tg.XacDinhLoai();
            tg.HienThi();
        }
    }

}


