using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
{
    internal class TamGiac
    {
        private int canh1, canh2, canh3;
        private float dientich;
        private int chuvi;
        private string loaiTamGiac;

        // Properties
        public int Canh1 { get => canh1; set => canh1 = value; }
        public int Canh2 { get => canh2; set => canh2 = value; }
        public int Canh3 { get => canh3; set => canh3 = value; }
        public int ChuVi { get => chuvi; }
        public float DienTich { get => dientich; }
        public string LoaiTamGiac { get => loaiTamGiac; }

        // Constructor không tham số
        public TamGiac()
        {
            this.canh1 = 2;
            this.canh2 = 3;
            this.canh3 = -5; // giá trị không hợp lệ
            this.chuvi = 0;
            this.dientich = 0;
            this.loaiTamGiac = "Không hợp lệ";
        }

        // Constructor có tham số
        public TamGiac(int a, int b, int c)
        {
            this.canh1 = a;
            this.canh2 = b;
            this.canh3 = c;
            TinhChuVi();
            TinhDienTich();
            XacDinhLoai();
        }

        // Tính chu vi
        public void TinhChuVi()
        {
            if (HopLe())
                chuvi = canh1 + canh2 + canh3;
            else
                chuvi = 0;
        }

        // Tính diện tích theo công thức Heron
        public void TinhDienTich()
        {
            if (HopLe())
            {
                float p = (Canh1 + Canh2 + Canh3) / 2f ;
                dientich = (float)Math.Sqrt(p * (p - Canh1) * (p - Canh2) * (p - Canh3));
            }
            else
            {
                dientich = 0;
            }
        }

        // Kiểm tra tính hợp lệ tam giác
        private bool HopLe()
        {
            return (canh1 > 0 && canh2 > 0 && canh3 > 0 &&
                    canh1 + canh2 > canh3 &&
                    canh1 + canh3 > canh2 &&
                    canh2 + canh3 > canh1);
        }

        // Xác định loại tam giác
        public void XacDinhLoai()
        {
            if (!HopLe())
            {
                loaiTamGiac = "Không hợp lệ";
            }
            else if (canh1 == canh2 && canh2 == canh3)
            {
                loaiTamGiac = "Tam giác đều";
            }
            else if (canh1 == canh2 || canh1 == canh3 || canh2 == canh3)
            {
                loaiTamGiac = "Tam giác cân";
            }
            else
            {
                loaiTamGiac = "Tam giác khác";
            }
        }

        // Hiển thị thông tin
        public void HienThi()
        {
            Console.WriteLine("Các cạnh: {0}, {1}, {2}", canh1, canh2, canh3);
            Console.WriteLine("Chu vi: " + chuvi);
            Console.WriteLine("Diện tích: " + dientich);
            Console.WriteLine("Loại tam giác: " + loaiTamGiac);
        }
    }
}
