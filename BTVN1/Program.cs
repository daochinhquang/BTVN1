using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace BTVN1
{
    class ChuongTrinh
    {
        // 🔹 Cách 1: Tính đa thức theo phương pháp thông thường
        static double TinhDaThucThongThuong(double[] heSo, double x)
        {
            double ketQua = 0;
            int n = heSo.Length;
            for (int i = 0; i < n; i++)
            {
                double soHang = heSo[i] * Math.Pow(x, i);
                ketQua += soHang;
            }
            return ketQua;
        }

        // 🔹 Cách 2: Tính theo phương pháp Horner
        static double TinhDaThucHorner(double[] heSo, double x)
        {
            double ketQua = 0;
            for (int i = heSo.Length - 1; i >= 0; i--)
            {
                ketQua = ketQua * x + heSo[i];
            }
            return ketQua;
        }

        static void Main()
        {
            // Cấu hình hiển thị tiếng Việt
            Console.OutputEncoding = Encoding.UTF8;

            double x0 = 2.5; // Giá trị x cần tính
            int[] danhSachN = { 1000, 10000, 100000 };

            Console.WriteLine("==============================================================");
            Console.WriteLine("⚙️  ĐO THỜI GIAN THỰC HIỆN THUẬT TOÁN TÍNH GIÁ TRỊ ĐA THỨC");
            Console.WriteLine("==============================================================");
            Console.WriteLine("n\tThời gian (Cách 1)\tThời gian (Cách 2)\tNhận xét");
            Console.WriteLine("--------------------------------------------------------------");

            foreach (int n in danhSachN)
            {
                // Tạo mảng hệ số ngẫu nhiên
                double[] heSo = new double[n];
                Random rd = new Random();
                for (int i = 0; i < n; i++)
                    heSo[i] = rd.NextDouble();

                // Đo thời gian cho cách 1
                Stopwatch sw1 = Stopwatch.StartNew();
                double kq1 = TinhDaThucThongThuong(heSo, x0);
                sw1.Stop();

                // Đo thời gian cho cách 2
                Stopwatch sw2 = Stopwatch.StartNew();
                double kq2 = TinhDaThucHorner(heSo, x0);
                sw2.Stop();

                // Nhận xét
                string nhanXet = sw2.ElapsedMilliseconds < sw1.ElapsedMilliseconds
                    ? "Horner nhanh hơn rõ rệt"
                    : "Hai cách tương đương";

                Console.WriteLine($"{n}\t{sw1.ElapsedMilliseconds} ms\t\t{sw2.ElapsedMilliseconds} ms\t\t{nhanXet}");
            }

            Console.WriteLine("\nNhấn Enter để kết thúc chương trình...");
            Console.ReadLine();
        }
    }
}
