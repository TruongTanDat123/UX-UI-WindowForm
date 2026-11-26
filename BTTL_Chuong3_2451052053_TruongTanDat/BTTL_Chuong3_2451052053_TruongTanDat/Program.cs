using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTTL_Chuong3_2451052053_TruongTanDat
{
    internal static class Program
    {
        
        static void Main()
        {
            
            Random rnd = new Random();
            string[] phepToanHienThi = { "+", "-", "*", "/" };

            Console.WriteLine("=== CHÀO MỪNG ĐẾN VỚI GAME TOÁN HỌC PHÂN SỐ ===");
            Console.WriteLine("Hướng dẫn: Nhập đáp án dưới dạng a/b (VD: 3/4). Nếu đáp án là số nguyên, chỉ cần nhập số đó (VD: 2).");
            Console.WriteLine("Nhập 'q' để thoát game.\n");

            while (true)
            {
                // 1. Sinh ngẫu nhiên 2 phân số (Tử từ 1-10, Mẫu từ 1-10 để tránh quá khó)
                PhanSo ps1 = new PhanSo(rnd.Next(1, 11), rnd.Next(1, 11));
                PhanSo ps2 = new PhanSo(rnd.Next(1, 11), rnd.Next(1, 11));

                // 2. Sinh ngẫu nhiên phép toán (0: +, 1: -, 2: *, 3: /)
                int toanTu = rnd.Next(0, 4);
                PhanSo dapAnDung = null;

                switch (toanTu)
                {
                    case 0:
                        dapAnDung = PhanSo.Cong(ps1, ps2);
                        break;
                    case 1:
                        dapAnDung = PhanSo.Tru(ps1, ps2);
                        break;
                    case 2:
                        dapAnDung = PhanSo.Nhan(ps1, ps2);
                        break;
                    case 3:
                        dapAnDung = PhanSo.Chia(ps1, ps2);
                        break;
                }

                // 3. Hiển thị câu hỏi
                Console.Write($"Hỏi: {ps1} {phepToanHienThi[toanTu]} {ps2} = ");
                string input = Console.ReadLine();

                // Thoát game nếu nhập q
                if (input.ToLower() == "q")
                {
                    Console.WriteLine("Cảm ơn bạn đã chơi. Tạm biệt!");
                    break;
                }

                // 4. Kiểm tra đáp án
                try
                {
                    PhanSo dapAnNguoiDung = PhanSo.Parse(input);

                    // Sử dụng hàm Bang() đã viết để so sánh
                    if (dapAnDung.Bang(dapAnNguoiDung))
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("-> CHÍNH XÁC!\n");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"-> SAI RỒI! Đáp án đúng phải là: {dapAnDung}\n");
                    }
                    Console.ResetColor(); // Trả lại màu chữ mặc định
                }
                catch (Exception)
                {
                    Console.WriteLine("-> Lỗi định dạng! Vui lòng nhập đúng cú pháp a/b.\n");
                }
            }
        }
    }
}
