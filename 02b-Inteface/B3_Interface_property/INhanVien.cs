using System;
using System.Collections.Generic;
using System.Text;
// Bản cam kết: nhân viên nào cũng phải có Ten và cách tính lương
interface INhanVien {
    string Ten { get; }      // interface có thể chứa property, chỉ yêu cầu đọc được
    double TinhLuong();
}
// Nhân viên toàn thời gian
class FullTime : INhanVien {
    public string Ten { get; }                  // public vì có trong interface, không có set nên bên ngoài không sửa được
    private double LuongThang { get; }
    // Constructor: nơi duy nhất gán được giá trị cho property chỉ có get
    public FullTime(string ten, double luongThang)
    {
        Ten = ten;
        LuongThang = luongThang;
    }
    // Lương chính là lương tháng
    public double TinhLuong() => LuongThang;
}
// Nhân viên bán thời gian
class PartTime : INhanVien {
    public string Ten { get; }
    private int SoGio { get; }
    private double TienMoiGio { get; }
    public PartTime(string ten, int soGio, double tienMoiGio)
    {
        Ten = ten;
        SoGio = soGio;
        TienMoiGio = tienMoiGio;
    }
    // Cùng tên hàm với FullTime nhưng công thức khác
    public double TinhLuong() => SoGio * TienMoiGio;
}
class Program3 {
    // Nhận INhanVien nên dùng được cho mọi loại nhân viên
    // Chỉ gọi được Ten và TinhLuong(), vì interface chỉ có hai thứ này
    static void InNhanVien(INhanVien nhanVien)
    {
        // {nhanVien} in ra tên class (FullTime, PartTime) vì class chưa viết ToString()
        Console.WriteLine($"Nhân viên {nhanVien} ({nhanVien.Ten}): lương = {nhanVien.TinhLuong()}");
    }
    public static void Main3(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Một danh sách chứa được cả hai loại, vì đều là INhanVien
        var nhanViens = new List<INhanVien>
        {
            new FullTime("Dũng", 1000),
            new PartTime("Trang", 80, 5)
        };
        // Mỗi người tự tính lương theo cách của mình, không cần if kiểm tra loại
        foreach (var item in nhanViens) {
            InNhanVien(item);
        }
        // LINQ: cộng lương của tất cả nhân viên
        var tongLuong = nhanViens.Sum(p => p.TinhLuong());
        Console.WriteLine($"Tổng lương: {tongLuong}");
    }
}