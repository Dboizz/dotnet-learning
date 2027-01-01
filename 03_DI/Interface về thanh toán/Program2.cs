using System;
using System.Collections.Generic;
using System.Text;

class Program2 {
    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        // Main là nơi duy nhất new và chọn cách ghép
        var donHangEmail = new DonHangService(new MoMo(), new Email());
        // Một service đặt được nhiều đơn, không phải new lại
        donHangEmail.DatHang("Bàn phím", 350);
        donHangEmail.DatHang("Chuột", 150);
        Console.WriteLine("==========================================");
        // Đổi cách ghép, DonHangService không sửa chữ nào
        var donHangSMS = new DonHangService(new TienMat(), new SMS());
        donHangSMS.DatHang("Bàn phím", 350);
        donHangSMS.DatHang("Chuột", 150);
    }

}
