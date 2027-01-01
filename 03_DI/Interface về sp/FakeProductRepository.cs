using System;
using System.Collections.Generic;
using System.Text;

class FakeProductRepository : IProductRepository {
    public async Task<List<Product>> LayTatCaAsync()
    {
        Console.WriteLine("Đang lấy dữ liệu tổng...");
        await Task.Delay(2000);
        var products = Product.data();
        return products;
    }


}
