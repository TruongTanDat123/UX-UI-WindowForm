using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhepToanPhanSo
{
    public class Tamgiac
    {
        // --- KHAI BÁO PROPERTIES ---
        // Cho phép truy xuất và gán dữ liệu cho 3 cạnh
        public double CanhA { get; set; }
        public double CanhB { get; set; }
        public double CanhC { get; set; }

        // Hàm khởi tạo (Constructor)
        public Tamgiac(double a, double b, double c)
        {
            CanhA = a;
            CanhB = b;
            CanhC = c;
        }

        // --- CÁC PHƯƠNG THỨC XỬ LÝ LÔ-GÍC ---

        // Phương thức kiểm tra 3 cạnh có lập thành tam giác không
        // Điều kiện: Tổng 2 cạnh bất kỳ luôn lớn hơn cạnh còn lại
        public bool KiemTraHopLe()
        {
            return (CanhA > 0 && CanhB > 0 && CanhC > 0) &&
                   (CanhA + CanhB > CanhC) &&
                   (CanhA + CanhC > CanhB) &&
                   (CanhB + CanhC > CanhA);
        }

        // Phương thức kiểm tra kiểu tam giác
        public string KiemTraKieu()
        {
            if (!KiemTraHopLe())
                return "Không phải là tam giác";

            // Kiểm tra tam giác đều (3 cạnh bằng nhau)
            if (CanhA == CanhB && CanhB == CanhC)
                return "Tam giác đều";

            // Kiểm tra tam giác cân (2 cạnh bằng nhau)
            if (CanhA == CanhB || CanhB == CanhC || CanhA == CanhC)
                return "Tam giác cân";

            // (Mở rộng) Kiểm tra tam giác vuông theo định lý Pytago
            double a2 = CanhA * CanhA;
            double b2 = CanhB * CanhB;
            double c2 = CanhC * CanhC;
            if (a2 == b2 + c2 || b2 == a2 + c2 || c2 == a2 + b2)
                return "Tam giác vuông";

            // Nếu không rơi vào các trường hợp trên
            return "Tam giác thường";
        }

        // Phương thức tính Chu vi
        public double TinhChuVi()
        {
            if (!KiemTraHopLe()) return 0;
            return CanhA + CanhB + CanhC;
        }

        // Phương thức tính Diện tích (Sử dụng công thức Heron)
        public double TinhDienTich()
        {
            if (!KiemTraHopLe()) return 0;

            double p = TinhChuVi() / 2; // Nửa chu vi
            return Math.Sqrt(p * (p - CanhA) * (p - CanhB) * (p - CanhC));
        }
    }
}
