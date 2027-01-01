using System;
using System.Collections.Generic;
using System.Text;

class SaleProductRepository : IProductRepository {
    public async Task<List<Product>> LayTatCaAsync()
    {
        Console.WriteLine("Đang lấy dữ liệu tổng...");
        await Task.Delay(2000);
        List<Product> products = new List<Product>
        {
            new Product(1, "Bàn phím sale", 350),
            new Product(2, "Chuột sale", 150),
            new Product(3, "Màn hình sale", 3000),
            new Product(4, "Tai nghe sale", 500),
            new Product(5, "Webcam sale", 700),
        };
        return products;
    }
}