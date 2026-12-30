using System;
using System.Collections.Generic;
using System.Text;

class Exercise {
    static async Task<int> TinhTongAsync(int a, int b)
    {
        await Task.Delay(1000);
        return a + b;
    }

    static async Task Main1()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Đang tính...");
        var b1 = await TinhTongAsync(5, 3);
        Console.WriteLine($"3 + 5 = {b1}");


    }

    static async Task<int> LayGiaAsync()
    {
        await Task.Delay(1000);
        return 400;
    }
    static async Task Main2()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Đang lấy...");
        int gia = await LayGiaAsync();
        Console.WriteLine($"Giá: {gia}");
    }

    static async Task InAsync()
    {
        Console.WriteLine("B1");
        await Task.Delay(1000);
        Console.WriteLine("B2");
    }

    static async Task Main3()
    {
        Console.WriteLine("A");
        Task t = InAsync();
        Console.WriteLine("C");
        await InAsync();
        Console.WriteLine("D");
    }
}
