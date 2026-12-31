using System;
using System.Collections.Generic;
using System.Text;
// Interface: bản cam kết. Class nào cài đặt IHinh thì bắt buộc phải có hàm TinhDienTich()
interface IHinh {
    double TinhDienTich();   // chỉ khai báo, không có thân hàm
}
// ": IHinh" nghĩa là cài đặt interface (giống implements trong Java)
class HinhVuong : IHinh {
    private double canh;
    // Constructor: chạy khi new HinhVuong(...), nhận cạnh từ bên ngoài
    public HinhVuong(double canh)
    {
        this.canh = canh;
    }
    // Cách tính riêng của hình vuông
    public double TinhDienTich() => canh * canh;
}
class HinhTron : IHinh {
    private double banKinh;
    public HinhTron(double banKinh)
    {
        this.banKinh = banKinh;
    }
    // Cùng tên hàm, nhưng công thức khác
    public double TinhDienTich() => banKinh * banKinh * 3.14;
}
class HinhChuNhat : IHinh {
    private double canhChieuDai;
    private double canhChieuRong;
    public HinhChuNhat(double canhChieuDai, double canhChieuRong)
    {
        this.canhChieuDai = canhChieuDai;
        this.canhChieuRong = canhChieuRong;
    }
    // Không cần tham số, vì constructor đã lưu 2 cạnh vào field
    public double TinhDienTich() => canhChieuDai * canhChieuRong;
}
class HinhTamGiac : IHinh {
    private double canhDay;
    private double chieuCao;
    public HinhTamGiac(double canhDay, double chieuCao)
    {
        this.canhDay = canhDay;
        this.chieuCao = chieuCao;
    }
    public double TinhDienTich() => canhDay * chieuCao / 2;
}
class Program2 {
    // Nhận IHinh nên dùng được cho mọi hình, không cần biết là hình gì
    static void InDienTich(IHinh hinh)
    {
        Console.WriteLine($"Diện tích {hinh} = {hinh.TinhDienTich()}");
    }
    public static void Main2(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Danh sách kiểu interface nên chứa được nhiều loại hình khác nhau
        var cacHinh = new List<IHinh>
        {
            new HinhVuong(5.5),
            new HinhTron(3),
            new HinhChuNhat(3.5, 5.5),
            new HinhTamGiac(5, 3.5)
        };
        // Mỗi hình tự dùng công thức của mình, không cần if để kiểm tra loại
        foreach (var item in cacHinh) {
            InDienTich(item);
        }
        // LINQ: cộng diện tích của tất cả các hình
        var tong = cacHinh.Sum(p => p.TinhDienTich());
        Console.WriteLine($"Tổng diện tích: {tong}");
    }
}