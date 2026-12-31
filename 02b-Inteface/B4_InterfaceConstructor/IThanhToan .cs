using System;
using System.Collections.Generic;
using System.Text;
// Bản cam kết: cách thanh toán nào cũng phải biết thu tiền
interface IThanhToan {
    void ThanhToan(double soTien);
}
// Người làm: thu bằng tiền mặt
class TienMat : IThanhToan {
    // Không cần constructor, vì số tiền được đưa vào lúc gọi hàm
    public void ThanhToan(double soTien)
    {
        Console.WriteLine($"Trả tiền mặt: {soTien}");
    }
}
// Người làm: thu qua MoMo
class MoMo : IThanhToan {
    public void ThanhToan(double soTien)
    {
        Console.WriteLine($"Trả qua MoMo: {soTien}");
    }
}
// Người nhờ: KHÔNG cài đặt IThanhToan, chỉ DÙNG nó để thu tiền
class CuuHang {
    // DI: cách thanh toán được đưa vào từ bên ngoài qua constructor
    // Constructor chỉ nhận và cất, chưa thu tiền
    public CuuHang(string ten, double gia, IThanhToan hinhThuc)
    {
        Ten = ten;
        Gia = gia;
        HinhThuc = hinhThuc;
    }
    private string Ten { get; }
    private double Gia { get; }
    // Kiểu là interface nên chứa được TienMat, MoMo hoặc cách mới sau này
    private IThanhToan HinhThuc { get; }
    public void BanHang()
    {
        Console.WriteLine($"Bán {Ten}");
        // Không cần biết là tiền mặt hay MoMo, chỉ cần biết nó có ThanhToan()
        HinhThuc.ThanhToan(Gia);
    }
    public double RaTien() => Gia;
}
class Program4 {
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Main là nơi new và ghép: chọn cách thanh toán rồi đưa vào
        var banHangs = new List<CuuHang>
        {
            new CuuHang("bàn phím", 350, new TienMat()),
            new CuuHang("chuột", 150, new MoMo())
        };
        // Mỗi món tự thu tiền theo cách đã được đưa vào
        foreach (var item in banHangs) {
            item.BanHang();
        }
        // LINQ: cộng giá của tất cả các món
        Console.Write("Tổng tiền: ");
        Console.WriteLine(banHangs.Sum(p => p.RaTien()));
    }
}