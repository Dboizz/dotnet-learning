using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

class ProductService {
    public ProductService(IProductRepository iProductRepository_repo)
    {
        IProductRepository_repo = iProductRepository_repo;
    }
    private IProductRepository IProductRepository_repo { get; }

    public async Task<Product> TimTheoIdAsync(int id)
    {
        Console.WriteLine("Đang tìm sản phẩm theo id...");
        List<Product> products = await IProductRepository_repo.LayTatCaAsync();
        return products.FirstOrDefault(p => p.Id == id);
    }

    public async Task InRaSpTheoIdAsync(int Id)
    {
        Console.WriteLine($"Lấy theo id: {Id}");
        Product found = await TimTheoIdAsync(Id);
        if (found == null) {
            Console.WriteLine($"Không có sp mang id {Id}");
        } else {
            Console.WriteLine(found);
        }
    }
}
