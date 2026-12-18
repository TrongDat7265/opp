using System;

namespace DemoLSP_ViPham
{
    // Lớp cha: Hình chữ nhật
    public class HinhChuNhat
    {
        protected double chieuDai;
        protected double chieuRong;

        // Khai báo thuộc tính ảo (virtual) để lớp con có thể ghi đè
        public virtual double ChieuDai
        {
            get { return chieuDai; }
            set { chieuDai = value; }
        }

        public virtual double ChieuRong
        {
            get { return chieuRong; }
            set { chieuRong = value; }
        }

        public double TinhDienTich()
        {
            return chieuDai * chieuRong;
        }
    }

    // Lớp con: Hình vuông kế thừa Hình chữ nhật (VI PHẠM LSP)
    public class HinhVuong : HinhChuNhat
    {
        // Khi gán ChieuDai, phải ép ChieuRong bằng theo để giữ là hình vuông
        public override double ChieuDai
        {
            get { return chieuDai; }
            set
            {
                chieuDai = value;
                chieuRong = value;
            }
        }

        // Khi gán ChieuRong, phải ép ChieuDai bằng theo
        public override double ChieuRong
        {
            get { return chieuRong; }
            set
            {
                chieuDai = value;
                chieuRong = value;
            }
        }
    }

    public class Program
    {
        // Hàm này nhận vào lớp cha HinhChuNhat
        // Theo LSP, truyền HinhChuNhat hay HinhVuong vào đều phải cho kết quả đúng kỳ vọng
        public static void KiemTraDienTich(HinhChuNhat hcn)
        {
            hcn.ChieuDai = 5;
            hcn.ChieuRong = 4;

            Console.WriteLine("Chieu dai da gan: 5, Chieu rong da gan: 4");
            Console.WriteLine("Dien tich ky vong: 20");
            Console.WriteLine("Dien tich thuc te: " + hcn.TinhDienTich());
            Console.WriteLine("-----------------------------------");
        }

        static void Main()
        {
            Console.WriteLine("--- Truong hop 1: Dung doi tuong HinhChuNhat ---");
            HinhChuNhat hcn = new HinhChuNhat();
            KiemTraDienTich(hcn);

            Console.WriteLine("--- Truong hop 2: Thay the bang doi tuong HinhVuong ---");
            HinhChuNhat hv = new HinhVuong(); // Thay thế cha bằng con
            KiemTraDienTich(hv);

            Console.ReadKey();
        }
    }
}
