using System;
using System.Collections.Generic;
using System.Text;

class DonHangSerVice {
    public DonHangSerVice(IThanhToan hinhThuc, IThongBao thongBao)
    {
        HinhThuc = hinhThuc;
        ThongBao = thongBao;
    }
    private IThanhToan HinhThuc {  get;}
    private IThongBao ThongBao { get; }

    public void DatHang(string ten, double gia)
    {
        HinhThuc.ThanhToan(gia);
        ThongBao.Gui(ten);
    }
}