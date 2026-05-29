using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace QuanLyPhuongTienGiaoThongVS2013
{
    // ==========================================================
    // KHAI BÁO LỚP CHA TRỪU TƯỢNG (Để Câu 3 và Câu 4 kế thừa)
    // ==========================================================
    public abstract class PhuongTien
    {
        protected string maPT;
        protected string hangSX;
        protected int namSX;
        protected double giaGoc;

        public string MaPT { get { return maPT; } set { maPT = value; } }
        public string HangSX { get { return hangSX; } set { hangSX = value; } }
        public int NamSX { get { return namSX; } set { namSX = value; } }
        public double GiaGoc { get { return giaGoc; } set { giaGoc = value; } }

        public PhuongTien() { }

        public PhuongTien(string maPT, string hangSX, int namSX, double giaGoc)
        {
            this.maPT = maPT;
            this.hangSX = hangSX;
            this.namSX = namSX;
            this.giaGoc = giaGoc;
        }

        public abstract double TinhGiaBan();
    }

    // Lớp XeOTo (Đã làm ở Câu 2, giữ lại để chạy Menu Câu 4)
    public class XeOTo : PhuongTien
    {
        private int soChoNgoi;
        private string kieuDongCo;

        public int SoChoNgoi { get { return soChoNgoi; } set { soChoNgoi = value; } }
        public string KieuDongCo { get { return kieuDongCo; } set { kieuDongCo = value; } }

        public XeOTo() : base() { }

        public XeOTo(string maPT, string hangSX, int namSX, double giaGoc, int soChoNgoi, string kieuDongCo)
            : base(maPT, hangSX, namSX, giaGoc)
        {
            this.soChoNgoi = soChoNgoi;
            this.kieuDongCo = kieuDongCo;
        }

        public override double TinhGiaBan()
        {
            double thueVAT = 0.1 * this.giaGoc;
            double phuPhiChoNgoi = (this.soChoNgoi > 5) ? 20000000 : 10000000;
            return this.giaGoc + thueVAT + phuPhiChoNgoi;
        }

        public void NhapThongTin()
        {
            Console.Write("Nhap ma phuong tien: "); this.maPT = Console.ReadLine();
            Console.Write("Nhap hang san xuat: "); this.hangSX = Console.ReadLine();
            Console.Write("Nhap nam san xuat: "); this.namSX = int.Parse(Console.ReadLine());
            Console.Write("Nhap gia tien goc: "); this.giaGoc = double.Parse(Console.ReadLine());
            Console.Write("Nhap so cho ngoi: "); this.soChoNgoi = int.Parse(Console.ReadLine());
            Console.Write("Nhap kieu dong co: "); this.kieuDongCo = Console.ReadLine();
        }

        public void XuatThongTin()
        {
            Console.WriteLine(String.Format("[O TO] Ma: {0,-6} | Hang: {1,-10} | Nam: {2} | So ghe: {3} | Dong co: {4,-7} | Gia ban: {5:N0} VND",
                this.maPT, this.hangSX, this.namSX, this.soChoNgoi, this.kieuDongCo, this.TinhGiaBan()));
        }
    }

    // ==========================================================
    // CÂU 3 (2.5 điểm): LỚP XEMAY KẾ THỪA TỪ LỚP PHUONGTIEN
    // ==========================================================
    public class XeMay : PhuongTien
    {
        // 1. Thuộc tính riêng: Dung tích xi lanh
        private int dungTich;

        // 2. Property Getter/Setter (Đóng gói dữ liệu bảo mật)
        public int DungTich
        {
            get { return this.dungTich; }
            set { this.dungTich = value; }
        }

        // 3. Hàm khởi tạo (Constructor) không tham số
        public XeMay()
            : base()
        {
        }

        // 4. Hàm khởi tạo có tham số đầy đủ - Gọi base() để tái sử dụng lớp cha
        public XeMay(string maPT, string hangSX, int namSX, double giaGoc, int dungTich)
            : base(maPT, hangSX, namSX, giaGoc)
        {
            this.dungTich = dungTich;
        }

        // 5. Override (Ghi đè) phương thức tính giá bán xe máy theo logic đề bài
        public override double TinhGiaBan()
        {
            double phuPhiDungTich;

            // Nếu dung tích xe > 150cc thì phụ phí 15% giá gốc, ngược lại là 5%
            if (this.dungTich > 150)
            {
                phuPhiDungTich = 0.15 * this.giaGoc;
            }
            else
            {
                phuPhiDungTich = 0.05 * this.giaGoc;
            }

            // Công thức: Giá bán = Giá gốc + Phụ phí dung tích
            return this.giaGoc + phuPhiDungTich;
        }

        // 6. Phương thức nhập dữ liệu riêng cho xe máy
        public void NhapThongTin()
        {
            Console.Write("Nhap ma phuong tien: ");
            this.maPT = Console.ReadLine();
            Console.Write("Nhap hang san xuat: ");
            this.hangSX = Console.ReadLine();
            Console.Write("Nhap nam san xuat: ");
            this.namSX = int.Parse(Console.ReadLine());
            Console.Write("Nhap gia tien goc: ");
            this.giaGoc = double.Parse(Console.ReadLine());
            Console.Write("Nhap dung tich xi lanh (cc): ");
            this.dungTich = int.Parse(Console.ReadLine());
        }

        // 7. Phương thức xuất toàn bộ thông tin xe máy (Định dạng cột ngay ngắn cho C# 5.0)
        public void XuatThongTin()
        {
            Console.WriteLine(String.Format("[XE MAY] Ma: {0,-6} | Hang: {1,-10} | Nam: {2} | Dung tich: {3}cc  |           | Gia ban: {4:N0} VND",
                this.maPT, this.hangSX, this.namSX, this.dungTich, this.TinhGiaBan()));
        }
    }

    // ==========================================================
    // CÂU 4 (4.0 điểm): LỚP QUANLYGIAOTHONG CHỨA MENU ĐIỀU KHIỂN ĐỘNG
    // ==========================================================
    public class QuanLyGiaoThong
    {
        static void Main(string[] args)
        {
            // Khai báo danh sách List động chứa đa hình đối tượng lớp cha PhuongTien
            List<PhuongTien> danhSachPT = new List<PhuongTien>();
            int luaChon = -1;

            do
            {
                // Hiển thị giao diện điều khiển tương tác trực tiếp khi run code
                Console.WriteLine("\n================ MENU QUAN LY GIAO THONG ================");
                Console.WriteLine("1. Nhap danh sach phuong tien");
                Console.WriteLine("2. Xuat danh sach va gia ban (The hien tinh Da hinh)");
                Console.WriteLine("3. Tim kiem va in thong tin cac xe thuoc hang 'Toyota'");
                Console.WriteLine("4. Sap xep danh sach giam dan theo Gia Ban");
                Console.WriteLine("0. Thoat chuong trinh");
                Console.WriteLine("=========================================================");
                Console.Write("Moi ban chon chuc nang (0-4): ");

                // Kiểm soát lỗi người dùng vô tình nhập chữ thay vì nhập số
                if (!int.TryParse(Console.ReadLine(), out luaChon))
                {
                    luaChon = -1;
                }

                switch (luaChon)
                {
                    case 1:
                        // --- CHỨC NĂNG 1: NHẬP DANH SÁCH PHƯƠNG TIỆN ĐỘNG ---
                        Console.Write("Nhap so luong phuong tien muon them N = ");
                        int n = int.Parse(Console.ReadLine());

                        for (int i = 0; i < n; i++)
                        {
                            Console.WriteLine(String.Format("\n--- Nhap phuong tien thu {0} ---", i + 1));
                            Console.Write("Chon loai xe muon tao (1 - Xe O To | 2 - Xe May): ");
                            int loai = int.Parse(Console.ReadLine());

                            PhuongTien pt = null; // Khởi tạo con trỏ lớp cha

                            if (loai == 1)
                            {
                                pt = new XeOTo(); // Đa hình gán vùng nhớ Ô tô
                                ((XeOTo)pt).NhapThongTin(); // Ép kiểu để gọi hàm Nhập của Ô tô
                            }
                            else if (loai == 2)
                            {
                                pt = new XeMay(); // Đa hình gán vùng nhớ Xe máy
                                ((XeMay)pt).NhapThongTin(); // Ép kiểu để gọi hàm Nhập của Xe máy
                            }
                            else
                            {
                                Console.WriteLine("Loai xe chon khong dung! Huy luot nhap nay.");
                                continue;
                            }

                            // Thêm vào danh sách quản lý chung
                            danhSachPT.Add(pt);
                        }
                        break;

                    case 2:
                        // --- CHỨC NĂNG 2: XUẤT DANH SÁCH ĐA HÌNH ---
                        Console.WriteLine("\n--- KET QUA XUAT DANH SACH PHUONG TIEN ---");
                        if (danhSachPT.Count == 0)
                        {
                            Console.WriteLine("Danh sach dang trong! Vui long chon chức nang 1 de nhap.");
                        }
                        else
                        {
                            foreach (PhuongTien p in danhSachPT)
                            {
                                // Nhận diện kiểu thực tế của đối tượng tại thời điểm chạy (Runtime) để gọi đúng form Xuất
                                if (p is XeOTo)
                                {
                                    ((XeOTo)p).XuatThongTin();
                                }
                                else if (p is XeMay)
                                {
                                    ((XeMay)p).XuatThongTin();
                                }
                            }
                        }
                        break;

                    case 3:
                        // --- CHỨC NĂNG 3: TÌM KIẾM THEO HÃNG 'TOYOTA' ---
                        Console.WriteLine("\n--- DANH SACH XE THUOC HANG 'TOYOTA' ---");
                        bool timThay = false;

                        foreach (PhuongTien p in danhSachPT)
                        {
                            // So sánh chuỗi không phân biệt chữ hoa thường (Mẹo lập trình tránh sót dữ liệu)
                            if (p.HangSX.Equals("Toyota", StringComparison.OrdinalIgnoreCase))
                            {
                                if (p is XeOTo) ((XeOTo)p).XuatThongTin();
                                else if (p is XeMay) ((XeMay)p).XuatThongTin();
                                timThay = true;
                            }
                        }

                        if (!timThay)
                        {
                            Console.WriteLine("Khong co xe nao thuoc hang Toyota trong danh sach.");
                        }
                        break;

                    case 4:
                        // --- CHỨC NĂNG 4: SẮP XẾP GIẢM DẦN THEO GIÁ BÁN ---
                        Console.WriteLine("\n--- TIEN HANH SAP XEP DANH SACH ---");
                        if (danhSachPT.Count == 0)
                        {
                            Console.WriteLine("Danh sach trong, khong can sap xep!");
                        }
                        else
                        {
                            // Sử dụng cú pháp delegate nặc danh chuẩn 100% của Visual Studio 2013
                            danhSachPT.Sort(delegate(PhuongTien pt1, PhuongTien pt2)
                            {
                                // Để pt2.CompareTo(pt1) tạo ra quy luật sắp xếp giảm dần (Descend)
                                return pt2.TinhGiaBan().CompareTo(pt1.TinhGiaBan());
                            });

                            Console.WriteLine("Da sap xep xong! Vui long chon chuc nang 2 de in ra ket qua.");
                        }
                        break;

                    case 0:
                        Console.WriteLine("Da thoat he thong. Tam biet!");
                        break;

                    default:
                        Console.WriteLine("Chuc nang khong hop le, vui long nhap lai so tu 0 den 4!");
                        break;
                }

            } while (luaChon != 0);
        }
    }
}
