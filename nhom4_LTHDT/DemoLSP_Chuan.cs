using System;

namespace DemoLSP_Chuan
{
    // Lớp cơ sở trừu tượng chung cho các loại hình
    public abstract class Hinh
    {
        public abstract double TinhChuVi();
        public abstract double TinhDienTich();
        public abstract void HienThi();
    }

    // Hình chữ nhật kế thừa trực tiếp từ Hinh
    public class HinhChuNhat : Hinh
    {
        private double chieuDai;
        private double chieuRong;

        public HinhChuNhat(double chieuDai, double chieuRong)
        {
            this.chieuDai = chieuDai;
            this.chieuRong = chieuRong;
        }

        public double ChieuDai
        {
            get { return chieuDai; }
            set { chieuDai = value; }
        }

        public double ChieuRong
        {
            get { return chieuRong; }
            set { chieuRong = value; }
        }

        public override double TinhChuVi()
        {
            return (chieuDai + chieuRong) * 2;
        }

        public override double TinhDienTich()
        {
            return chieuDai * chieuRong;
        }

        public override void HienThi()
        {
            Console.WriteLine("Hinh chu nhat (Dai = {0}, Rong = {1})", chieuDai, chieuRong);
            Console.WriteLine("-> Chu vi: {0} | Dien tich: {1}", TinhChuVi(), TinhDienTich());
        }
    }

    // Hình vuông kế thừa trực tiếp từ Hinh, chỉ quản lý 1 thuộc tính Canh
    public class HinhVuong : Hinh
    {
        private double canh;

        public HinhVuong(double canh)
        {
            this.canh = canh;
        }

        public double Canh
        {
            get { return canh; }
            set { canh = value; }
        }

        public override double TinhChuVi()
        {
            return canh * 4;
        }

        public override double TinhDienTich()
        {
            return canh * canh;
        }

        public override void HienThi()
        {
            Console.WriteLine("Hinh vuong (Canh = {0})", canh);
            Console.WriteLine("-> Chu vi: {0} | Dien tich: {1}", TinhChuVi(), TinhDienTich());
        }
    }

    public class Program
    {
        // Hàm làm việc với lớp cha Hinh: nhận bất kỳ lớp con nào cũng chạy chuẩn xác
        public static void ThaoTacHinh(Hinh h)
        {
            h.HienThi();
            Console.WriteLine("-----------------------------------");
        }

        static void Main()
        {
            // Dùng mảng lớp cha để minh họa tính đa hình kết hợp LSP
            Hinh[] danhSachHinh = new Hinh[2];
            danhSachHinh[0] = new HinhChuNhat(5, 4);
            danhSachHinh[1] = new HinhVuong(4);

            for (int i = 0; i < danhSachHinh.Length; i++)
            {
                ThaoTacHinh(danhSachHinh[i]);
            }

            Console.ReadKey();
        }
    }
}
