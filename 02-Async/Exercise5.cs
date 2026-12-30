using System;
using System.Collections.Generic;
using System.Text;

class Exercise5 {
    static async Task<string> LayTenAsync()
    {
        await Task.Delay(2000);
        return "Bàn trà";
    }

    static async Task<int> DemSoSanPhamAsync()
    {
        await Task.Delay(1000);
        return 7;
    }

    static async Task Main51()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var dongHo = System.Diagnostics.Stopwatch.StartNew();

        //Cach 1
        string name1 = await LayTenAsync();
        Console.WriteLine(name1);
        int count1 = await DemSoSanPhamAsync();
        Console.WriteLine(count1);
        Console.WriteLine($"Cách 1 mất {dongHo.ElapsedMilliseconds} ms");

        dongHo.Restart();
        Console.WriteLine("---------------------------------------------------");
        //Casch 2
        var name2 = LayTenAsync();
        var count2 = DemSoSanPhamAsync();
        string realName2 = await name2;
        Console.WriteLine(realName2);
        int realCount2 = await count2;
        Console.WriteLine(realCount2);

        Console.WriteLine($"Cách 2 mất {dongHo.ElapsedMilliseconds} ms");
        /*
         * Tôi đoán cả 2 cách đều trả về cùng 3 giây
         * - Ở cách 1 sẽ chỉ đơn giản chạy từ 2s + 1s 
         * - Đến cách 2, bởi cả 2 lần gọi await thì đều sử dụng biến đã gọi hàm chứ không gọi hàm mới nên vẫn chỉ là 2s + 1s
         * 
         * ===SAI===
         * 
         * Kết quả:
         * - Cách 1: await Ham() vừa gọi hàm vừa chờ nó xong ngay. Hàm sau chỉ bắt đầu khi hàm trước đã xong, nên thời gian cộng dồn
         * - Cách 2: Gọi các hàm trước và lưu phiếu (Task) vào biến. Các hàm bắt đầu chạy ngay từ lúc gọi. Sau đó, await biến chỉ để 
         * chờ hàm đó xong và lấy kết quả, không gọi lại hàm
         * 
         * -> Nếu mọi hàm đều được gọi trước await đầu tiên, chúng chạy chồng thời gian lên nhau, nên tổng thời gian bằng hàm lâu nhất. 
         * Thêm bao nhiêu hàm cũng vậy.
         * 
         * => Vậy là chúng đã chạy song song ngay từ khi gọi hàm, giống như await là cái chốt chặn Main lại. Khi việc đó xong thì chốt 
         * mới mở cho Main đi tiếp.
         */
    }

    //---------------------------------------------
    static async Task AAsync()
    {
        await Task.Delay(3000);
        Console.WriteLine("A xong");
    }

    static async Task BAsync()
    {
        await Task.Delay(1000);
        Console.WriteLine("B xong");
    }

    static async Task CAsync()
    {
        await Task.Delay(2000);
        Console.WriteLine("C xong");
    }
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var dongHo = System.Diagnostics.Stopwatch.StartNew();

        Console.WriteLine("=== CÂU 1 ===");
        await AAsync();
        await BAsync();
        await CAsync();
        Console.WriteLine($"Mất {dongHo.ElapsedMilliseconds} ms");

        dongHo.Restart();
        Console.WriteLine("=== CÂU 2 ===");
        var a2 = AAsync();
        var b2 = BAsync();
        var c2 = CAsync();
        await a2;
        await b2;
        await c2;
        Console.WriteLine($"Mất {dongHo.ElapsedMilliseconds} ms");

        dongHo.Restart();
        Console.WriteLine("=== CÂU 3 ===");
        var a3 = AAsync();
        await BAsync();
        await CAsync();
        await a3;
        Console.WriteLine($"Mất {dongHo.ElapsedMilliseconds} ms");

        /*
         * Tôi đoán: 
         * - Câu 1 sẽ chạy như bình thường trong 6s - Vì lần lượt: 3 + 1 + 2
         * - Câu 2 sẽ mất 3s - Vì cùng bắt đầu, lấy việc lâu nhất là A
         * - câu 3 sẽ mất 3s - Vì A chạy song song với cặp B rồi C
         */
    }
}