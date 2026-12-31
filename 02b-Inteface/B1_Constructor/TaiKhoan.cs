using System;
using System.Collections.Generic;
using System.Text;

class TaiKhoan {
    public TaiKhoan(string chuTaiKhoan, double soDu)
    {
        ChuTaiKhoan = chuTaiKhoan;
        SoDu = soDu;
    }

    public string ChuTaiKhoan {  get; set; }
    public double SoDu {  get; set; }

    public void NapTien(double SoTien)
    {
        SoDu += SoTien;
    }

    public void RutTien(double SoTien)
    {
        if (SoTien > SoDu) {
            Console.WriteLine("Không đủ tiền");
        } else {
            SoDu -= SoTien;
        }
    }

    public override string ToString()
    {
        return $"Tên tài khoản: {ChuTaiKhoan}, Số dư: {SoDu}";
    }
}

class Program1 {
    public static void Main1()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        TaiKhoan Dboiz = new TaiKhoan("Dũng", 1000);
        Console.WriteLine(Dboiz);
        Dboiz.NapTien(500);
        Console.WriteLine(Dboiz);
        Dboiz.RutTien(300);
        Console.WriteLine(Dboiz);
        Dboiz.RutTien(1400);
    }
}
