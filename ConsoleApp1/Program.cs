using System.Text;
using System.Threading.Channels;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Bài 1:
            const int thueVAT = 10;
            int soLuong;
            double donGia, tienThue, thanhTien, tongTien;
            Console.WriteLine("--------Chương trình tính thuế VAT-----------");
            Console.Write("Nhập giá đơn hàng :");
            donGia = Convert.ToDouble(Console.ReadLine());
            Console.Write("Nhập số lượng hàng hóa :");
            soLuong = Convert.ToInt32(Console.ReadLine());
            thanhTien = TinhTien(donGia, soLuong);
            tienThue = TinhThue(thanhTien, thueVAT);
            tongTien = TongTienThanhToan(thanhTien, tienThue, out tongTien);
            Console.WriteLine($"Đơn giá :{donGia} VNĐ");
            Console.WriteLine($"Số lượng :{soLuong} cái");
            Console.WriteLine($"Thành tiền :{thanhTien} VNĐ");
            Console.WriteLine($"Tiền thuế VAT :{tienThue}  VNĐ");
            Console.WriteLine($"Tổng tiền thanh toán :{Convert.ToInt32(tongTien)} VNĐ");
            bài 2:
            const int WH_TO_KWH = 1000;
            const int PRICE_PER_KWH = 2500;
            int soDienTieuThu;
            double tienDien;
            Console.WriteLine("--------Chương trình tính tiền điện-----------");
            Console.Write("Nhập số điện tiêu thụ của nhà bạn (WH):");
            soDienTieuThu = Convert.ToInt32(Console.ReadLine());
            tienDien = TinhTienDien(WH_TO_KWH, PRICE_PER_KWH, ref soDienTieuThu);
            Console.WriteLine($"Lượng tiện nhà bạn tiêu thụ :{soDienTieuThu} (KWH)");
            Console.WriteLine($"Tổng tiền điện phải thanh toán {tienDien} VNĐ");
            bài 3:
                const int MIN_PER_HOUR = 60;
            const int SALARY_PER_HOUR = 45000;
            int soPhutLamViec;
            double tienLuong;
            Console.WriteLine("-----------Tính tiền lương nhân viên--------------");
            Console.Write("Nhập số phút làm việc :");
            soPhutLamViec = Convert.ToInt32(Console.ReadLine());
            tienLuong = TinhTienLuong(MIN_PER_HOUR, SALARY_PER_HOUR, ref soPhutLamViec);
            Console.WriteLine($"Số giờ làm việc :{soPhutLamViec} (giờ)");
            Console.WriteLine($"Tổng tiền lương nhân viên phải trả :{tienLuong} VNĐ");
            bài 4:
            const float VAT = 0.1f;
            double giaSanpham, tienVAT, giaSauThue;
            Console.WriteLine("-----------Tính giá sản phẩm sau thuế VAT--------------");
            Console.Write("Nhập giá sản phẩm :");
            giaSanpham = Convert.ToDouble(Console.ReadLine());
            giaSanpham = TinhTienVAT(giaSanpham, VAT, out tienVAT, out giaSauThue);
            Console.WriteLine($"Giá sản phẩm sau thuế VAT :{giaSauThue} VNĐ");
            Console.WriteLine($"Giá sản phẩm sau thuế VAT làm tròn :{Convert.ToInt64(giaSauThue)} VNĐ");

        }




        #region hàm tính toán
        public static double TinhTien(double donGia, int soLuong)
        {
            return donGia * soLuong;
        }
        public static double TinhThue(double thanhTien, int thue)
        {
            return thanhTien / thue;
        }
        public static double TongTienThanhToan( double thanhTien, double tienThue , out double tongTien)
        {
            tongTien = thanhTien + tienThue;
            return tongTien;
        }
        public static double AddSoLuong(ref int soLuong)
        {
            return soLuong++;
        }
        #endregion
        #region bài2
        public static double TinhTienDien(int WH_TO_KWH,int PRICE_PER_KWH,ref int soDienTieuThu )
        {
           soDienTieuThu = soDienTieuThu / WH_TO_KWH;
            return soDienTieuThu* PRICE_PER_KWH;

        }
        #endregion
        #region bài 3
        public static double TinhTienLuong( int MIN_PER_HOUR,int SALARY_PER_HOUR, ref int soPhutLamViec)
        {
            soPhutLamViec = soPhutLamViec / MIN_PER_HOUR;
            return soPhutLamViec * SALARY_PER_HOUR;
        }
        #endregion
        #region bài 4
        public static double TinhTienVAT(double giaSanpham, float VAT, out double tienVAT, out double giaSauThue)
        {
            tienVAT = giaSanpham * VAT;
            giaSauThue = giaSanpham + tienVAT;
            return giaSauThue;
        }

        #endregion
    }
}



