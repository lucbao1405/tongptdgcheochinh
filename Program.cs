using System;
using System.Collections.Generic;

namespace tinhtongcacsotrenduongcheocuamatran2chieu
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so hang cua ma tran: ");
            int m = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap so cot cua ma tran: ");
            int n = int.Parse(Console.ReadLine());
            int[,] matrix = new int[m, n];
            Console.WriteLine("Nhap cac phan tu cua ma tran:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write($"Nhap phan tu [{i},{j}]: ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("Ma tran da nhap:");
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }
            // Tinh tong cac so tren duong cheo chinh
            int sum = 0;
            for (int i = 0; i < Math.Min(m, n); i++)
            {
                sum += matrix[i, i];
            }
            Console.WriteLine($"Tong cac so tren duong cheo chinh: {sum}");
        }
    }
}
