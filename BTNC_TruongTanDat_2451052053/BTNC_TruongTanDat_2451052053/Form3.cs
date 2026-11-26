using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTNC_TruongTanDat_2451052053
{
    public partial class Form3 : Form
    {
        private Random rnd = new Random();
        private int diemSo = 0;

        // Biến để theo dõi đang quay ô số mấy (1, 2, hoặc 3)
        private int oDangQuay = 0;

        // Biến đếm số lần chớp số để tạo hiệu ứng dừng
        private int demSoLanQuay = 0;
        private const int MAX_SO_LAN_QUAY = 20; // Số vòng quay trước khi dừng
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // Trạng thái mặc định ban đầu đã được set ở Design, 
            // có thể set lại ở đây cho chắc chắn
            ResetTrangThai();
        }

        private void btnSo1_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn đáp án chưa
            if (!rdoBangNhau.Checked && !rdoGanh.Checked && !rdoKhacNhau.Checked && !rdoKhac.Checked)
            {
                MessageBox.Show("Bạn chưa chọn đáp án", "Chú ý!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Dừng lại không làm tiếp
            }

            // 2. Vô hiệu hóa chọn đáp án và nút Số 1
            KichHoatChonDapAn(false);
            btnSo1.Enabled = false;

            // 3. Bắt đầu quay ô số 1
            BatDauQuay(1);
        }

        private void btnSo2_Click(object sender, EventArgs e)
        {
            btnSo2.Enabled = false;
            BatDauQuay(2);
        }

        private void btnSo3_Click(object sender, EventArgs e)
        {
            btnSo3.Enabled = false;
            BatDauQuay(3);
        }

        private void BatDauQuay(int viTriO)
        {
            oDangQuay = viTriO;
            demSoLanQuay = 0;
            timerQuaySo.Interval = 30; // Khởi đầu quay nhanh (30ms/lần)
            timerQuaySo.Start();
        }

        private void timerQuaySo_Tick(object sender, EventArgs e)
        {
            demSoLanQuay++;
            int soNgauNhien = rnd.Next(0, 10); // Random từ 0 đến 9

            // Hiển thị số đang chạy lên đúng ô
            if (oDangQuay == 1) lblSo1.Text = soNgauNhien.ToString();
            else if (oDangQuay == 2) lblSo2.Text = soNgauNhien.ToString();
            else if (oDangQuay == 3) lblSo3.Text = soNgauNhien.ToString();

            // Làm chậm dần tốc độ quay (cộng thêm thời gian trễ)
            timerQuaySo.Interval += 5;

            // Nếu quay đủ số vòng quy định thì dừng
            if (demSoLanQuay >= MAX_SO_LAN_QUAY)
            {
                timerQuaySo.Stop();

                // Mở khóa nút tiếp theo tương ứng
                if (oDangQuay == 1)
                {
                    btnSo2.Enabled = true;
                }
                else if (oDangQuay == 2)
                {
                    btnSo3.Enabled = true;
                }
                else if (oDangQuay == 3)
                {
                    btnTiepTuc.Enabled = true;
                    // Quay xong số 3 thì tính điểm
                    TinhDiem();
                }
            }
        }
            // --- THUẬT TOÁN TÍNH ĐIỂM ---
        private void TinhDiem()
        {
            int s1 = int.Parse(lblSo1.Text);
            int s2 = int.Parse(lblSo2.Text);
            int s3 = int.Parse(lblSo3.Text);

            // Xác định kết quả thực tế
            bool laBangNhau = (s1 == s2 && s2 == s3);
            bool laGanh = (s1 == s3 && s1 != s2); // Gánh là dạng A-B-A (VD: 1-0-1)
            bool laKhacNhau = (s1 != s2 && s2 != s3 && s1 != s3);
            bool laKhac = !laBangNhau && !laGanh && !laKhacNhau; // Rơi vào các trường hợp kiểu A-A-B, A-B-B...

            // Kiểm tra xem dự đoán có trúng kết quả thực tế không
            bool doanDung = false;
            if (rdoBangNhau.Checked && laBangNhau) doanDung = true;
            else if (rdoGanh.Checked && laGanh) doanDung = true;
            else if (rdoKhacNhau.Checked && laKhacNhau) doanDung = true;
            else if (rdoKhac.Checked && laKhac) doanDung = true;

            // Cộng/Trừ điểm
            if (doanDung)
            {
                diemSo += 10;
            }
            else
            {
                diemSo -= 10;
            }

            lblDiem.Text = diemSo.ToString();
        }

        private void btnTiepTuc_Click(object sender, EventArgs e)
        {
            ResetTrangThai();
            btnTiepTuc.Enabled = false;
        }
        // --- HÀM RESET CÁC TRẠNG THÁI ---
        private void ResetTrangThai()
        {
            // Reset hiển thị số
            lblSo1.Text = "0";
            lblSo2.Text = "0";
            lblSo3.Text = "0";

            // Kích hoạt lại nút 1 và chọn đáp án
            btnSo1.Enabled = true;
            KichHoatChonDapAn(true);

            // Xóa checked của RadioButton (tùy chọn để người dùng phải chọn lại)
            rdoBangNhau.Checked = false;
            rdoGanh.Checked = false;
            rdoKhacNhau.Checked = false;
            rdoKhac.Checked = false;
        }

        // Hàm bật/tắt nhóm RadioButton
        private void KichHoatChonDapAn(bool trangThai)
        {
            rdoBangNhau.Enabled = trangThai;
            rdoGanh.Enabled = trangThai;
            rdoKhacNhau.Enabled = trangThai;
            rdoKhac.Enabled = trangThai;
        }
    }
}
