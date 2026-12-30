class Program {
    static async Task<string> LayTenAsync()
    {
        await Task.Delay(2000);   // giả lập chờ database 2 giây
        return "Bàn trà";
    }

    static async Task<int> DemSoSanPhamAsync()
    {
        await Task.Delay(1000);
        return 7;
    }

    static async Task LuuAsync()
    {
        await Task.Delay(1000);
        Console.WriteLine("Đã lưu");
    }

    static async Task Main11()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Đang lấy...");
        //string ten = await LayTenAsync();
        //Console.WriteLine(ten);

        var soSP = await DemSoSanPhamAsync();
        Console.WriteLine($"Có {soSP} sản phẩm");

        await LuuAsync();

    }
}