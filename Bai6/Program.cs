using System.Runtime.CompilerServices;
using System;
namespace Bai6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            // Thiết lập lương cơ bản dùng chung cho tất cả nhân viên
            Console.Write("Nhập lương cơ bản: ");
            double basicSalary = double.Parse(Console.ReadLine());
            Employee.SetBasicSalary(basicSalary);

            // Nhập số lượng nhân viên
            Console.Write("Nhập số lượng nhân viên: ");
            int n = int.Parse(Console.ReadLine());

            Employee[] employees = new Employee[n];

            // Nhập thông tin từng nhân viên
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"\n--- Nhập nhân viên thứ {i + 1} ---");
                employees[i] = new Employee();
                employees[i].Input();
            }

            // Hiển thị danh sách nhân viên
            Console.WriteLine("\n=== Danh sách nhân viên ===");
            for (int j = 0; j < n; j++)
            {
                employees[j].Display();
            }
        }
    }

}
