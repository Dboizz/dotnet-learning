using System;
using System.Collections.Generic;
using System.Text;
interface IThanhToan {
    void ThanhToan(double soTien);
}
class TienMat : IThanhToan {
    // void: tự in ra, không trả về gì, nên khi gọi không đặt trong Console.WriteLine
    public void ThanhToan(double soTien)
    {
        Console.WriteLine($"Trả tiền mặt: {soTien}");
    }
}
class MoMo : IThanhToan {
    public void ThanhToan(double soTien)
    {
        Console.WriteLine($"Trả qua MoMo: {soTien}");
    }
}