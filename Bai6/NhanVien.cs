using System;
namespace Bai6
{
    public class Employee
    {
        // Thuộc tính (fields)
        private int id;
        private string name;
        private int yearOfBirth;
        private double salaryLevel;

        // Thuộc tính static: lương cơ bản dùng chung
        private static double basicSalary;

        // Getter methods
        public int GetId()
        {
            return id;
        }

        public string GetName()
        {
            return name;
        }

        public int GetYearOfBirth()
        {
            return yearOfBirth;
        }

        // Tính thu nhập = bậc lương * lương cơ bản
        public double GetIncome()
        {
            return salaryLevel * basicSalary;
        }

        // Setter methods
        public void SetSalaryLevel(double salaryLevel)
        {
            this.salaryLevel = salaryLevel;
        }

        public static void SetBasicSalary(double salary)
        {
            basicSalary = salary;
        }

        // Nhập thông tin nhân viên
        public void Input()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.Write("Nhập ID nhân viên : ");
            id = int.Parse(Console.ReadLine());

            Console.Write("Nhập họ tên: ");
            name = Console.ReadLine();

            Console.Write("Nhập năm sinh: ");
            yearOfBirth = int.Parse(Console.ReadLine());

            Console.Write("Nhập bậc lương: ");
            salaryLevel = double.Parse(Console.ReadLine());
        }

        // Hiển thị thông tin nhân viên
        public void Display()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("---- Thông tin nhân viên ----");
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Họ tên: {name}");
            Console.WriteLine($"Năm sinh: {yearOfBirth}");
            Console.WriteLine($"Lương cơ bản: {basicSalary}");
            Console.WriteLine($"Thu nhập: {GetIncome()}");
            Console.WriteLine("-----------------------------");
        }
    }
}

