using System;
using System.Collections.Generic;
using System.Text;

class Program {
    public static async Task Main1(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("========================Mẫu===========================");
        ProductService myTest1 = new ProductService(new FakeProductRepository());
        await myTest1.InRaSpTheoIdAsync(2);
        await myTest1.InRaSpTheoIdAsync(99);
        Console.WriteLine("========================B1===========================");
        ProductService myTest2 = new ProductService(new SaleProductRepository());
        await myTest2.InRaSpTheoIdAsync(2);
        await myTest2.InRaSpTheoIdAsync(99);
        Console.WriteLine("========================B2===========================");

    }
}