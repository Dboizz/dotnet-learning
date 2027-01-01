using System;
using System.Collections.Generic;
using System.Text;

// Cam kết: cách thông báo nào cũng phải biết gửi nội dung
interface IThongBao {
    void Gui(string noiDung);
}
class Email : IThongBao {
    // Chỉ gửi đúng nội dung nhận được, không cần biết về đơn hàng
    public void Gui(string noiDung)
    {
        Console.WriteLine($"[Email] {noiDung}");
    }
}
class SMS : IThongBao {
    public void Gui(string noiDung)
    {
        Console.WriteLine($"[SMS] {noiDung}");
    }
}