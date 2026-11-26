using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTTL_Chuong3_2451052053_TruongTanDat
{
    public class PhanSo
    {
        public int TuSo { get; set; }
        public int MauSo { get; set; }

        // Constructor
        public PhanSo(int tuSo, int mauSo)
        {
            if (mauSo == 0)
                throw new ArgumentException("Mẫu số không thể bằng 0.");

            TuSo = tuSo;
            MauSo = mauSo;
            RutGon(); // Tự động rút gọn khi tạo mới
        }

        // Tìm Ước chung lớn nhất (UCLN) để rút gọn
        private int TimUCLN(int a, int b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        // Hàm rút gọn phân số
        public PhanSo RutGon()
        {
            int ucln = TimUCLN(TuSo, MauSo);
            if (ucln > 0)
            {
                TuSo /= ucln;
                MauSo /= ucln;
            }
            // Đảm bảo dấu âm luôn nằm ở tử số
            if (MauSo < 0)
            {
                TuSo = -TuSo;
                MauSo = -MauSo;
            }
            return this;
        }

        // --- CÁC PHƯƠNG THỨC STATIC TÍNH TOÁN ---
        public static PhanSo Cong(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.TuSo * b.MauSo + b.TuSo * a.MauSo, a.MauSo * b.MauSo);
        }

        public static PhanSo Tru(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.TuSo * b.MauSo - b.TuSo * a.MauSo, a.MauSo * b.MauSo);
        }

        public static PhanSo Nhan(PhanSo a, PhanSo b)
        {
            return new PhanSo(a.TuSo * b.TuSo, a.MauSo * b.MauSo);
        }

        public static PhanSo Chia(PhanSo a, PhanSo b)
        {
            if (b.TuSo == 0) throw new DivideByZeroException("Không thể chia cho phân số có tử bằng 0.");
            return new PhanSo(a.TuSo * b.MauSo, a.MauSo * b.TuSo);
        }

        // --- PHƯƠNG THỨC SO SÁNH BẰNG ---
        // (a/b == c/d) khi và chỉ khi (a*d == b*c)
        public bool Bang(PhanSo phanSoKhac)
        {
            return (this.TuSo * phanSoKhac.MauSo) == (this.MauSo * phanSoKhac.TuSo);
        }

        // Hàm hiển thị phân số ra chuỗi
        public override string ToString()
        {
            if (MauSo == 1 || TuSo == 0) return TuSo.ToString(); // Nếu mẫu là 1 hoặc tử bằng 0 thì in như số nguyên
            return $"{TuSo}/{MauSo}";
        }

        // Hàm tiện ích: Ép chuỗi người dùng nhập (VD: "1/2") thành đối tượng PhanSo
        public static PhanSo Parse(string input)
        {
            string[] parts = input.Split('/');
            int tu = int.Parse(parts[0].Trim());
            int mau = parts.Length > 1 ? int.Parse(parts[1].Trim()) : 1; // Nếu người dùng chỉ nhập số nguyên
            return new PhanSo(tu, mau);
        }
    }
}
