using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai8
{
    internal class PhuongTrinhBac2
    {
        // Thuộc tính (fields)
        private int soa, sob, soc;

        // Properties
        public int Soa { get => soa; set => soa = value; }
        public int Sob { get => sob; set => sob = value; }
        public int Soc { get => soc; set => soc = value; }

        // Constructor không tham số
        public PhuongTrinhBac2()
        {
            soa = 1;
            sob = 0;
            soc = 0;
        }

        // Constructor có tham số
        public PhuongTrinhBac2(int a, int b, int c)
        {
            soa = a;
            sob = b;
            soc = c;
        }

        // Giải phương trình bậc 2
        public void GiaiPT()
        {
            if (soa == 0)
            {
                if (sob == 0)
                {
                    if (soc == 0) Console.WriteLine("Phương trình vô số nghiệm.");
                    else Console.WriteLine("Phương trình vô nghiệm.");
                }
                else
                {
                    double x = -(double)soc / sob;
                    Console.WriteLine("Phương trình bậc nhất có nghiệm x = " + x);
                }
            }
            else
            {
                double delta = sob * sob - 4 * soa * soc;
                if (delta < 0)
                {
                    Console.WriteLine("Phương trình vô nghiệm thực.");
                }
                else if (delta == 0)
                {
                    double x = -sob / (2.0 * soa);
                    Console.WriteLine("Phương trình có nghiệm kép: x = " + x);
                }
                else
                {
                    double x1 = (-sob + Math.Sqrt(delta)) / (2 * soa);
                    double x2 = (-sob - Math.Sqrt(delta)) / (2 * soa);
                    Console.WriteLine("Phương trình có 2 nghiệm phân biệt:");
                    Console.WriteLine("x1 = " + x1);
                    Console.WriteLine("x2 = " + x2);
                }
            }
        }

        // Hiển thị phương trình
        public void HienThi()
        {
            Console.WriteLine($"{soa}x^2 + {sob}x + {soc} = 0");
        }
    }
}
