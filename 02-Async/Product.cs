using System;
using System.Collections.Generic;
using System.Text;

class Product {
    public int Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public Product(int id, string name, double price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, Price: {Price}";
    }

}

class Program2 {
    static async Task<List<Product>> LayTatCaAsync()
    {
        Console.WriteLine("Đang lấy dữ liệu...");
        await Task.Delay(1000);
        var products = new List<Product>
        {
            new Product(1, "Bàn phím", 350),
            new Product(2, "Chuột", 150),
            new Product(3, "Màn hình", 3000),
            new Product(4, "Tai nghe", 500),
            new Product(5, "Webcam", 700),
        };
        return products;
    }

    static async Task<Product?> TimTheoIdAsync(int id)
    {
        await Task.Delay(1000);
        var products = await LayTatCaAsync();
        return products.FirstOrDefault(p => p.Id == id);
    }

    static async Task Main4()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Product> resultList = await LayTatCaAsync();
        foreach (Product product in resultList) {
            Console.WriteLine(product);
        }

        var sp = await TimTheoIdAsync(2);
        if (sp == null) {
            Console.WriteLine("Không tìm thấy sản phẩm");
        } else {
            Console.WriteLine($"Id = 2 - {sp}");
        }
    }
}
