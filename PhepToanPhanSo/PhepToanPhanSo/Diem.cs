using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhepToanPhanSo
{
    // --- LỚP ĐIỂM (ĐIỂM TRONG KHÔNG GIAN 2 CHIỀU) ---
    public class Diem
    {
        // Khai báo các Properties cho phép truy xuất tọa độ x, y
        public double X { get; set; }
        public double Y { get; set; }

        // Hàm khởi tạo (Constructor)
        public Diem(double x, double y)
        {
            X = x;
            Y = y;
        }
    }

    // --- LỚP HÌNH TRÒN ---
    public class Hinhtron
    {
        // Khai báo các Properties cho phép truy xuất Tâm và Bán kính
        public Diem Tam { get; set; }
        public double BanKinh { get; set; }

        // Hàm khởi tạo (Constructor)
        public Hinhtron(Diem tam, double banKinh)
        {
            Tam = tam;
            // Kiểm tra điều kiện bán kính hợp lệ
            if (banKinh <= 0)
            {
                throw new ArgumentException("Bán kính phải là một số dương lớn hơn 0.");
            }
            BanKinh = banKinh;
        }

        // Phương thức tính Chu vi: C = 2 * Pi * R
        public double TinhChuVi()
        {
            return 2 * Math.PI * BanKinh;
        }

        // Phương thức tính Diện tích: S = Pi * R^2
        public double TinhDienTich()
        {
            return Math.PI * Math.Pow(BanKinh, 2);
        }

        // Phương thức kiểm tra một điểm bất kỳ có nằm trong/trên hình tròn hay không
        // Công thức toán học: (x - center_x)^2 + (y - center_y)^2 <= radius^2
        public bool KiemTraDiemThuocHinhTron(Diem d)
        {
            double veTrai = Math.Pow(d.X - Tam.X, 2) + Math.Pow(d.Y - Tam.Y, 2);
            double vePhai = Math.Pow(BanKinh, 2);

            return veTrai <= vePhai;
        }
    }
}
